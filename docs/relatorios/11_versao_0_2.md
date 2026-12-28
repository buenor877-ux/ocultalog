# Relatório 11. Versão 0.2.0

## O que foi feito
- Corrigido o travamento com textos longos.
- Ocultados senhas, tokens, cartão e o campo com estrutura, em Python e em C# (ADR 0012).
- Casos novos em `casos/segredos.json`, usados pelas duas linguagens.
- Testes gerados com o Hypothesis (`python/tests/test_gerados.py`).

## Problemas achados
- A busca de e-mail travava com textos grandes.
- O Hypothesis mostrou que um dígito colado em um CPF impede a ocultação. Foi mantido e registrado como limite.

## O que falta
- Publicar a 0.2.0 no PyPI e no NuGet.

## Quem fez o quê
- Claude escreveu o código, os testes e os textos.
- Leonardo revisa, faz o commit, o pull request, o merge e a publicação.
