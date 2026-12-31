# Relatório 14. Primeiro teste com um log de verdade

## O que foi feito
Em 31/12/2026, o `contar_log.py` rodou no maior log do Docker Desktop do computador do Leonardo, com a 0.4.0. Só o formato dos achados foi analisado, com os algarismos trocados.

| Medida | Resultado |
|---|---|
| Linhas | 4.947 |
| Linhas alteradas | 60 |
| `IP` | 42, todos públicos de verdade, em respostas de DNS e linhas `Add`/`Remove` |
| `NUMERO` | 32, todos no meio de identificadores de contêiner |
| Linhas com `@` que sobraram | 5, nenhuma era e-mail |

## O que mudou
- Corrigido o `NUMERO` dentro de identificadores (ADR 0016). No mesmo log, as linhas alteradas caíram de 60 para 28.
- Publicada a 0.4.1 no PyPI e no NuGet em 31/12/2026; instalação conferida nas duas linguagens.

## Limites do teste
- É o log de um programa, provavelmente sem dados de clientes: não mostra o que escapa.
- Falta uma pessoa instalar seguindo só o README.
