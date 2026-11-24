// ROL: puerto de tiempo (DIP). Permite probar plazos de devolución (día 20, día 10) con un reloj falso.
namespace LogiMarket.Application.Puertos;

public interface IReloj
{
    DateTime Ahora { get; }
}
