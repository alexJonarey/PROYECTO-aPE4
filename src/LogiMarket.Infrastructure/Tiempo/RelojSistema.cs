// ROL: adaptador del puerto IReloj con la hora real (UTC). En pruebas se reemplaza por un reloj falso.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Tiempo;

public sealed class RelojSistema : IReloj
{
    public DateTime Ahora => DateTime.UtcNow;
}
