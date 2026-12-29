using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta placa de veículo (ADR 0014).</summary>
public static class Placa
{
    // Mercosul (ABC1D23), só em maiúsculas: o formato é próprio o bastante para valer sozinho.
    private static readonly Regex Procura = new(
        @"(?<![0-9A-Za-z_-])[A-Z]{3}\d[A-Z]\d{2}(?![0-9A-Za-z_-])",
        RegexOptions.CultureInvariant, Tempo.Limite);

    // O formato antigo (ABC-1234) se confunde com códigos como ISO-8859: só depois de placa, veículo, carro ou moto.
    private static readonly Regex ComContexto = new(
        @"(?<antes>(?<![A-Za-z])(?:placa|plate|ve[ií]culo|carro|moto)[""']?[ \t]*(?:[:=][ \t]*)?[""']?)"
        + @"(?<placa>[A-Z]{3}-?\d[A-Z0-9]\d{2})(?![0-9A-Za-z_-])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Troca cada placa do texto por [PLACA].</summary>
    public static string Ocultar(string texto, string? chave = null)
    {
        texto = Procura.Replace(texto, achado => Codigo.Rotulo("PLACA", achado.Value, chave));

        return ComContexto.Replace(texto, achado =>
            achado.Groups["antes"].Value + Codigo.Rotulo(
                "PLACA", achado.Groups["placa"].Value.Replace("-", "").ToUpperInvariant(), chave));
    }
}
