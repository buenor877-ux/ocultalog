namespace OcultaLog;

// Tempo máximo de cada expressão regular. Um texto feito de propósito para travar a busca
// para aqui com RegexMatchTimeoutException, e o OcultaLog.Serilog grava [FALHA AO OCULTAR]
// no lugar da mensagem (nunca o dado original).
internal static class Tempo
{
    internal static readonly TimeSpan Limite = TimeSpan.FromSeconds(2);
}
