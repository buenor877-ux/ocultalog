# OcultaLog.Serilog

Liga o [OcultaLog](https://www.nuget.org/packages/OcultaLog) ao Serilog: CPF, CNPJ, e-mail, telefone, cartão, chave Pix, CEP, placa, IP público, tokens e campos como `nome` e `senha` são ocultados **antes que o log seja gravado**, inclusive o texto das exceções.

```powershell
dotnet add package OcultaLog.Serilog
```

```csharp
using OcultaLog.Serilog;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File(OcultaLogTextFormatter.ComTemplate("{Message:lj}{NewLine}{Exception}"), "sistema.log")
    .CreateLogger();

Log.Information("Cadastrando {Cpf}", "123.456.789-09");
// grava: Cadastrando [CPF]
```

## Limites
- **Só ficam protegidas as saídas configuradas com este formatador.** Cada `WriteTo` precisa dele. Saídas que não aceitam um formatador, como as que enviam dados estruturados a outro serviço, ficam sem proteção.
- **Não garante que uma empresa cumpre a LGPD.** Ajuda a reduzir o risco.
- Não encontra nome ou diagnóstico em texto livre.
- Se algo falhar ao ocultar, é gravado `[FALHA AO OCULTAR]` no lugar da mensagem.

As regras são as mesmas do [pacote Python](https://github.com/buenor877-ux/ocultalog/blob/main/python/README.md).

## Desligar IP, CEP ou placa
Liberar `ip`, `cep` ou `placa` mantém esse tipo visível em qualquer lugar do texto: `liberarCampos: ["ip"]`.
