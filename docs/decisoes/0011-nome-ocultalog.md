# ADR 0011. O projeto passa a se chamar OcultaLog

Data: 27/12/2026. Situação: aceita (decisão do Leonardo).

## Contexto
Existe um produto da Microsoft chamado **Priva**, também de privacidade, e o nuget.org recusou o pacote `Priva.Serilog` porque o nome é reservado. Manter o nome geraria confusão.

## Decisão
- O nome é **OcultaLog** (oculta + log). Em 27/12/2026 não aparecia no PyPI, no NuGet, no npm nem em nomes de repositórios do GitHub. Marca registrada (INPI) **não** foi consultada.
- Muda tudo o que o usuário vê:

| Antes | Agora |
|---|---|
| `pip install priva`, `import priva` | `pip install ocultalog`, `import ocultalog` |
| `priva-guard`, `.priva-guard` | `ocultalog-guard`, `.ocultalog-guard` |
| `PRIVA_CHAVE` | `OCULTALOG_CHAVE` |
| NuGet `Priva`, `PrivaSerilog` | NuGet `OcultaLog`, `OcultaLog.Serilog` |
| `PrivaTextFormatter` | `OcultaLogTextFormatter` |

- Os códigos gerados não mudam: a mesma chave dá o mesmo código.
- A chave do projeto no SonarCloud continua `buenor877-ux_priva`, para não perder o histórico.
- ADRs e relatórios antigos continuam falando "Priva": contam o que aconteceu na época.

## Alternativas descartadas
- `redactlog`: livre nos registros, mas há repositórios no GitHub com esse nome, um deles em Python com o mesmo fim.
- Manter `priva`.

## Consequências
- É preciso publicar os pacotes de novo, com cadastro novo no PyPI e ajuste da política no NuGet.
- Os pacotes antigos (versão 0.1.0) **não podem ser apagados**. Devem ser marcados como descontinuados, apontando para os novos.
- Sem compatibilidade com o nome antigo: os pacotes tinham sido publicados havia pouco.
