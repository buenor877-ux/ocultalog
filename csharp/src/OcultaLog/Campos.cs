using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>
/// Campos marcados e liberados (RF06 e RF07).
/// Um campo é um nome seguido de ':' ou '=' e do valor, como em "nome: Maria Teste",
/// "nome=Maria" ou "{'nome': 'Maria Teste'}" (ADR 0005).
/// </summary>
public static class Campos
{
    public const string Oculto = "[OCULTO]";

    /// <summary>Campos que o OcultaLog oculta sem ninguém pedir (RF06).</summary>
    public static readonly IReadOnlyList<string> OcultosPadrao =
    [
        "nome", "nome_completo", "sobrenome", "diagnostico", "diagnóstico",
        "agencia", "agência", "conta", "chave_pix",
        // outros dados pessoais
        "nome_mae", "nome_pai", "rg", "data_nascimento", "endereco", "endereço", "cartao", "cartão",
        // nomes em inglês
        "full_name", "first_name", "last_name", "surname", "birth_date", "diagnosis", "card_number",
        // segredos: dão acesso ao sistema se vazarem (ADR 0012)
        "senha", "password", "passwd", "pwd", "secret", "client_secret", "token", "access_token",
        "refresh_token", "api_key", "apikey", "api-key", "authorization",
    ];

    // Marcadores que guardam o lugar de um valor liberado enquanto o núcleo procura dados.
    private const string InicioDaReserva = "\ue000";
    private const string FimDaReserva = "\ue001";

    // Valor solto de um campo marcado: vai até , ; | quebra de linha ou fecha ) ] }. Pode ocultar a mais.
    private const string ValorSoltoMarcado = @"[^\s,;|)\]}][^,;|\r\n)\]}]*";

    // Valor solto de um campo liberado: só uma palavra. Dados que vêm depois continuam ocultados.
    private const string ValorSoltoLiberado = @"[^\s,;|)\]}]+";

    private static readonly ConcurrentDictionary<string, Regex> Cache = new();

    /// <summary>Nomes em minúsculas, sem repetir e sem vazios, em ordem estável.</summary>
    internal static string[] Normalizar(IEnumerable<string> nomes) =>
        nomes.Select(n => n.Trim().ToLowerInvariant())
            .Where(n => n.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();

    private static Regex ProcuraCampo(string[] nomes, string valorSolto, bool comEstrutura = false)
    {
        string chave = string.Join("\u0001", nomes) + "\u0002" + valorSolto + "\u0002" + comEstrutura;
        // um valor que começa por { [ ou ( é uma estrutura, ocultada inteira
        string estrutura = comEstrutura ? @"|(?<estrutura>[{\[(])" : "";
        return Cache.GetOrAdd(chave, _ =>
        {
            string alternativas = string.Join("|", nomes.OrderByDescending(n => n.Length).Select(Regex.Escape));
            return new Regex(
                // o nome do campo inteiro, com a mesma ideia de "letra de palavra" do Python (não pega 'nome_arquivo' quando só 'nome' vale)
                $@"(?<prefixo>(?<![\p{{L}}\p{{N}}_])(?:{alternativas})[""']?[ \t]*[:=][ \t]*)"
                // valor entre aspas (aceita \' dentro) ou solto
                + @"(?:(?<aspa>[""'])(?<entre_aspas>(?:\\.|(?!\k<aspa>)[^\\])*)\k<aspa>"
                + estrutura
                + $"|(?<solto>{valorSolto}))",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Tempo.Limite);
        });
    }

    // Posição logo depois do fechamento da estrutura aberta em texto[inicio].
    // Sem fechamento, devolve o fim do texto: oculta a mais, nunca a menos.
    private static int FimDaEstrutura(string texto, int inicio)
    {
        var esperados = new Stack<char>();
        char aspa = '\0';
        for (int posicao = inicio; posicao < texto.Length; posicao++)
        {
            char caractere = texto[posicao];
            if (aspa != '\0')
            {
                if (caractere == '\\')
                {
                    posicao++; // pula o caractere escapado
                }
                else if (caractere == aspa)
                {
                    aspa = '\0';
                }
            }
            else if (caractere is '"' or '\'' && "{[(:=, \t\r\n".Contains(texto[posicao - 1]))
            {
                aspa = caractere; // apóstrofo no meio de uma palavra (D'Arc) não abre aspas
            }
            else if (caractere is '{' or '[' or '(')
            {
                esperados.Push(caractere == '{' ? '}' : caractere == '[' ? ']' : ')');
            }
            else if (esperados.Count > 0 && caractere == esperados.Peek())
            {
                esperados.Pop();
                if (esperados.Count == 0)
                {
                    return posicao + 1;
                }
            }
        }

        return texto.Length;
    }

    /// <summary>Troca o valor de cada campo marcado por [OCULTO] (RF06).</summary>
    public static string Ocultar(string texto, IEnumerable<string> nomes)
    {
        string[] normalizados = Normalizar(nomes);
        if (normalizados.Length == 0)
        {
            return texto;
        }

        Regex procura = ProcuraCampo(normalizados, ValorSoltoMarcado, comEstrutura: true);
        var resultado = new StringBuilder();
        int copiado = 0; // até onde o texto original já foi para o resultado
        for (Match achado = procura.Match(texto); achado.Success; achado = procura.Match(texto, copiado))
        {
            resultado.Append(texto, copiado, achado.Index - copiado).Append(achado.Groups["prefixo"].Value);
            copiado = achado.Index + achado.Length;
            if (achado.Groups["aspa"].Success)
            {
                string aspa = achado.Groups["aspa"].Value;
                resultado.Append(aspa).Append(Oculto).Append(aspa);
            }
            else if (achado.Groups["estrutura"].Success)
            {
                resultado.Append(Oculto);
                copiado = FimDaEstrutura(texto, achado.Groups["estrutura"].Index);
            }
            else
            {
                // espaços no fim do valor não fazem parte dele
                string valor = achado.Groups["solto"].Value;
                resultado.Append(Oculto).Append(valor[valor.TrimEnd().Length..]);
            }
        }

        return resultado.Append(texto, copiado, texto.Length - copiado).ToString();
    }

    /// <summary>
    /// Tira do texto o valor dos campos liberados e deixa um marcador no lugar (RF07).
    /// Devolve o texto com os marcadores e o que foi guardado, para devolver depois.
    /// </summary>
    internal static (string Texto, List<(string Marcador, string Valor)> Guardados) ReservarLiberados(
        string texto, IEnumerable<string> nomes)
    {
        var guardados = new List<(string Marcador, string Valor)>();
        string[] normalizados = Normalizar(nomes);
        if (normalizados.Length == 0)
        {
            return (texto, guardados);
        }

        string resultado = ProcuraCampo(normalizados, ValorSoltoLiberado).Replace(texto, achado =>
        {
            string marcador = $"{InicioDaReserva}{guardados.Count}{FimDaReserva}";
            string prefixo = achado.Groups["prefixo"].Value;
            guardados.Add((marcador, achado.Value[prefixo.Length..]));
            return prefixo + marcador;
        });

        return (resultado, guardados);
    }

    /// <summary>Põe de volta os valores guardados por ReservarLiberados.</summary>
    internal static string DevolverLiberados(string texto, List<(string Marcador, string Valor)> guardados)
    {
        var sb = new StringBuilder(texto);
        foreach ((string marcador, string valor) in guardados)
        {
            sb.Replace(marcador, valor);
        }

        return sb.ToString();
    }
}
