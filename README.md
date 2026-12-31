# OcultaLog

[![CI](https://github.com/buenor877-ux/ocultalog/actions/workflows/ci.yml/badge.svg)](https://github.com/buenor877-ux/ocultalog/actions/workflows/ci.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=buenor877-ux_priva&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=buenor877-ux_priva)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=buenor877-ux_priva&metric=coverage)](https://sonarcloud.io/summary/new_code?id=buenor877-ux_priva)

Oculta dados pessoais brasileiros **antes que sejam gravados nos logs**, em Python e C#.

> **Versão 0.6.0.** O pacote Python está no [PyPI](https://pypi.org/project/ocultalog/); o C# está no NuGet: [`OcultaLog`](https://www.nuget.org/packages/OcultaLog) e [`OcultaLog.Serilog`](https://www.nuget.org/packages/OcultaLog.Serilog). Teste com os seus logs e leia os [limites](python/README.md) antes de usar em um sistema real.

## Como usar
```powershell
py -m pip install ocultalog
```

```python
import logging
from ocultalog.log import proteger

logging.basicConfig(filename="sistema.log")
proteger()  # depois de configurar o log

logging.error("CPF %s não encontrado", "123.456.789-09")
# grava: CPF [CPF] não encontrado
```

Além de CPF, CNPJ, e-mail e telefone, são ocultados chave Pix aleatória, CEP, placa, IP público, número de cartão (`[CARTAO]`), tokens `Bearer` e JWT (`[TOKEN]`) e campos marcados (`nome`, `senha`, `token`, `conta`...), que viram `[OCULTO]`. Para liberar um campo ou marcar outro:

```python
proteger(liberar_campos=("numero_pedido",), ocultar_campos=("cliente",))
```

Exemplo completo, com um erro de verdade: [`python/exemplos/cadastro.py`](python/exemplos/cadastro.py).

### C# e Serilog
```powershell
dotnet add package OcultaLog.Serilog
```

```csharp
using OcultaLog.Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File(OcultaLogTextFormatter.ComTemplate("{Message:lj}{NewLine}{Exception}"), "sistema.log")
    .CreateLogger();
```

Exemplo completo: [`csharp/exemplos/Cadastro`](csharp/exemplos/Cadastro/Program.cs). O C# usa os mesmos arquivos de [`casos/`](casos), e dá a mesma saída que o Python ([ADR 0009](docs/decisoes/0009-diferencas-entre-python-e-csharp.md)).

### ocultalog-guard: barrar dado pessoal no código
Procura CPF, CNPJ, e-mail, telefone, chave Pix, CEP, placa e IP público **escritos nos arquivos** (por exemplo, um CPF de verdade colado em um teste) e barra o commit. Funciona em qualquer projeto, de qualquer linguagem.

Instale pelo Python (`py -m pip install ocultalog`) ou pelo .NET (`dotnet tool install --global OcultaLog.Guard`). O comando é o mesmo:

```powershell
ocultalog-guard                    # confere todos os arquivos do Git
ocultalog-guard --staged           # confere só o que vai para o commit
ocultalog-guard --instalar-hook    # cria o pre-commit do Git
```

O valor achado nunca é mostrado, só `arquivo:linha: TIPO`. Para dado de mentira: escreva `ocultalog-guard: ok` em um comentário da linha, ou liste o arquivo em `.ocultalog-guard`. Veja o [ADR 0010](docs/decisoes/0010-priva-guard.md) e o [ADR 0018](docs/decisoes/0018-guard-em-csharp.md).

## Objetivo
Proteger os logs sem perder a capacidade de investigar erros: o mesmo dado vira sempre o mesmo código.

```text
Antes:  Erro no cadastro do CPF 123.456.789-09
Depois: Erro no cadastro do CPF [CPF:48a522a8]
```

Sem a variável de ambiente `OCULTALOG_CHAVE` (32 caracteres ou mais), sai só `[CPF]`. Veja o [ADR 0006](docs/decisoes/0006-calculo-do-codigo.md).

## Limites
- **Não garante que uma empresa cumpre a LGPD.** Ajuda a reduzir o risco.
- Não encontra sozinho informação em texto livre, como um nome no meio da frase.
- Oculta a mais de propósito em alguns casos.
- Usa somente dados fictícios neste repositório.

A lista completa de limites, os campos ocultados e a instalação estão no [README do pacote](python/README.md).

## Segurança
Para relatar uma falha em particular, veja o [SECURITY.md](SECURITY.md).

## Documentos
- [Visão](docs/01_visao.md)
- [Requisitos](docs/02_requisitos.md)
- [Arquitetura](docs/03_arquitetura.md)
- [Marcos](docs/04_marcos.md)

## Como desenvolver
Pré-requisitos: Python 3.12 ou mais novo e uv; .NET 10 para o C#.

```powershell
py -m uv run --project python python -m pytest python
```

```powershell
dotnet test csharp/OcultaLog.sln
```

## Licença
[MIT](LICENSE)
