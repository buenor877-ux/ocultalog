"""Procura e oculta CEP (ADR 0014)."""

import re

from ocultalog.codigo import rotulo

# com traço: 85800-000 ou 85.800-000. Não pode ser pedaço de um código maior.
PROCURA_CEP = re.compile(r"(?<![0-9A-Za-z.-])(?:\d{5}|\d{2}\.\d{3})-\d{3}(?![0-9A-Za-z]|-\d)")
# 8 números juntos parecem qualquer coisa: só depois da palavra "cep"
PROCURA_CEP_COM_CONTEXTO = re.compile(
    r"(?P<antes>(?<![A-Za-z])cep[\"']?[ \t]*(?:[:=][ \t]*)?[\"']?)(?P<cep>\d{8})(?![0-9A-Za-z-])",
    re.IGNORECASE,
)


def ocultar_cep(texto: str, chave: str | None = None) -> str:
    """Troca cada CEP do texto por [CEP]."""
    texto = PROCURA_CEP.sub(
        lambda achado: rotulo("CEP", "".join(c for c in achado[0] if c.isdigit()), chave), texto
    )
    return PROCURA_CEP_COM_CONTEXTO.sub(
        lambda achado: achado["antes"] + rotulo("CEP", achado["cep"], chave), texto
    )
