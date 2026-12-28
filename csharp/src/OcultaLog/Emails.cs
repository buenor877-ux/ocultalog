using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta e-mail em um texto (RF04).</summary>
public static class Emails
{
    // A arroba é opcional de propósito: assim um trecho longo sem arroba é percorrido uma vez só.
    // Exigir a arroba fazia a busca recomeçar em cada letra e travava com textos grandes (ADR 0012).
    private static readonly Regex Procura = new(
        @"[A-Za-z0-9._%+-]+(?<dominio>@[A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,})?",
        RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Troca cada e-mail do texto por [EMAIL].</summary>
    public static string Ocultar(string texto, string? chave = null) =>
        // maiúsculas e minúsculas são o mesmo e-mail
        Procura.Replace(texto, achado => achado.Groups["dominio"].Success
            ? Codigo.Rotulo("EMAIL", achado.Value.ToLowerInvariant(), chave)
            : achado.Value);
}
