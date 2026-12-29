# Relatório 12. Versão 0.3.0

## O que foi feito
- Ações dos workflows fixadas pela versão exata.
- Criados o workflow do CodeQL, o Dependabot e o `SECURITY.md` (ADR 0013).

## Resultado depois do merge (29/12/2026)
- Testes, CodeQL e SonarCloud passaram na `main`.
- O CodeQL abriu 1 alerta no exemplo em C#. Era falso positivo: o log do exemplo sai sem dado pessoal.
- O Dependabot abriu 10 pull requests; todos foram mesclados.
- "Testar instalação" passou em Python e C#, no Linux e no Windows, já com as ações novas.
- Relato particular de falhas ligado no repositório.
- Grafo de dependências e alertas do Dependabot ligados; nenhum alerta até agora.

## O que falta
- A publicação não foi exercitada com as ações novas: só roda na próxima versão.

## Quem fez o quê
- Claude escreveu os arquivos e os textos.
- Leonardo revisa, faz o commit, o pull request e o merge.
