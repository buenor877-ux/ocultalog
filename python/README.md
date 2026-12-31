# OcultaLog

Oculta dados pessoais brasileiros e segredos (CPF, CNPJ, e-mail, telefone, cartão, chave Pix, CEP, placa, IP, tokens e campos como `nome` e `senha`) **antes que sejam gravados nos logs**.

## O problema
Programas gravam logs para investigar erros, e neles acabam indo CPF, e-mail e nome de clientes. Esses arquivos são copiados, enviados para outros serviços e guardados por meses. O OcultaLog troca o dado antes da gravação.

```text
Antes:  Erro no cadastro do CPF 123.456.789-09
Depois: Erro no cadastro do CPF [CPF]
```

## Instalação
Precisa de Python 3.12 ou mais novo.

```powershell
py -m pip install ocultalog
```

## Primeiro log
```python
import logging
from ocultalog.log import proteger

logging.basicConfig(filename="sistema.log")
proteger()  # depois de configurar o log

logging.error("CPF %s não encontrado", "123.456.789-09")
# grava: CPF [CPF] não encontrado
```

Saídas de log adicionadas **depois** do `proteger()` ficam sem proteção.

## Achados no meio do texto
| O quê | Vira | Condição |
|---|---|---|
| CPF, CNPJ, e-mail, telefone | `[CPF]`, `[CNPJ]`, `[EMAIL]`, `[TELEFONE]` | |
| Cartão | `[CARTAO]` | 15 ou 16 números, começo de bandeira e dígito verificador certo |
| Chave Pix aleatória | `[PIX]` | Só depois de `pix`, `chave`, `recebedor` ou `pagador` |
| CEP | `[CEP]` | `85800-000`; os 8 números juntos, só depois de `cep` |
| Placa | `[PLACA]` | Mercosul (`ABC1D23`); o formato antigo, só depois de `placa`, `veículo`, `carro` ou `moto` |
| IP público | `[IP]` | IPv4 e IPv6. Endereços internos (`127.0.0.1`, `10.x`, `192.168.x`, `::1`) continuam visíveis |
| Token | `[TOKEN]` | JWT (`eyJ...`) ou `Bearer` seguido de 16 caracteres ou mais |

## Campos ocultados pelo nome
O valor vira `[OCULTO]` quando vem depois de um destes nomes e de `:` ou `=`:

| Grupo | Campos |
|---|---|
| Nome | `nome`, `nome_completo`, `sobrenome`, `nome_mae`, `nome_pai`, `full_name`, `first_name`, `last_name`, `surname` |
| Documento e nascimento | `rg`, `data_nascimento`, `birth_date` |
| Endereço | `endereco`, `endereço` |
| Saúde | `diagnostico`, `diagnóstico`, `diagnosis` |
| Banco | `agencia`, `agência`, `conta`, `chave_pix`, `cartao`, `cartão`, `card_number` |
| Segredos | `senha`, `password`, `passwd`, `pwd`, `secret`, `client_secret`, `token`, `access_token`, `refresh_token`, `api_key`, `apikey`, `api-key`, `authorization` |

Quando o valor é uma estrutura (`endereco: {...}`, `nome: [...]`), ela é ocultada inteira. Se não fechar, tudo o que vem depois é ocultado.

**Só esses.** Um campo com outro nome (por exemplo `cliente`) não é ocultado. `name` e `address` ficam de fora de propósito, porque são comuns em logs que não falam de pessoas: em um programa em inglês, marque-os com `ocultar_campos=("name", "address")`.

Para marcar outro campo ou liberar um destes:

```python
proteger(ocultar_campos=("cliente",), liberar_campos=("conta", "numero_pedido"))
```

### Desligar IP, CEP ou placa
Liberar `ip`, `cep` ou `placa` mantém esse tipo visível em **qualquer lugar** do texto, não só no campo. Os outros dados continuam ocultados.

```python
proteger(liberar_campos=("ip",))  # útil para investigar erros de rede
```

## Código estável (opcional)
Com a variável de ambiente `OCULTALOG_CHAVE` (32 caracteres ou mais), o mesmo dado vira sempre o mesmo código, como `[CPF:48a522a8]`. Sem ela, sai só `[CPF]`. A chave é um segredo: quem a tem consegue testar CPFs e descobrir qual gerou cada código.

```powershell
py -c "import secrets; print(secrets.token_hex(32))"
```

## ocultalog-guard: barrar dado pessoal no código
Quem usa só C# pode instalar o mesmo comando com `dotnet tool install --global OcultaLog.Guard`. O pacote também traz um comando que procura CPF, CNPJ, e-mail, telefone, chave Pix, CEP, placa e IP público **escritos nos arquivos** de um repositório Git e barra o commit.

```powershell
ocultalog-guard                    # confere todos os arquivos do Git
ocultalog-guard --instalar-hook    # passa a conferir antes de cada commit
```

Para aceitar um dado de mentira, escreva `ocultalog-guard: ok` em um comentário na linha, ou liste o arquivo em `.ocultalog-guard`. IPs das faixas reservadas para documentação (como `203.0.113.10`) são aceitos. Ele confere o texto linha por linha e não olha o histórico do Git.

## Limites
- **Não garante que uma empresa cumpre a LGPD.** Ajuda a reduzir o risco.
- Não encontra nome ou diagnóstico em texto livre (`Cliente Maria não encontrada`).
- Valor sem aspas e com vírgula deixa o resto à mostra (`nome: Silva, Maria`).
- Senha sem aspas e com vírgula ou `;` deixa o resto à mostra (`senha=abc,123`).
- Um nome diferente dos da lista (`db_senha`, `minha_senha`) não é reconhecido, e outros formatos de chave e token também não.
- Um dígito colado antes ou depois de um CPF faz o número ser tratado como outro, maior, e ele não é ocultado.
- Chave Pix sem a palavra antes, e placa antiga sem a palavra antes, **não** são ocultadas.
- Um número de 5 e 3 algarismos com traço é tratado como CEP, mesmo que seja outra coisa. Um número de versão com quatro partes pode ser tratado como IP se não vier depois de `versão`, `version`, `release` ou `build`.
- Dentro de 32 ou mais caracteres seguidos de `0` a `9` e `a` a `f` (identificador de contêiner, de commit) não se procura CPF.
- Um número qualquer de 15 ou 16 algarismos pode, por acaso, passar na conta de cartão e ser ocultado.
- Oculta a mais de propósito: `nome: relatorio.csv` e qualquer 11 números seguidos também somem.
- CNPJ com letras e dígito errado, e telefone fixo sem DDD, só são ocultados com a palavra antes (`cnpj`, `telefone`, `tel`, `fone`, `celular`, `phone`).
- O mesmo telefone sem DDD, ou só com números, ganha um código diferente.

## Lentidão
Medida em um computador com Windows 11 e Python 3.14.7: na 0.4.0, cerca de 30 microssegundos por mensagem curta. Em 2 mil caracteres, cerca de 0,1 milissegundo sem números e 1,4 milissegundo com números. Em outro computador o número muda.

## Licença
[MIT](https://github.com/buenor877-ux/ocultalog/blob/main/LICENSE)
