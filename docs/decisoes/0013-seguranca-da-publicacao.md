# ADR 0013. Segurança da publicação

Data: 28/12/2026. Situação: aceita.

## Contexto
Os workflows publicam os pacotes. Uma etiqueta como `@v5` pode ser movida pelo autor da ação, e um código diferente passaria a rodar na publicação. O Ruff e o SonarCloud não avisam sobre isso nem sobre dependências com falha.

## Decisões
- Toda ação é apontada pelo código exato (hash de 40 caracteres), com a versão em um comentário.
- **CodeQL** analisa Python, C# e os workflows, em cada pull request e toda semana.
- **Dependabot** abre pull requests toda semana para ações, dependências do Python e do C#.
- `SECURITY.md` pede relato particular.

## Consequências
- Atualizações chegam como pull requests e precisam ser revisadas antes do merge.
- Uma dependência atualizada pode mudar o resultado: os testes precisam passar antes.
