"""O contador de logs (medicao/contar_log.py) nunca mostra o valor encontrado."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "medicao"))

import contar_log  # noqa: E402

LOG = "cadastro do CPF 123.456.789-09\npedido 85800000 enviado\ntexto [CPF] já oculto\n"


def test_conta_sem_mostrar_valores(tmp_path, capsys):
    arquivo = tmp_path / "s.log"
    arquivo.write_text(LOG, encoding="utf-8")

    assert contar_log.main([str(arquivo)]) == 0

    saida = capsys.readouterr().out
    assert "Linhas lidas: 3" in saida
    assert "Linhas alteradas: 1" in saida
    assert "CPF: 1" in saida
    assert "8 números ou mais seguidos: 1 (linhas 2)" in saida
    assert "123.456.789-09" not in saida
    assert "85800000" not in saida


def test_sem_arquivo_explica_o_uso(capsys):
    assert contar_log.main([]) == 2
    assert "Uso:" in capsys.readouterr().err
