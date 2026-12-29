# ADR 0015. Palavras de contexto, velocidade e guard

Data: 29/12/2026. Situação: aceita.

## Contexto
Chave Pix e placa antiga escapavam quando vinham depois de outra palavra. Com quatro buscas a mais, o motor ficou mais lento. O `ocultalog-guard` não conhecia os dados novos.

## Decisões
- Pix vale depois de `pix`, `chave`, `recebedor` e `pagador`. Placa antiga, depois de `placa`, `plate`, `veículo`, `carro` e `moto`.
- Cada busca só roda se o texto tem o mínimo para achar algo: número, `@`, `-`, `eyJ` ou `bearer`. Os campos, só se há `:` ou `=`. O resultado não muda.
- O guard procura também Pix, CEP, placa e IP público. Os IPs das faixas de documentação são aceitos.
- O guard conta os marcadores antes e depois: o texto `[CPF]` escrito no código não é dado.

## Consequências
- Pix e placa antiga sem nenhuma dessas palavras continuam aparecendo.
- `chave:` seguida de um UUID é ocultada mesmo que não seja uma chave Pix.
- Quem já usa o guard pode passar a ter linhas barradas (CEP e IP de configuração).
