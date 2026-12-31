namespace OcultaLog;

/// <summary>Núcleo do OcultaLog: recebe um texto e devolve o texto com os dados pessoais ocultados.</summary>
public static class Nucleo
{
    // Cada busca só roda se o texto tem o mínimo para ela achar algo (ADR 0015).
    private static readonly Func<string, bool> TemToken = t =>
        t.Contains("eyJ", StringComparison.Ordinal) || t.Contains("bearer", StringComparison.OrdinalIgnoreCase);
    private static readonly Func<string, bool> TemArroba = t => t.Contains('@');
    private static readonly Func<string, bool> TemTraco = t => t.Contains('-');
    private static readonly Func<string, bool> TemNumero = t => t.Any(char.IsDigit);

    // A ordem importa (ADR 0004): o maior e mais específico vem primeiro,
    // para um tipo não cortar um pedaço de outro.
    private static readonly (Func<string, bool> PodeTer, Func<string, string?, string> Ocultar)[] Ordem =
    [
        (TemToken, Tokens.Ocultar),
        (TemArroba, Emails.Ocultar),
        (TemTraco, Pix.Ocultar), // antes dos números, para nenhum cortar um pedaço da chave
        (TemNumero, Cnpj.Ocultar),
        (TemNumero, Cartao.Ocultar),
        (TemNumero, Cpf.Ocultar),
        (TemNumero, Telefone.Ocultar),
        (TemNumero, Cep.Ocultar),
        (TemNumero, Placa.Ocultar),
        (TemNumero, Ip.Ocultar),
    ];

    // Tipos que podem ser desligados por inteiro com liberarCampos (ADR 0017).
    private static readonly Dictionary<Func<string, string?, string>, string> Desligaveis = new()
    {
        [Cep.Ocultar] = "cep",
        [Placa.Ocultar] = "placa",
        [Ip.Ocultar] = "ip",
    };

    /// <summary>
    /// Oculta campos marcados, token, e-mail, Pix, CNPJ, cartão, CPF, telefone, CEP, placa e IP.
    /// Com OCULTALOG_CHAVE no ambiente, os dados pessoais ganham um código (ADR 0006).
    /// </summary>
    /// <param name="texto">O texto a proteger.</param>
    /// <param name="ocultarCamposExtra">Campos a ocultar além dos padrões (RF06).</param>
    /// <param name="liberarCampos">
    /// Campos cujo valor não é procurado nem ocultado (RF07).
    /// "ip", "cep" e "placa" também desligam a busca desse tipo no texto inteiro.
    /// </param>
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

        bool podeTerCampo = texto.Contains(':') || texto.Contains('='); // sem eles não há campo
        if (podeTerCampo)
        {
            texto = Campos.Ocultar(texto, marcados);
        }

        (texto, var guardados) = Campos.ReservarLiberados(texto, podeTerCampo ? liberados : []);
        foreach (var (podeTer, ocultarUmTipo) in Ordem)
        {
            bool desligado = Desligaveis.TryGetValue(ocultarUmTipo, out string? tipo) && liberados.Contains(tipo);
            if (!desligado && podeTer(texto))
            {
                texto = ocultarUmTipo(texto, chave);
            }
        }

        return Campos.DevolverLiberados(texto, guardados);
    }
}
