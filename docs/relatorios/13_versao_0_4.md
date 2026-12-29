# Relatório 13. Versão 0.4.0

## O que foi feito
- Chave Pix aleatória, CEP, placa e IP público ocultados em Python e C# (ADR 0014).
- Casos em `casos/dados_0_4.json`, usados pelas duas linguagens.
- Corrigida uma cópia de texto desnecessária na regra do CNPJ em C#.

## Medidas (Windows 11, Python 3.14.7)
| Mensagem | Tempo |
|---|---|
| sem dado | cerca de 80 µs |
| com CPF e e-mail | cerca de 100 µs |
| 2 mil caracteres | cerca de 1,5 ms |

Linhas da amostra alteradas: 5 de 40. Eram 4: a nova é `Endereço IP bloqueado: 203.0.113.10`, que agora é ocultada de propósito. A amostra foi escrita para este projeto e não prevê a taxa em um sistema real.

## O que falta
- Publicar a 0.4.0 no PyPI e no NuGet.
- O `ocultalog-guard` ainda procura só CPF, CNPJ, e-mail e telefone.

## Quem fez o quê
- Claude escreveu o código, os testes e os textos.
- Leonardo revisa, faz o commit, o pull request, o merge e publica.
