"""Campos marcados e liberados (RF06 e RF07).

Um campo é um nome seguido de ``:`` ou ``=`` e do valor, como em ``nome: Maria Teste``,
``nome=Maria`` ou ``{'nome': 'Maria Teste'}`` (ADR 0005).
"""

import re
from functools import lru_cache

OCULTO = "[OCULTO]"

# Campos que o OcultaLog oculta sem ninguém pedir (RF06):
# nome, diagnóstico e dados bancários.
CAMPOS_OCULTOS_PADRAO = (
    "nome",
    "nome_completo",
    "sobrenome",
    "diagnostico",
    "diagnóstico",
    "agencia",
    "agência",
    "conta",
    "chave_pix",
    # outros dados pessoais
    "nome_mae",
    "nome_pai",
    "rg",
    "data_nascimento",
    "endereco",
    "endereço",
    "cartao",
    "cartão",
    # nomes em inglês
    "full_name",
    "first_name",
    "last_name",
    "surname",
    "birth_date",
    "diagnosis",
    "card_number",
    # segredos: dão acesso ao sistema se vazarem (ADR 0012)
    "senha",
    "password",
    "passwd",
    "pwd",
    "secret",
    "client_secret",
    "token",
    "access_token",
    "refresh_token",
    "api_key",
    "apikey",
    "api-key",
    "authorization",
)

# Marcadores que guardam o lugar de um valor liberado enquanto o núcleo procura dados.
INICIO_DA_RESERVA = "\ue000"
FIM_DA_RESERVA = "\ue001"


def _normalizar(nomes) -> tuple[str, ...]:
    """Nomes em minúsculas, sem repetir e sem vazios, em ordem estável."""
    return tuple(sorted({nome.strip().lower() for nome in nomes if nome.strip()}))


# Valor solto de um campo marcado: vai até , ; | quebra de linha ou fecha ) ] }.
# Pode ocultar a mais, nunca a menos.
VALOR_SOLTO_MARCADO = r"[^\s,;|)\]}][^,;|\r\n)\]}]*"
# Valor solto de um campo liberado: só uma palavra. Dados que vêm depois continuam ocultados.
VALOR_SOLTO_LIBERADO = r"[^\s,;|)\]}]+"


@lru_cache(maxsize=32)
def _procura_campo(
    nomes: tuple[str, ...], valor_solto: str, com_estrutura: bool = False
) -> re.Pattern[str]:
    """Monta a busca por 'nome: valor'. O valor pode vir entre aspas, solto ou,
    com com_estrutura, ser uma estrutura que começa por { [ ou (."""
    estrutura = r"|(?P<estrutura>[{\[(])" if com_estrutura else ""
    alternativas = "|".join(re.escape(nome) for nome in sorted(nomes, key=len, reverse=True))
    return re.compile(
        # o nome do campo inteiro (não pega 'nome_arquivo' nem 'sobrenome' quando só 'nome' vale)
        rf"(?P<prefixo>(?<!\w)(?:{alternativas})[\"']?[ \t]*[:=][ \t]*)"
        # valor entre aspas (aceita \' dentro) ou solto
        r"(?:(?P<aspa>[\"'])(?P<entre_aspas>(?:\\.|(?!(?P=aspa))[^\\])*)(?P=aspa)"
        rf"{estrutura}"
        rf"|(?P<solto>{valor_solto}))",
        re.IGNORECASE,
    )


def _fim_da_estrutura(texto: str, inicio: int) -> int:
    """Posição logo depois do fechamento da estrutura aberta em texto[inicio].

    Sem fechamento, devolve o fim do texto: oculta a mais, nunca a menos.
    """
    pares = {"{": "}", "[": "]", "(": ")"}
    esperados: list[str] = []
    aspa = None
    posicao = inicio
    while posicao < len(texto):
        caractere = texto[posicao]
        if aspa:
            if caractere == "\\":
                posicao += 1  # pula o caractere escapado
            elif caractere == aspa:
                aspa = None
        elif caractere in "\"'" and texto[posicao - 1] in "{[(:=, \t\r\n":
            aspa = caractere  # apóstrofo no meio de uma palavra (D'Arc) não abre aspas
        elif caractere in pares:
            esperados.append(pares[caractere])
        elif esperados and caractere == esperados[-1]:
            esperados.pop()
            if not esperados:
                return posicao + 1
        posicao += 1
    return len(texto)


def ocultar_campos(texto: str, nomes) -> str:
    """Troca o valor de cada campo marcado por [OCULTO] (RF06)."""
    nomes = _normalizar(nomes)
    if not nomes:
        return texto

    procura = _procura_campo(nomes, VALOR_SOLTO_MARCADO, com_estrutura=True)
    partes: list[str] = []
    copiado = 0  # até onde o texto original já foi para o resultado
    while achado := procura.search(texto, copiado):
        partes.append(texto[copiado : achado.start()])
        partes.append(achado["prefixo"])
        copiado = achado.end()
        if achado["aspa"]:
            partes.append(f"{achado['aspa']}{OCULTO}{achado['aspa']}")
        elif achado["estrutura"]:
            partes.append(OCULTO)
            copiado = _fim_da_estrutura(texto, achado.start("estrutura"))
        else:
            valor = achado["solto"]
            # espaços no fim do valor não fazem parte dele
            partes.append(f"{OCULTO}{valor[len(valor.rstrip()) :]}")
    partes.append(texto[copiado:])
    return "".join(partes)


def reservar_liberados(texto: str, nomes) -> tuple[str, dict[str, str]]:
    """Tira do texto o valor dos campos liberados e deixa um marcador no lugar (RF07).

    Devolve o texto com os marcadores e o que foi guardado, para devolver depois.
    """
    nomes = _normalizar(nomes)
    guardados: dict[str, str] = {}
    if not nomes:
        return texto, guardados

    def reservar(achado: re.Match[str]) -> str:
        marcador = f"{INICIO_DA_RESERVA}{len(guardados)}{FIM_DA_RESERVA}"
        guardados[marcador] = achado.group(0)[len(achado["prefixo"]) :]
        return f"{achado['prefixo']}{marcador}"

    return _procura_campo(nomes, VALOR_SOLTO_LIBERADO).sub(reservar, texto), guardados


def devolver_liberados(texto: str, guardados: dict[str, str]) -> str:
    """Põe de volta os valores guardados por reservar_liberados."""
    for marcador, valor in guardados.items():
        texto = texto.replace(marcador, valor)
    return texto
