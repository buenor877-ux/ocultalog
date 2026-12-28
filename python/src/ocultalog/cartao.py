"""Procura e oculta número de cartão escrito solto no texto (ADR 0012)."""

import re

from ocultalog.codigo import rotulo

# 16 números (em grupos de 4 ou juntos) ou 15 (American Express: 4, 6 e 5 ou juntos)
PROCURA_CARTAO = re.compile(
    r"(?<![0-9A-Za-z])(?:\d{4}(?P<a>[ -])\d{4}(?P=a)\d{4}(?P=a)\d{4}"
    r"|\d{4}(?P<b>[ -])\d{6}(?P=b)\d{5}"
    r"|\d{15,16})(?![0-9A-Za-z])"
)
# começos usados pelas bandeiras
COMECO_DE_16 = re.compile(r"4|5[0-9]|2[2-7]|6")
COMECO_DE_15 = re.compile(r"3[47]")


def cartao_valido(numeros: str) -> bool:
    """Confere o começo da bandeira e o dígito verificador (conta de Luhn)."""
    comeco = COMECO_DE_15 if len(numeros) == 15 else COMECO_DE_16
    if len(numeros) not in (15, 16) or not comeco.match(numeros):
        return False
    soma = 0
    for posicao, digito in enumerate(reversed(numeros)):
        valor = int(digito) * (2 if posicao % 2 else 1)
        soma += valor - 9 if valor > 9 else valor
    return soma % 10 == 0


def ocultar_cartao(texto: str, chave: str | None = None) -> str:
    """Troca cada número de cartão do texto por [CARTAO]."""

    def trocar(achado: re.Match[str]) -> str:
        numeros = "".join(c for c in achado[0] if c.isdigit())
        return rotulo("CARTAO", numeros, chave) if cartao_valido(numeros) else achado[0]

    return PROCURA_CARTAO.sub(trocar, texto)
