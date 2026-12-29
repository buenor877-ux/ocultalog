namespace OcultaLog.Tests;

/// <summary>Chave Pix, CEP, placa e IP (ADR 0014).</summary>
public class DadosTests
{
    public static TheoryData<string, string, string> Ocultar => Casos.EntradaEsperado("dados_0_4", "ocultar");
    public static TheoryData<string, string> AlarmeFalso => Casos.AlarmeFalso("dados_0_4");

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
}
