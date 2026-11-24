// ROL: entrada del historial del invocador: comando, entrada y resultado.
namespace LogiMarket.Application.Comandos;

public sealed record RegistroComando(DateTime Fecha, string Comando, string Entrada, bool Exito, string Resultado);
