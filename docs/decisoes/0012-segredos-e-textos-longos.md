# ADR 0012. Segredos, cartão, campo com estrutura e textos longos

Data: 28/12/2026. Situação: aceita.

## Contexto
Um teste depois da 0.1.0 mostrou que senhas, tokens e cartão escrito solto iam para o log, e que um campo com estrutura só era ocultado até a primeira vírgula. Um trecho longo sem espaços travava o motor: 20 mil caracteres levavam cerca de 700 ms, e o tempo crescia com o quadrado do tamanho.

## Decisões
- **Textos longos:** a causa era a busca de e-mail, que recomeçava em cada letra. A arroba passou a ser opcional na expressão, e o trecho é percorrido uma vez só. O resultado não muda.
- **Segredos por nome de campo:** `senha`, `password`, `token`, `api_key`, `authorization` e parecidos entram na lista padrão.
- **Tokens soltos:** só os formatos com marca clara, JWT e `Bearer` + 16 caracteres ou mais. Saem como `[TOKEN]`, sem código.
- **Cartão solto:** 15 ou 16 números com começo de bandeira e conta de Luhn certa, como `[CARTAO]`.
- **Estrutura:** um campo cujo valor começa com `{`, `[` ou `(` é ocultado até o fechamento. Sem fechamento, até o fim do texto: oculta a mais, nunca a menos.
- **Sem Rust:** a correção foi na expressão. A decisão sobre uma ferramenta em Rust para limpar logs antigos continua em aberto.

## Consequências
- Quem tinha um campo chamado `token` ou `secret` que não é segredo precisa liberá-lo com `liberar_campos`.
- Um número de 16 algarismos pode passar na conta de cartão por acaso.
