# Primeiro log protegido, como no README, usando o pacote baixado do PyPI.
import logging

from ocultalog.log import proteger

logging.basicConfig(filename="sistema.log")
proteger()
logging.error("CPF %s não encontrado", "123.456.789-09")
logging.shutdown()

with open("sistema.log", encoding=None) as arquivo:
    gravado = arquivo.read()
print(gravado)
assert "[CPF]" in gravado and "123.456" not in gravado
