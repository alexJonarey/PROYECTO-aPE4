// ROL: reloj controlable para probar plazos de devolución (día 20, día 10) sin esperar.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Tests.Soporte;

public sealed class RelojFalso : IReloj
{
    public RelojFalso(DateTime inicio) => Ahora = inicio;
    public DateTime Ahora { get; set; }
    public void Avanzar(int dias) => Ahora = Ahora.AddDays(dias);
}
