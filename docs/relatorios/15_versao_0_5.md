# Relatório 15. Versão 0.5.0

## O que foi feito
- `ip`, `cep` e `placa` em `liberar_campos` (C#: `liberarCampos`) desligam a busca no texto inteiro (ADR 0017).
- Casos novos em `casos/dados_0_4.json`.

## Publicação (31/12/2026)
- 0.5.0 no PyPI e no NuGet (`OcultaLog` e `OcultaLog.Serilog`).
- Instalação em ambiente limpo conferida nas duas linguagens, com e sem liberar `ip`.

## Quem fez o quê
- Claude escreveu o código, os testes e os textos.
- Leonardo revisa, faz o commit, o pull request, o merge e publica.
