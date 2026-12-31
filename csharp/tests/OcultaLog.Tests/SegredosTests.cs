using System.Diagnostics;
using System.Text;

namespace OcultaLog.Tests;

/// <summary>Segredos, cartão, campo com estrutura e textos longos (ADR 0012).</summary>
public class SegredosTests
{
    public static TheoryData<string, string, string> Ocultar => Casos.EntradaEsperado("segredos", "ocultar");
    public static TheoryData<string, string> AlarmeFalso => Casos.AlarmeFalso("segredos");

    [Theory, MemberData(nameof(Ocultar))]
    public void Oculta(string descricao, string entrada, string esperado)
    {
        Assert.NotEmpty(descricao);
        Assert.Equal(esperado, Nucleo.Ocultar(entrada));
    }

    [Theory, MemberData(nameof(AlarmeFalso))]
    public void NaoOculta(string descricao, string entrada)
    {
        Assert.NotEmpty(descricao);
        Assert.Equal(entrada, Nucleo.Ocultar(entrada));
    }

    [Theory]
    [InlineData("a")]
    [InlineData("a.")]
    [InlineData("1")]
    [InlineData("eyJ")]
    [InlineData("Bearer ")]
    [InlineData("nome:{")]
    [InlineData("4111 ")]
    [InlineData("a@")]
    [InlineData("pix ")]
    [InlineData("8.8.8.8 ")]
    [InlineData("2001:")]
    [InlineData("12345-")]
    [InlineData("ABC1D23 ")]
    [InlineData("12ABC34501DE99 ")]
    [InlineData("a12345678901")]
    public void TextoLongoNaoTrava(string pedaco)
    {
        var texto = new StringBuilder().Insert(0, pedaco, 100_000 / pedaco.Length + 1).ToString()[..100_000];
        var relogio = Stopwatch.StartNew();
        Nucleo.Ocultar(texto);
        Assert.True(relogio.Elapsed < TimeSpan.FromSeconds(2), $"demorou {relogio.Elapsed}");
    }
}
