// ROL: excepción de autorización. La seguridad se aplica en Application (no solo con botones ocultos).
namespace LogiMarket.Application.Common;

public class AccesoDenegadoException : Exception
{
    public AccesoDenegadoException(string mensaje) : base(mensaje) { }
}
