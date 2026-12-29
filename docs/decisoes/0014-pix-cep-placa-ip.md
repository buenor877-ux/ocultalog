# ADR 0014. Chave Pix, CEP, placa e IP

Data: 29/12/2026. Situação: aceita; palavras de contexto ampliadas no [ADR 0015](0015-ajustes-da-0-4.md).

## Contexto
Esses quatro dados apareciam no log. Os formatos se parecem com coisas que o log precisa mostrar: identificadores de requisição, números de norma, versões e endereços da própria máquina.

## Decisões
| Dado | Oculta | Deixa visível | Motivo |
|---|---|---|---|
| Chave Pix aleatória | Depois de `pix` ou `chave aleatória` | UUID sozinho | O mesmo formato identifica requisições |
| CEP | Com traço; 8 números depois de `cep` | 8 números sozinhos | Números soltos são comuns |
| Placa | Mercosul em maiúsculas; antiga depois de `placa` | `ISO-8859`, `ABC-1234` sozinho | A antiga se confunde com normas e chamados |
| IP | IPv4 e IPv6 públicos | Redes internas, `::1`, número depois de `versão` | Só o público aponta para alguém; o interno ajuda a achar erros |

A chave Pix é procurada antes dos números, para nenhuma outra regra cortar um pedaço dela. CEP, placa e IP vêm depois do telefone.

## Consequências
- O IP público passa a sumir por padrão. Quem precisa dele pode liberar um campo (`liberar_campos=("ip",)`), mas não um IP solto no meio do texto.
- Chave Pix e placa antiga sem a palavra antes continuam aparecendo.
- O motor ficou mais lento (quatro buscas a mais).
