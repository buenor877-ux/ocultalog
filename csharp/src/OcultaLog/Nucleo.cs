namespace OcultaLog;

/// <summary>Núcleo do OcultaLog: recebe um texto e devolve o texto com os dados pessoais ocultados.</summary>
public static class Nucleo
{
    // A ordem importa (ADR 0004): o maior e mais específico vem primeiro,
    // para um tipo não cortar um pedaço de outro.
    private static readonly Func<string, string?, string>[] Ordem =
    [
        Tokens.Ocultar, Emails.Ocultar, Cnpj.Ocultar, Cartao.Ocultar, Cpf.Ocultar, Telefone.Ocultar,
    ];

    /// <summary>
    /// Oculta campos marcados, token, e-mail, CNPJ, cartão, CPF e telefone (ADR 0004, 0005, 0007 e 0012).
    /// Com OCULTALOG_CHAVE no ambiente, e-mail, CNPJ, CPF e telefone ganham um código (ADR 0006).
    /// </summary>
    /// <param name="texto">O texto a proteger.</param>
    /// <param name="ocultarCamposExtra">Campos a ocultar além dos padrões (RF06).</param>
    /// <param name="liberarCampos">Campos cujo valor não é procurado nem ocultado (RF07).</param>
    public static string Ocultar(
        string texto,
        IEnumerable<string>? ocultarCamposExtra = null,
        IEnumerable<string>? liberarCampos = null) =>
        Ocultar(texto, ocultarCamposExtra, liberarCampos, Codigo.LerChave());

    internal static string Ocultar(
        string texto,
        IEnumerable<string>? ocultarCamposExtra,
        IEnumerable<string>? liberarCampos,
        string? chave)
    {
        if (!string.IsNullOrEmpty(chave))
        {
            texto = texto.Replace(chave, "[CHAVE]"); // a chave nunca vai para o log (RNF05)
        }

        var liberados = new HashSet<string>(
            (liberarCampos ?? []).Select(n => n.Trim().ToLowerInvariant()), StringComparer.Ordinal);
        var marcados = Campos.OcultosPadrao
            .Concat(ocultarCamposExtra ?? [])
            .Where(n => !liberados.Contains(n.Trim().ToLowerInvariant())); // liberar vence (ADR 0005)

        texto = Campos.Ocultar(texto, marcados);
        (texto, var guardados) = Campos.ReservarLiberados(texto, liberados);
        foreach (var ocultarUmTipo in Ordem)
        {
            texto = ocultarUmTipo(texto, chave);
        }

        return Campos.DevolverLiberados(texto, guardados);
    }
}
