"""Chave Pix, CEP, placa e IP (ADR 0014)."""

import pytest
from casos import carregar, descricao

from ocultalog.nucleo import ocultar

CASOS = carregar("dados_0_4")


@pytest.mark.parametrize("caso", CASOS["ocultar"], ids=descricao)
def test_ocultar(caso):
    assert ocultar(caso["entrada"]) == caso["esperado"]


@pytest.mark.parametrize("caso", CASOS["alarme_falso"], ids=descricao)
def test_alarme_falso(caso):
    assert ocultar(caso["entrada"]) == caso["entrada"]


@pytest.mark.parametrize("caso", CASOS["liberar"], ids=descricao)
def test_tipo_desligado(caso):
    assert ocultar(caso["entrada"], liberar_campos=caso["liberar"]) == caso["esperado"]


def test_mesma_placa_escrita_de_dois_jeitos_tem_o_mesmo_codigo(monkeypatch):
    monkeypatch.setenv("OCULTALOG_CHAVE", "chave-somente-de-teste-1234567890")
    assert ocultar("placa abc-1234").split()[1] == ocultar("placa ABC1234").split()[1]


def test_campo_liberado_continua_visivel():
    assert ocultar("ip=8.8.8.8", liberar_campos=["ip"]) == "ip=8.8.8.8"
