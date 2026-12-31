# ADR 0016. Identificadores longos

Data: 31/12/2026. Situação: aceita.

## Contexto
No teste com o log do Docker Desktop, 32 identificadores de contêiner tiveram 11 algarismos do meio trocados por `[NUMERO]`. A regra do CPF (ADR 0002) só olhava se havia outro número colado, e as letras em volta não contavam.

## Decisão
Uma sequência de 32 ou mais caracteres de `0` a `9` e `a` a `f` é um identificador: não se procura CPF dentro dela. CPF colado em uma palavra (`CPF12345678909`) ou em uma sequência curta continua oculto.

## Consequências
- Identificadores de contêiner, de commit e códigos de conferência ficam inteiros no log.
- Um CPF escondido dentro de uma sequência dessas não é ocultado.
