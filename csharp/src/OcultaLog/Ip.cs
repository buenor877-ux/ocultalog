using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace OcultaLog;

/// <summary>Procura e oculta endereço IP público (ADR 0014).</summary>
public static class Ip
{
    private const string Parte = @"(?:25[0-5]|2[0-4][0-9]|1[0-9][0-9]|[1-9]?[0-9])";

    private static readonly Regex Ipv4 = new(
        $@"(?<![0-9A-Za-z_.]){Parte}(?:\.{Parte}){{3}}(?![0-9A-Za-z_]|\.[0-9])",
        RegexOptions.CultureInvariant, Tempo.Limite);

    // "versão 4.8.0.0" tem cara de IP e não é.
    private static readonly Regex ContextoDeVersao = new(
        @"(?<![A-Za-z])(?:vers[aã]o|version|release|build)[""']?[ \t]*(?:[:=][ \t]*)?[""']?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Tempo.Limite);

    // IPv6 público começa com 2 ou 3. Os internos (fe80, fd00, ::1) ficam visíveis.
    private static readonly Regex Ipv6 = new(
        @"(?<![0-9A-Za-z_:.])[23][0-9A-Fa-f]{3}:[0-9A-Fa-f:]+(?![0-9A-Za-z_])",
        RegexOptions.CultureInvariant, Tempo.Limite);

    /// <summary>Diz se o endereço é de fora da rede interna (só esses apontam para alguém).</summary>
    internal static bool Ipv4Publico(string endereco)
    {
        string[] partes = endereco.Split('.');
        int primeiro = int.Parse(partes[0], System.Globalization.CultureInfo.InvariantCulture);
        int segundo = int.Parse(partes[1], System.Globalization.CultureInfo.InvariantCulture);
        bool interno = primeiro is 0 or 10 or 127
            || primeiro >= 224 // reservados e de grupo, inclusive máscaras como 255.255.255.0
            || (primeiro == 192 && segundo == 168)
            || (primeiro == 172 && segundo is >= 16 and <= 31)
            || (primeiro == 169 && segundo == 254);
        return !interno;
    }

    /// <summary>Troca cada endereço IP público do texto por [IP].</summary>
    public static string Ocultar(string texto, string? chave = null)
    {
        string original = texto;
        texto = Ipv4.Replace(original, achado =>
        {
            int inicio = achado.Index;
            // olha só os 30 caracteres de antes, sem copiar o texto
            int janela = Math.Max(0, inicio - 30);
            bool versao = ContextoDeVersao.Match(original, janela, inicio - janela).Success;
            return versao || !Ipv4Publico(achado.Value)
                ? achado.Value
                : Codigo.Rotulo("IP", achado.Value, chave);
        });

        return Ipv6.Replace(texto, achado =>
            IPAddress.TryParse(achado.Value, out IPAddress? endereco)
                && endereco.AddressFamily == AddressFamily.InterNetworkV6
                ? Codigo.Rotulo("IP", Convert.ToHexString(endereco.GetAddressBytes()).ToLowerInvariant(), chave)
                : achado.Value);
    }
}
