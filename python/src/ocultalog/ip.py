"""Procura e oculta endereço IP público (ADR 0014)."""

import ipaddress
import re

from ocultalog.codigo import rotulo

PARTE = r"(?:25[0-5]|2[0-4][0-9]|1[0-9][0-9]|[1-9]?[0-9])"
PROCURA_IPV4 = re.compile(rf"(?<![0-9A-Za-z_.]){PARTE}(?:\.{PARTE}){{3}}(?![0-9A-Za-z_]|\.[0-9])")
# "versão 4.8.0.0" tem cara de IP e não é
CONTEXTO_DE_VERSAO = re.compile(
    r"(?<![A-Za-z])(?:vers[aã]o|version|release|build)[\"']?[ \t]*(?:[:=][ \t]*)?[\"']?$",
    re.IGNORECASE,
)
# IPv6 público começa com 2 ou 3. Os internos (fe80, fd00, ::1) ficam visíveis.
PROCURA_IPV6 = re.compile(r"(?<![0-9A-Za-z_:.])[23][0-9A-Fa-f]{3}:[0-9A-Fa-f:]+(?![0-9A-Za-z_])")


def ipv4_publico(endereco: str) -> bool:
    """Diz se o endereço é de fora da rede interna (só esses apontam para alguém)."""
    primeiro, segundo = (int(parte) for parte in endereco.split(".")[:2])
    interno = (
        primeiro in (0, 10, 127)
        or primeiro >= 224  # reservados e de grupo, inclusive máscaras como 255.255.255.0
        or (primeiro == 192 and segundo == 168)
        or (primeiro == 172 and 16 <= segundo <= 31)
        or (primeiro == 169 and segundo == 254)
    )
    return not interno


def ocultar_ip(texto: str, chave: str | None = None) -> str:
    """Troca cada endereço IP público do texto por [IP]."""

    def trocar_ipv4(achado: re.Match[str]) -> str:
        inicio = achado.start()
        versao = CONTEXTO_DE_VERSAO.search(achado.string, max(0, inicio - 20), inicio)
        if versao or not ipv4_publico(achado[0]):
            return achado[0]
        return rotulo("IP", achado[0], chave)

    def trocar_ipv6(achado: re.Match[str]) -> str:
        try:
            endereco = ipaddress.IPv6Address(achado[0])
        except ValueError:
            return achado[0]
        return rotulo("IP", endereco.packed.hex(), chave)

    texto = PROCURA_IPV4.sub(trocar_ipv4, texto)
    return PROCURA_IPV6.sub(trocar_ipv6, texto)
