using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace OcultaLog.Guard;

/// <summary>
/// ocultalog-guard: procura dado pessoal no código e nos arquivos de teste (ADR 0018).
/// Mesmas regras e mesmos casos do guard em Python. O valor achado nunca é mostrado.
/// </summary>
public static class Guarda
{
    /// <summary>Uma linha com este texto (em comentário) é aceita: o dado ali é de mentira.</summary>
    public const string MarcaDeOk = "ocultalog-guard: ok";

    private const string ArquivoDeIgnorados = ".ocultalog-guard";
    private const long TamanhoMaximo = 1_000_000; // arquivos maiores que 1 MB são pulados
    private const string MarcaDoHook = "OcultaLog.Guard";

    private static readonly HashSet<string> PastasPuladas =
        new(StringComparer.Ordinal) { ".git", ".venv", "node_modules", "bin", "obj", "__pycache__", "dist", "build" };

    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(2);

    // Domínios reservados para exemplo (RFC 2606): um e-mail deles nunca é de uma pessoa.
    private static readonly Regex EmailDeExemplo = new(
        @"(?<![A-Za-z0-9._%+-])[A-Za-z0-9._%+-]+@(?:[A-Za-z0-9-]+\.)*(?:example\.(?:com|org|net)|[A-Za-z0-9-]+\.(?:test|invalid|example))(?![A-Za-z0-9-]|\.[A-Za-z0-9])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Limite);

    // Faixas reservadas para documentação (RFC 5737 e 3849): um IP delas nunca é de uma pessoa.
    private static readonly Regex IpDeExemplo = new(
        @"(?<![0-9A-Za-z_.:])(?:(?:192\.0\.2|198\.51\.100|203\.0\.113)\.\d{1,3}(?![0-9]|\.[0-9])|2001:0?[Dd][Bb]8:[0-9A-Fa-f:]*)",
        RegexOptions.CultureInvariant, Limite);

    private static readonly (string Nome, Func<string, string?, string> Ocultar)[] Tipos =
    [
        ("EMAIL", Emails.Ocultar), ("CNPJ", Cnpj.Ocultar), ("CPF", Cpf.Ocultar), ("TELEFONE", Telefone.Ocultar),
        ("PIX", Pix.Ocultar), ("CEP", Cep.Ocultar), ("PLACA", Placa.Ocultar), ("IP", Ip.Ocultar),
    ];

    /// <summary>Diz quais tipos de dado pessoal existem na linha. Ex.: CPF, EMAIL.</summary>
    public static List<string> TiposNaLinha(string linha)
    {
        var achados = new List<string>();
        if (linha.Contains(MarcaDeOk, StringComparison.Ordinal))
        {
            return achados;
        }

        linha = EmailDeExemplo.Replace(IpDeExemplo.Replace(linha, ""), "");
        foreach ((string nome, Func<string, string?, string> ocultar) in Tipos)
        {
            // conta os marcadores: a linha pode já ter o texto "[IP]" sem ter dado nenhum
            string marcador = $"[{nome}]";
            if (Contar(ocultar(linha, null), marcador) > Contar(linha, marcador))
            {
                achados.Add(nome);
            }
        }

        return achados;
    }

    private static int Contar(string texto, string trecho) =>
        (texto.Length - texto.Replace(trecho, "").Length) / trecho.Length;

    /// <summary>Lê o .ocultalog-guard: um padrão por linha, # começa um comentário.</summary>
    internal static List<string> LerIgnorados(string raiz)
    {
        string arquivo = Path.Combine(raiz, ArquivoDeIgnorados);
        return File.Exists(arquivo)
            ? File.ReadAllLines(arquivo).Where(l => l.Trim().Length > 0 && !l.StartsWith('#')).Select(l => l.Trim()).ToList()
            : [];
    }

    /// <summary>"pasta/" ignora a pasta inteira; "*.json" e "pasta/*.txt" aceitam * e ?.</summary>
    internal static bool EstaIgnorado(string caminho, IEnumerable<string> padroes)
    {
        string nome = caminho[(caminho.LastIndexOf('/') + 1)..];
        return padroes.Any(padrao => padrao.EndsWith('/')
            ? caminho.StartsWith(padrao, StringComparison.Ordinal) || $"/{caminho}".Contains($"/{padrao}", StringComparison.Ordinal)
            : Combina(caminho, padrao) || Combina(nome, padrao));
    }

    private static bool Combina(string texto, string padrao)
    {
        string regex = "^" + Regex.Escape(padrao).Replace(@"\*", ".*").Replace(@"\?", ".") + @"\z";
        RegexOptions opcoes = RegexOptions.CultureInvariant
            | (OperatingSystem.IsWindows() ? RegexOptions.IgnoreCase : RegexOptions.None);
        return Regex.IsMatch(texto, regex, opcoes, Limite);
    }

    private static byte[] Git(string raiz, params string[] argumentos)
    {
        var inicio = new ProcessStartInfo("git")
        {
            WorkingDirectory = raiz,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (string argumento in argumentos)
        {
            inicio.ArgumentList.Add(argumento);
        }

        using Process processo = Process.Start(inicio)!;
        Task<string> erro = processo.StandardError.ReadToEndAsync();
        using var saida = new MemoryStream();
        processo.StandardOutput.BaseStream.CopyTo(saida);
        processo.WaitForExit();
        return processo.ExitCode == 0 ? saida.ToArray() : throw new InvalidOperationException(erro.Result.Trim());
    }

    private static IEnumerable<string> Nomes(byte[] saida) =>
        Encoding.UTF8.GetString(saida).Split('\0', StringSplitOptions.RemoveEmptyEntries);

    private static IEnumerable<string> ListarArquivos(string raiz, IReadOnlyCollection<string> caminhos, bool soStaged)
    {
        if (soStaged)
        {
            return Nomes(Git(raiz, "diff", "--cached", "--name-only", "--diff-filter=ACM", "-z"));
        }

        if (caminhos.Count == 0)
        {
            return Nomes(Git(raiz, "ls-files", "-z"));
        }

        return caminhos.SelectMany(caminho =>
        {
            string completo = Path.Combine(raiz, caminho);
            IEnumerable<string> arquivos = Directory.Exists(completo)
                ? Directory.EnumerateFiles(completo, "*", SearchOption.AllDirectories)
                    .Select(a => Path.Combine(caminho, Path.GetRelativePath(completo, a)))
                    .Order(StringComparer.Ordinal)
                : [caminho];
            return arquivos.Select(a => a.Replace('\\', '/'));
        });
    }

    /// <summary>Lê o arquivo (no staged, a versão que vai para o commit). Null se não for texto.</summary>
    private static string? LerConteudo(string raiz, string caminho, bool soStaged)
    {
        byte[] dados;
        try
        {
            if (soStaged)
            {
                dados = Git(raiz, "show", $":{caminho}");
            }
            else
            {
                var arquivo = new FileInfo(Path.Combine(raiz, caminho));
                if (!arquivo.Exists || arquivo.Length > TamanhoMaximo)
                {
                    return null;
                }

                dados = File.ReadAllBytes(arquivo.FullName);
            }
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return null;
        }

        bool binario = dados.AsSpan(0, Math.Min(dados.Length, 8000)).Contains((byte)0);
        return dados.Length > TamanhoMaximo || binario ? null : Encoding.UTF8.GetString(dados);
    }

    /// <summary>Devolve uma mensagem "arquivo:linha: TIPO" para cada dado pessoal achado.</summary>
    public static List<string> Conferir(string raiz, IReadOnlyCollection<string> caminhos, bool soStaged = false)
    {
        List<string> ignorados = LerIgnorados(raiz);
        var mensagens = new List<string>();
        foreach (string caminho in ListarArquivos(raiz, caminhos, soStaged))
        {
            if (EstaIgnorado(caminho, ignorados) || caminho.Split('/').Any(PastasPuladas.Contains))
            {
                continue;
            }

            string[] linhas = LerConteudo(raiz, caminho, soStaged)?.ReplaceLineEndings("\n").Split('\n') ?? [];
            for (int i = 0; i < linhas.Length; i++)
            {
                try
                {
                    List<string> tipos = TiposNaLinha(linhas[i]);
                    if (tipos.Count > 0)
                    {
                        mensagens.Add($"{caminho}:{i + 1}: {string.Join(", ", tipos)}");
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    // sem conferir não se libera o commit
                    mensagens.Add($"{caminho}:{i + 1}: linha longa demais, não foi conferida");
                }
            }
        }

        return mensagens;
    }

    /// <summary>Cria o hook de pre-commit que roda "ocultalog-guard --staged".</summary>
    internal static string InstalarHook(string raiz)
    {
        string relativo = Encoding.UTF8.GetString(Git(raiz, "rev-parse", "--git-path", "hooks/pre-commit")).Trim();
        string caminho = Path.GetFullPath(Path.Combine(raiz, relativo));
        if (File.Exists(caminho) && !File.ReadAllText(caminho).Contains(MarcaDoHook, StringComparison.Ordinal))
        {
            throw new IOException($"já existe um pre-commit que não é do ocultalog-guard: {caminho}");
        }

        // instalado como ferramenta, o processo é o próprio comando; com "dotnet", vai a DLL junto
        string processo = Environment.ProcessPath!.Replace('\\', '/');
        string comando = Path.GetFileNameWithoutExtension(processo) == "dotnet"
            ? $"\"{processo}\" \"{typeof(Guarda).Assembly.Location.Replace('\\', '/')}\""
            : $"\"{processo}\"";

        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        File.WriteAllText(caminho, $"#!/bin/sh\n# {MarcaDoHook}\n{comando} --staged\n");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(caminho, File.GetUnixFileMode(caminho)
                | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
        }

        return caminho;
    }

    private const string Ajuda = """
        Procura dado pessoal (CPF, CNPJ, e-mail, Pix, CEP, placa, IP...) em arquivos.

        Uso: ocultalog-guard [opções] [arquivos ou pastas]
          (sem argumentos)    confere todos os arquivos do Git
          --staged            só o que vai para o commit
          --instalar-hook     cria o pre-commit do Git
          -h, --help          mostra esta ajuda
        """;

    /// <summary>Executa o comando. Sai com 0 (limpo), 1 (achou dado) ou 2 (não conseguiu conferir).</summary>
    public static int Executar(string[] args, string raiz, TextWriter saida, TextWriter erros)
    {
        if (args.Contains("-h") || args.Contains("--help"))
        {
            saida.WriteLine(Ajuda);
            return 0;
        }

        string? desconhecida = args.FirstOrDefault(a => a.StartsWith('-') && a is not ("--staged" or "--instalar-hook"));
        if (desconhecida is not null)
        {
            erros.WriteLine($"Opção desconhecida: {desconhecida}. Veja --help.");
            return 2;
        }

        try
        {
            if (args.Contains("--instalar-hook"))
            {
                saida.WriteLine($"Hook criado em {InstalarHook(raiz)}");
                return 0;
            }

            List<string> mensagens = Conferir(raiz, args.Where(a => !a.StartsWith('-')).ToList(), args.Contains("--staged"));
            if (mensagens.Count == 0)
            {
                return 0;
            }

            saida.WriteLine("ocultalog-guard: dado pessoal encontrado (o valor não é mostrado):");
            mensagens.ForEach(m => saida.WriteLine($"  {m}"));
            saida.WriteLine($"Se for de mentira, troque por outro valor, escreva '{MarcaDeOk}' em um comentário "
                + $"na linha, ou liste o arquivo em {ArquivoDeIgnorados}.");
            return 1;
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or InvalidOperationException or Win32Exception)
        {
            erros.WriteLine($"Não foi possível conferir (é um repositório Git?): {erro.Message}");
            return 2;
        }
    }
}
