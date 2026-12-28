using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta token de acesso escrito solto no texto (ADR 0012).</summary>
public static class Tokens
{
    // JWT: três partes separadas por ponto, a primeira começando em "eyJ"
    private static readonly Regex ProcuraJwt = new(
        @"(?<![A-Za-z0-9_-])eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]*",
        RegexOptions.CultureInvariant, Tempo.Limite);

    // "Bearer" seguido de um valor longo; palavras comuns depois de Bearer são mais curtas
    private static readonly Regex ProcuraBearer = new(
        @"(?<![A-Za-z0-9_])(?<antes>[Bb][Ee][Aa][Rr][Ee][Rr][ \t]+)[A-Za-z0-9._~+/=-]{16,}",
        RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Troca cada token do texto por [TOKEN]. Não ganha código: não há o que acompanhar.</summary>
    public static string Ocultar(string texto, string? chave = null)
    {
        texto = ProcuraBearer.Replace(texto, achado => achado.Groups["antes"].Value + "[TOKEN]");
        return ProcuraJwt.Replace(texto, "[TOKEN]");
    }
}
