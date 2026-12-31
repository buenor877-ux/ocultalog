namespace OcultaLog.Tests;

/// <summary>Chave Pix, CEP, placa e IP (ADR 0014).</summary>
public class DadosTests
{
    public static TheoryData<string, string, string> Ocultar => Casos.EntradaEsperado("dados_0_4", "ocultar");
    public static TheoryData<string, string> AlarmeFalso => Casos.AlarmeFalso("dados_0_4");

    [Theory]
    [InlineData("ip", "acesso de 8.8.8.8 e 2001:db8::1, CPF 123.456.789-09", "acesso de 8.8.8.8 e 2001:db8::1, CPF [CPF]")]
    [InlineData("CEP", "entregar em 85800-000, cep 85800000, ip 8.8.8.8", "entregar em 85800-000, cep 85800000, ip [IP]")]
    [InlineData("placa", "veículo BRA2E19 e placa ABC-1234", "veículo BRA2E19 e placa ABC-1234")]
    public void TipoDesligado(string liberar, string entrada, string esperado) =>
        Assert.Equal(esperado, Nucleo.Ocultar(entrada, liberarCampos: [liberar]));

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
