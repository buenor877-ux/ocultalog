"""Procura e oculta token de acesso escrito solto no texto (ADR 0012)."""

import re

# JWT: três partes separadas por ponto, a primeira começando em "eyJ"
PROCURA_JWT = re.compile(r"(?<![A-Za-z0-9_-])eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]*")
# "Bearer" seguido de um valor longo; palavras comuns depois de Bearer são mais curtas
PROCURA_BEARER = re.compile(
    r"(?<![A-Za-z0-9_])(?P<antes>[Bb][Ee][Aa][Rr][Ee][Rr][ \t]+)[A-Za-z0-9._~+/=-]{16,}"
)


def ocultar_token(texto: str, chave: str | None = None) -> str:
    """Troca cada token do texto por [TOKEN]. Não ganha código: não há o que acompanhar."""
    texto = PROCURA_BEARER.sub(lambda achado: achado["antes"] + "[TOKEN]", texto)
    return PROCURA_JWT.sub("[TOKEN]", texto)
