// ROL: puerto de errores de concurrencia. Infrastructure traduce las excepciones de EF/SQLite a esta,
// así Application no conoce EF Core (DIP).
namespace LogiMarket.Application.Common;

public class ConcurrenciaException : Exception
{
    public ConcurrenciaException(string mensaje, Exception? inner = null) : base(mensaje, inner) { }
}
