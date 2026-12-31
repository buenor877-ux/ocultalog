# Roteiro de teste com uso real

Objetivo: descobrir onde a explicação falha, o que escapa e o que some sem precisar.

**Regra:** nunca envie o log, um pedaço dele ou um dado que apareceu. Anote só contagens, números de linha e o **tipo** do problema.

## Teste 1. Instalar seguindo só o README
Quem faz: uma pessoa que não conhece o projeto. Não ajude; só observe.

1. Entregue o link https://github.com/buenor877-ux/ocultalog
2. Peça: "instale e grave um log que esconda um CPF".
3. Use só dados inventados, como o CPF `123.456.789-09`.

Anote:
- Quanto tempo levou até o primeiro log com `[CPF]`?
- Onde a pessoa parou, errou ou perguntou algo?
- Que palavra ou passo ela não entendeu?

## Teste 2. Rodar em um log de verdade
Quem faz: você, no seu computador, com um log que você tem o direito de ler. O comando só lê o arquivo e não envia nada.

```powershell
py -m pip install ocultalog
```

Baixe o [contar_log.py](../python/medicao/contar_log.py) e rode, na pasta onde ele está:

```powershell
py contar_log.py C:\caminho\sistema.log
```

Depois, abra o log e confira:
- **O que escapou:** olhe as linhas apontadas em "Continuou visível" e procure também nomes e endereços escritos no meio do texto.
- **O que sumiu sem precisar:** algum tipo tem contagem muito maior do que você esperava?

Anote:

| Pergunta | Resposta |
|---|---|
| Que tipo de sistema gera o log? | |
| Saída do comando (pode colar: só tem contagens) | |
| Que tipo de dado escapou? Em que formato, com um exemplo **inventado** | |
| O que foi ocultado sem ser dado pessoal? | |
| Ficou lento? | |

## O que fazer com as respostas
Cada problema entra na tabela "Problemas conhecidos" de [04_marcos.md](04_marcos.md), com um caso inventado em `casos/` antes da correção.
