"""Núcleo do OcultaLog: recebe um texto e devolve o texto com os dados pessoais ocultados."""

import re

from ocultalog.campos import (
    CAMPOS_OCULTOS_PADRAO,
    devolver_liberados,
    ocultar_campos,
    reservar_liberados,
)
from ocultalog.cartao import ocultar_cartao
from ocultalog.cep import ocultar_cep
from ocultalog.cnpj import ocultar_cnpj
from ocultalog.codigo import ler_chave
from ocultalog.cpf import ocultar_cpf
from ocultalog.emails import ocultar_email
from ocultalog.ip import ocultar_ip
from ocultalog.pix import ocultar_pix
from ocultalog.placa import ocultar_placa
from ocultalog.telefone import ocultar_telefone
from ocultalog.tokens import ocultar_token


# Cada busca só roda se o texto tem o mínimo para ela achar algo (ADR 0015).
def _tem_token(texto: str) -> bool:
    return "eyJ" in texto or "bearer" in texto.lower()


def _tem_arroba(texto: str) -> bool:
    return "@" in texto


def _tem_traco(texto: str) -> bool:
    return "-" in texto


TEM_NUMERO = re.compile(r"\d").search

# A ordem importa (ADR 0004): o maior e mais específico vem primeiro,
# para um tipo não cortar um pedaço de outro.
ORDEM = (
    (_tem_token, ocultar_token),
    (_tem_arroba, ocultar_email),
    (_tem_traco, ocultar_pix),  # antes dos números, para nenhum cortar um pedaço da chave
    (TEM_NUMERO, ocultar_cnpj),
    (TEM_NUMERO, ocultar_cartao),
    (TEM_NUMERO, ocultar_cpf),
    (TEM_NUMERO, ocultar_telefone),
    (TEM_NUMERO, ocultar_cep),
    (TEM_NUMERO, ocultar_placa),
    (TEM_NUMERO, ocultar_ip),
)


# Tipos que podem ser desligados por inteiro com liberar_campos (ADR 0017).
DESLIGAVEIS = {"cep": ocultar_cep, "placa": ocultar_placa, "ip": ocultar_ip}


def ocultar(texto: str, ocultar_campos_extra=(), liberar_campos=()) -> str:
    """Oculta campos marcados, token, e-mail, Pix, CNPJ, cartão, CPF, telefone, CEP, placa e IP.

    Com OCULTALOG_CHAVE no ambiente, os dados pessoais ganham um código (ADR 0006).

    ocultar_campos_extra: nomes de campos a ocultar além dos padrões (RF06).
    liberar_campos: nomes de campos cujo valor não é procurado nem ocultado (RF07).
        "ip", "cep" e "placa" também desligam a busca desse tipo no texto inteiro.
    """
    chave = ler_chave()
    if chave:
        texto = texto.replace(chave, "[CHAVE]")  # a chave nunca vai para o log (RNF05)

    liberados = {nome.strip().lower() for nome in liberar_campos}
    marcados = [
        nome
        for nome in (*CAMPOS_OCULTOS_PADRAO, *ocultar_campos_extra)
        if nome.strip().lower() not in liberados  # liberar vence (ADR 0005)
    ]

    guardados: dict[str, str] = {}
    if ":" in texto or "=" in texto:  # sem eles não há campo
        texto = ocultar_campos(texto, marcados)
        texto, guardados = reservar_liberados(texto, liberados)
    desligados = [funcao for nome, funcao in DESLIGAVEIS.items() if nome in liberados]
    for pode_ter, ocultar_um_tipo in ORDEM:
        if ocultar_um_tipo not in desligados and pode_ter(texto):
            texto = ocultar_um_tipo(texto, chave)
    return devolver_liberados(texto, guardados)
