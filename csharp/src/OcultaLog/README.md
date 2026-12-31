# OcultaLog

Oculta dados pessoais brasileiros e segredos (CPF, CNPJ, e-mail, telefone, cartão, chave Pix, CEP, placa, IP público, tokens e campos como `nome` e `senha`) em um texto, **antes que ele seja gravado em um log**.

Se você usa Serilog, instale o pacote [`OcultaLog.Serilog`](https://www.nuget.org/packages/OcultaLog.Serilog), que já traz este.

```csharp
using OcultaLog;

string seguro = Nucleo.Ocultar("Erro no cadastro do CPF 123.456.789-09");
// Erro no cadastro do CPF [CPF]
```

Com a variável de ambiente `OCULTALOG_CHAVE` (32 caracteres ou mais), o mesmo dado vira sempre o mesmo código, como `[CPF:48a522a8]`. A chave é um segredo: não a coloque no código nem no Git.

## Limites
- **Não garante que uma empresa cumpre a LGPD.** Ajuda a reduzir o risco.
- Não encontra nome ou diagnóstico em texto livre.
- Cada busca tem limite de 2 segundos. Se estourar, `Nucleo.Ocultar` lança `RegexMatchTimeoutException`: não grave o texto original nesse caso.

A lista de campos ocultados e os demais limites estão no [README do projeto](https://github.com/buenor877-ux/ocultalog/blob/main/python/README.md). As regras são as mesmas do pacote Python.

## Desligar IP, CEP ou placa
Liberar `ip`, `cep` ou `placa` mantém esse tipo visível em qualquer lugar do texto: `liberarCampos: ["ip"]`.
