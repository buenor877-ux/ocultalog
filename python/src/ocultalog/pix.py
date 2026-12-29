"""Procura e oculta chave Pix aleatória (ADR 0014)."""

import re

from ocultalog.codigo import rotulo

# 8-4-4-4-12 letras de a a f e números. O mesmo formato é usado em identificador de requisição,
# então só vale quando antes vem pix, chave, recebedor ou pagador.
UUID = r"[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}"

PROCURA_PIX = re.compile(
    r"(?P<antes>(?<![A-Za-z])(?:pix|chave|recebedor|pagador)"
    r"(?:[ _-]?(?:key|chave|aleat[oó]ria|destino)){0,2}"
    r"[\"']?[ \t]*(?:[:=][ \t]*)?[\"']?)"
    rf"(?P<uuid>{UUID})(?![0-9A-Za-z-])",
    re.IGNORECASE,
)


def ocultar_pix(texto: str, chave: str | None = None) -> str:
    """Troca cada chave Pix aleatória do texto por [PIX]."""
    return PROCURA_PIX.sub(
        lambda achado: achado["antes"] + rotulo("PIX", achado["uuid"].lower(), chave), texto
    )
