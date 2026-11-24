// ROL: violación de unicidad (clave de idempotencia, referencia de pago, devolución única...).
namespace LogiMarket.Application.Common;

public class DuplicadoException : Exception
{
    public DuplicadoException(string mensaje, Exception? inner = null) : base(mensaje, inner) { }
}
