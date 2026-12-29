"""Núcleo do OcultaLog: recebe um texto e devolve o texto com os dados pessoais ocultados."""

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

# A ordem importa (ADR 0004): o maior e mais específico vem primeiro,
# para um tipo não cortar um pedaço de outro.
ORDEM = (
    ocultar_token,
    ocultar_email,
    ocultar_pix,  # antes dos números, para nenhum cortar um pedaço da chave
    ocultar_cnpj,
    ocultar_cartao,
    ocultar_cpf,
    ocultar_telefone,
    ocultar_cep,
    ocultar_placa,
    ocultar_ip,
)


def ocultar(texto: str, ocultar_campos_extra=(), liberar_campos=()) -> str:
    """Oculta campos marcados, token, e-mail, Pix, CNPJ, cartão, CPF, telefone, CEP, placa e IP.

    Com OCULTALOG_CHAVE no ambiente, os dados pessoais ganham um código (ADR 0006).

    ocultar_campos_extra: nomes de campos a ocultar além dos padrões (RF06).
    liberar_campos: nomes de campos cujo valor não é procurado nem ocultado (RF07).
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

    texto = ocultar_campos(texto, marcados)
    texto, guardados = reservar_liberados(texto, liberados)
    for ocultar_um_tipo in ORDEM:
        texto = ocultar_um_tipo(texto, chave)
    return devolver_liberados(texto, guardados)
