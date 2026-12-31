"""Segredos, cartão, campo com estrutura e textos longos (ADR 0012)."""

import time

import pytest
from casos import carregar, descricao

from ocultalog.nucleo import ocultar

CASOS = carregar("segredos")


@pytest.mark.parametrize("caso", CASOS["ocultar"], ids=descricao)
def test_ocultar(caso):
    assert ocultar(caso["entrada"]) == caso["esperado"]


@pytest.mark.parametrize("caso", CASOS["alarme_falso"], ids=descricao)
def test_alarme_falso(caso):
    assert ocultar(caso["entrada"]) == caso["entrada"]


@pytest.mark.parametrize(
    "pedaco",
    [
        "a",
        "a.",
        "1",
        "eyJ",
        "Bearer ",
        "nome:{",
        "4111 ",
        "a@",
        "pix ",
        "8.8.8.8 ",
        "2001:",
        "12345-",
        "ABC1D23 ",
        "12ABC34501DE99 ",
        "a12345678901",
    ],
    ids=repr,
)
def test_texto_longo_nao_trava(pedaco):
    texto = (pedaco * 100_000)[:100_000]
    inicio = time.perf_counter()
    ocultar(texto)
    assert time.perf_counter() - inicio < 2
