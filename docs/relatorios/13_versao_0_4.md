# Relatório 13. Versão 0.4.0

## O que foi feito
- Chave Pix aleatória, CEP, placa e IP público ocultados em Python e C# (ADR 0014).
- Casos em `casos/dados_0_4.json`, usados pelas duas linguagens.
- Corrigida uma cópia de texto desnecessária na regra do CNPJ em C#.

## Ajustes antes de publicar (ADR 0015)
- Pix também depois de `chave`, `recebedor` e `pagador`; placa antiga depois de `veículo`, `carro` e `moto`.
- Buscas que não têm como achar nada são puladas.
- O `ocultalog-guard` passou a procurar Pix, CEP, placa e IP público.

| Mensagem | Antes dos ajustes | Depois |
|---|---|---|
| curta sem números | 66 µs | 12 µs |
| com CPF e e-mail | 78 µs | 29 µs |
| 2 mil caracteres sem números | 1,5 ms | 0,13 ms |
| 2 mil caracteres com números | 1,7 ms | 1,4 ms |

## Medidas antes dos ajustes (Windows 11, Python 3.14.7)
| Mensagem | Tempo |
|---|---|
| sem dado | cerca de 80 µs |
| com CPF e e-mail | cerca de 100 µs |
| 2 mil caracteres | cerca de 1,5 ms |

Linhas da amostra alteradas: 5 de 40. Eram 4: a nova é `Endereço IP bloqueado: 203.0.113.10`, que agora é ocultada de propósito. A amostra foi escrita para este projeto e não prevê a taxa em um sistema real.

## Publicação (29/12/2026)
- 0.4.0 no PyPI e no NuGet (`OcultaLog` e `OcultaLog.Serilog`), já com as ações atualizadas.
- Instalação em ambiente limpo conferida nas duas linguagens: Pix, CEP, placa, IP e CPF saem ocultados.

## O que falta
- Nada desta versão. Os limites continuam no README.

## Quem fez o quê
- Claude escreveu o código, os testes e os textos.
- Leonardo revisa, faz o commit, o pull request, o merge e publica.
