using System.Diagnostics;
using OcultaLog.Guard;

namespace OcultaLog.Tests;

/// <summary>ocultalog-guard em C# (ADR 0018). As linhas são as mesmas do guard em Python.</summary>
public sealed class GuardTests : IDisposable
{
    private const string Cpf = "123.456.789-09";

    private readonly string _repo = Directory.CreateTempSubdirectory("guard").FullName;

    public static TheoryData<string, string, string[]> Linhas
    {
        get
        {
            var dados = new TheoryData<string, string, string[]>();
            foreach (var caso in Casos.Carregar("guard").GetProperty("linhas").EnumerateArray())
            {
                dados.Add(caso.Texto("descricao"), caso.Texto("linha"), caso.Lista("tipos"));
            }

            return dados;
        }
    }

    [Theory, MemberData(nameof(Linhas))]
    public void TiposNaLinha(string descricao, string linha, string[] tipos)
    {
        Assert.NotEmpty(descricao);
        Assert.Equal(tipos, Guarda.TiposNaLinha(linha));
    }

    public void Dispose()
    {
        // o Git grava objetos somente leitura, que o Windows não deixa apagar direto
        foreach (string arquivo in Directory.EnumerateFiles(_repo, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(arquivo, FileAttributes.Normal);
        }

        Directory.Delete(_repo, recursive: true);
    }

    private void Git(params string[] argumentos)
    {
        var inicio = new ProcessStartInfo("git") { WorkingDirectory = _repo, RedirectStandardOutput = true };
        foreach (string argumento in argumentos)
        {
            inicio.ArgumentList.Add(argumento);
        }

        using var processo = Process.Start(inicio)!;
        processo.StandardOutput.ReadToEnd();
        processo.WaitForExit();
        Assert.Equal(0, processo.ExitCode);
    }

    private void Gravar(string nome, string conteudo)
    {
        string caminho = Path.Combine(_repo, nome);
        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        File.WriteAllText(caminho, conteudo);
    }

    private (int Codigo, string Saida, string Erros) Executar(params string[] args)
    {
        using var saida = new StringWriter();
        using var erros = new StringWriter();
        int codigo = Guarda.Executar(args, _repo, saida, erros);
        return (codigo, saida.ToString(), erros.ToString());
    }

    [Fact]
    public void BarraSemMostrarOValor()
    {
        Git("init", "-q");
        Gravar("src/a.cs", $"var x = 1;\nvar cpf = \"{Cpf}\";\n");
        Git("add", ".");

        var (codigo, saida, _) = Executar();

        Assert.Equal(1, codigo);
        Assert.Contains("src/a.cs:2: CPF", saida);
        Assert.DoesNotContain(Cpf, saida);
    }

    [Fact]
    public void RepositorioLimpoSaiComZero()
    {
        Git("init", "-q");
        Gravar("a.cs", "var x = 1;\n");
        Git("add", ".");

        Assert.Equal((0, "", ""), Executar());
    }

    [Fact]
    public void RespeitaIgnoradosPastasEBinarios()
    {
        Git("init", "-q");
        Gravar(".ocultalog-guard", "# comentário\n\ncasos/\n*.txt\n");
        Gravar("casos/a.json", Cpf);
        Gravar("notas.txt", Cpf);
        Gravar("bin/a.cs", Cpf);
        Gravar("imagem.dat", "\0" + Cpf);
        Git("add", "-f", ".");

        Assert.Equal(0, Executar().Codigo);
    }

    [Fact]
    public void StagedLeAVersaoDoCommit()
    {
        Git("init", "-q");
        Gravar("a.cs", Cpf);
        Git("add", ".");
        Gravar("a.cs", "limpo");

        Assert.Equal(1, Executar("--staged").Codigo);
        Assert.Equal(0, Executar().Codigo);
    }

    [Fact]
    public void ConfereCaminhosDados()
    {
        Gravar("pasta/a.cs", Cpf);
        Gravar("b.cs", Cpf);
        Gravar("grande.cs", Cpf + new string('x', 1_100_000));

        Assert.Equal(["pasta/a.cs:1: CPF", "b.cs:1: CPF"], Guarda.Conferir(_repo, ["pasta", "b.cs", "grande.cs", "nao-existe"]));
    }

    [Fact]
    public void ForaDeUmRepositorioSaiComDois()
    {
        var (codigo, _, erros) = Executar();

        Assert.Equal(2, codigo);
        Assert.Contains("repositório Git", erros);
        Assert.Equal(2, Executar("--instalar-hook").Codigo);
    }

    [Fact]
    public void AjudaEOpcaoDesconhecida()
    {
        Assert.Contains("--instalar-hook", Executar("--help").Saida);
        Assert.Equal(2, Executar("--outra").Codigo);
    }

    [Fact]
    public void HookNaoSobrescreveODeOutraPessoa()
    {
        Git("init", "-q");
        Assert.Equal(0, Executar("--instalar-hook").Codigo);
        Assert.Equal(0, Executar("--instalar-hook").Codigo); // o nosso pode ser refeito

        string hook = Path.Combine(_repo, ".git", "hooks", "pre-commit");
        Assert.Contains("--staged", File.ReadAllText(hook));

        File.WriteAllText(hook, "#!/bin/sh\necho meu\n");
        Assert.Equal(2, Executar("--instalar-hook").Codigo);
        Assert.Contains("echo meu", File.ReadAllText(hook));
    }
}
