# OcultaLog.Guard

Barra o commit quando há **CPF, CNPJ, e-mail, telefone, chave Pix, CEP, placa ou IP público escrito no código**. Funciona em qualquer projeto com Git, de qualquer linguagem. Precisa do .NET 8 ou mais novo.

```powershell
dotnet tool install --global OcultaLog.Guard
ocultalog-guard                    # confere todos os arquivos do Git
ocultalog-guard --instalar-hook    # passa a conferir antes de cada commit
```

O valor achado nunca é mostrado, só o arquivo, a linha e o tipo. Para aceitar um dado de mentira, escreva `ocultalog-guard: ok` em um comentário na linha, ou liste o arquivo em `.ocultalog-guard`. IPs das faixas reservadas para documentação (como `203.0.113.10`) e e-mails de `example.com` são aceitos.

Ele confere o texto linha por linha, pula arquivos binários e maiores que 1 MB, e não olha o histórico do Git.
