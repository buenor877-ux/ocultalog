import pytest


@pytest.fixture(autouse=True)
def sem_chave(monkeypatch):
    """Os testes não dependem da OCULTALOG_CHAVE que existir no computador de quem roda."""
    monkeypatch.delenv("OCULTALOG_CHAVE", raising=False)
