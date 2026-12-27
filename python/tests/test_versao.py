"""Teste de exemplo: confere se o pacote instala e pode ser importado."""

import ocultalog


def test_o_pacote_tem_versao():
    assert ocultalog.__version__ == "0.1.0"
