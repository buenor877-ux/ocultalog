"""Conta o que o OcultaLog ocultaria em um log, sem mostrar nenhum valor.

Uso (com o ocultalog instalado):
    py contar_log.py caminho/do/sistema.log

O arquivo é só lido: nada é alterado nem enviado. A saída tem apenas contagens e números
de linha, então pode ser compartilhada. As linhas em si, não.
"""

import re
import sys
from collections import Counter
from pathlib import Path

from ocultalog import __version__
from ocultalog.nucleo import ocultar

MARCADOR = re.compile(
    r"\[(EMAIL|PIX|CNPJ|CARTAO|CPF|TELEFONE|CEP|PLACA|IP|NUMERO|TOKEN|OCULTO|CHAVE)"
    r"(?::[0-9a-f]{8})?\]"
)
# o que continuou visível e vale a pena olhar: pode ser um dado que escapou
SOBRAS = {
    "8 números ou mais seguidos": re.compile(r"\d{8,}"),
    "arroba": re.compile(r"@"),
    "código no formato de chave Pix": re.compile(
        r"[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}"
    ),
}
LINHAS_MOSTRADAS = 10


def contar(linhas) -> tuple[int, int, Counter, dict[str, list[int]]]:
    """Devolve (total de linhas, linhas alteradas, contagem por tipo, linhas com sobra)."""
    total = alteradas = 0
    tipos: Counter = Counter()
    sobras: dict[str, list[int]] = {nome: [] for nome in SOBRAS}
    for numero, linha in enumerate(linhas, start=1):
        total = numero
        saida = ocultar(linha)
        if saida != linha:
            alteradas += 1
            # desconta marcadores que já estavam escritos na linha
            tipos.update(Counter(MARCADOR.findall(saida)) - Counter(MARCADOR.findall(linha)))
        for nome, procura in SOBRAS.items():
            if procura.search(MARCADOR.sub("", saida)):
                sobras[nome].append(numero)
    return total, alteradas, tipos, sobras


def relatorio(total: int, alteradas: int, tipos: Counter, sobras: dict[str, list[int]]) -> str:
    """Monta o texto da saída: só contagens e números de linha."""
    texto = [f"OcultaLog {__version__}", f"Linhas lidas: {total}", f"Linhas alteradas: {alteradas}"]
    texto.append("\nOcultados por tipo:")
    texto += [f"  {tipo}: {quantos}" for tipo, quantos in tipos.most_common()] or ["  nenhum"]
    texto.append("\nContinuou visível (confira no seu computador):")
    for nome, numeros in sobras.items():
        primeiras = ", ".join(map(str, numeros[:LINHAS_MOSTRADAS]))
        onde = f" (linhas {primeiras}{'...' if len(numeros) > LINHAS_MOSTRADAS else ''})"
        texto.append(f"  {nome}: {len(numeros)}{onde if numeros else ''}")
    return "\n".join(texto)


def main(argumentos: list[str] | None = None) -> int:
    argumentos = sys.argv[1:] if argumentos is None else argumentos
    if len(argumentos) != 1 or not Path(argumentos[0]).is_file():
        print("Uso: py contar_log.py caminho/do/arquivo.log", file=sys.stderr)
        return 2
    with open(argumentos[0], encoding="utf-8", errors="replace") as arquivo:
        print(relatorio(*contar(linha.rstrip("\r\n") for linha in arquivo)))
    return 0


if __name__ == "__main__":
    sys.exit(main())
