using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta número de cartão escrito solto no texto (ADR 0012).</summary>
public static class Cartao
{
    // 16 números (em grupos de 4 ou juntos) ou 15 (American Express: 4, 6 e 5 ou juntos)
    private static readonly Regex Procura = new(
        @"(?<![0-9A-Za-z])(?:\d{4}(?<a>[ -])\d{4}\k<a>\d{4}\k<a>\d{4}"
        + @"|\d{4}(?<b>[ -])\d{6}\k<b>\d{5}"
        + @"|\d{15,16})(?![0-9A-Za-z])",
        RegexOptions.CultureInvariant, Tempo.Limite);

    // começos usados pelas bandeiras
    private static readonly Regex ComecoDe16 = new("^(?:4|5[0-9]|2[2-7]|6)", RegexOptions.CultureInvariant, Tempo.Limite);
    private static readonly Regex ComecoDe15 = new("^3[47]", RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Confere o começo da bandeira e o dígito verificador (conta de Luhn).</summary>
    public static bool Valido(string numeros)
    {
        if (numeros.Length is not (15 or 16) || !(numeros.Length == 15 ? ComecoDe15 : ComecoDe16).IsMatch(numeros))
        {
            return false;
        }

        int soma = 0;
        for (int posicao = 0; posicao < numeros.Length; posicao++)
        {
            int valor = (int)char.GetNumericValue(numeros[numeros.Length - 1 - posicao]) * (posicao % 2 == 1 ? 2 : 1);
            soma += valor > 9 ? valor - 9 : valor;
        }

        return soma % 10 == 0;
    }

    /// <summary>Troca cada número de cartão do texto por [CARTAO].</summary>
    public static string Ocultar(string texto, string? chave = null) =>
        Procura.Replace(texto, achado =>
        {
            string numeros = string.Concat(achado.Value.Where(char.IsDigit));
            return Valido(numeros) ? Codigo.Rotulo("CARTAO", numeros, chave) : achado.Value;
        });
}
