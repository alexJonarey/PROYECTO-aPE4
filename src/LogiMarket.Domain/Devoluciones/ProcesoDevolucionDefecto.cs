// PATRÓN: Template Method — variante DEFECTO: plazo de 30 días; no exige producto sin uso.
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Devoluciones;

public sealed class ProcesoDevolucionDefecto : ProcesoDevolucionBase
{
    public override MotivoDevolucion Motivo => MotivoDevolucion.Defecto;
    protected override int PlazoMaximoDias => 30;
    protected override void InspeccionarCondicion(Pedido pedido, SolicitudDevolucion solicitud) { /* un defecto no requiere "sin uso" */ }
}
