using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta chave Pix aleatória (ADR 0014).</summary>
public static class Pix
{
    // O mesmo formato é usado em identificador de requisição: só vale quando antes vem pix, chave, recebedor ou pagador.
    private static readonly Regex Procura = new(
        @"(?<antes>(?<![A-Za-z])(?:pix|chave|recebedor|pagador)"
        + @"(?:[ _-]?(?:key|chave|aleat[oó]ria|destino)){0,2}"
        + @"[""']?[ \t]*(?:[:=][ \t]*)?[""']?)"
        + @"(?<uuid>[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12})(?![0-9A-Za-z-])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Troca cada chave Pix aleatória do texto por [PIX].</summary>
    public static string Ocultar(string texto, string? chave = null) =>
        Procura.Replace(texto, achado =>
            achado.Groups["antes"].Value
            + Codigo.Rotulo("PIX", achado.Groups["uuid"].Value.ToLowerInvariant(), chave));
}
