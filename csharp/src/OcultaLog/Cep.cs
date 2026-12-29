using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta CEP (ADR 0014).</summary>
public static class Cep
{
    // Com traço: 85800-000 ou 85.800-000. Não pode ser pedaço de um código maior.
    private static readonly Regex Procura = new(
        @"(?<![0-9A-Za-z.-])(?:\d{5}|\d{2}\.\d{3})-\d{3}(?![0-9A-Za-z]|-\d)",
        RegexOptions.CultureInvariant, Tempo.Limite);

    // 8 números juntos parecem qualquer coisa: só depois da palavra "cep".
    private static readonly Regex ComContexto = new(
        @"(?<antes>(?<![A-Za-z])cep[""']?[ \t]*(?:[:=][ \t]*)?[""']?)(?<cep>\d{8})(?![0-9A-Za-z-])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Troca cada CEP do texto por [CEP].</summary>
    public static string Ocultar(string texto, string? chave = null)
    {
        texto = Procura.Replace(texto, achado =>
            Codigo.Rotulo("CEP", new string(achado.Value.Where(char.IsDigit).ToArray()), chave));

        return ComContexto.Replace(texto, achado =>
            achado.Groups["antes"].Value + Codigo.Rotulo("CEP", achado.Groups["cep"].Value, chave));
    }
}
