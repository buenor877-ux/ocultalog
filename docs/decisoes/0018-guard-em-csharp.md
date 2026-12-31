# ADR 0018. Guard em C#

Data: 31/12/2026. Situação: aceita.

## Contexto
O `ocultalog-guard` só se instalava pelo Python. Quem programa em C# precisava instalar outra linguagem para usar.

## Decisões
- Ferramenta .NET no pacote `OcultaLog.Guard`, com o mesmo comando, as mesmas opções e o mesmo `.ocultalog-guard`.
- Compilada para .NET 8, com `RollForward` para rodar também em versões mais novas.
- As linhas de teste ficam em `casos/guard.json`, usadas pelas duas versões.
- Linha que estoura o tempo limite da busca barra o commit: sem conferir não se libera.

## Consequências
- Duas implementações para manter. Os casos compartilhados avisam quando divergem.
- Quem instalar as duas tem dois comandos com o mesmo nome; vale o primeiro do `PATH`.
