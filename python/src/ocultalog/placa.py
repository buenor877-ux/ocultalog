"""Procura e oculta placa de veículo (ADR 0014)."""

import re

from ocultalog.codigo import rotulo

# Mercosul (ABC1D23), só em maiúsculas: o formato é próprio o bastante para valer sozinho.
PROCURA_PLACA = re.compile(r"(?<![0-9A-Za-z_-])[A-Z]{3}\d[A-Z]\d{2}(?![0-9A-Za-z_-])")
# O formato antigo (ABC-1234) se confunde com códigos como ISO-8859:
# só depois de placa, veículo, carro ou moto.
PROCURA_PLACA_COM_CONTEXTO = re.compile(
    r"(?P<antes>(?<![A-Za-z])(?:placa|plate|ve[ií]culo|carro|moto)"
    r"[\"']?[ \t]*(?:[:=][ \t]*)?[\"']?)"
    r"(?P<placa>[A-Z]{3}-?\d[A-Z0-9]\d{2})(?![0-9A-Za-z_-])",
    re.IGNORECASE,
)


def padronizar(placa: str) -> str:
    """ "abc-1234" e "ABC1234" viram "ABC1234"."""
    return placa.replace("-", "").upper()


def ocultar_placa(texto: str, chave: str | None = None) -> str:
    """Troca cada placa do texto por [PLACA]."""
    texto = PROCURA_PLACA.sub(lambda achado: rotulo("PLACA", achado[0], chave), texto)
    return PROCURA_PLACA_COM_CONTEXTO.sub(
        lambda achado: achado["antes"] + rotulo("PLACA", padronizar(achado["placa"]), chave), texto
    )
