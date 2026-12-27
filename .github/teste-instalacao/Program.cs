// Primeiro log protegido, usando o pacote baixado do NuGet.
using OcultaLog.Serilog;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File(OcultaLogTextFormatter.ComTemplate("{Message:lj}{NewLine}{Exception}"), "sistema.log")
    .CreateLogger();
Log.Error("CPF {Cpf} não encontrado", "123.456.789-09");
Log.CloseAndFlush();

var gravado = File.ReadAllText("sistema.log");
Console.Write(gravado);
return gravado.Contains("[CPF]") && !gravado.Contains("123.456") ? 0 : 1;
