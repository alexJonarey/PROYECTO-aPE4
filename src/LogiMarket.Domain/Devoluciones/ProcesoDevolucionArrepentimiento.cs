// PATRÓN: Template Method — variante ARREPENTIMIENTO: plazo de 7 días y producto SIN USO obligatorio.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Devoluciones;

public sealed class ProcesoDevolucionArrepentimiento : ProcesoDevolucionBase
{
    public override MotivoDevolucion Motivo => MotivoDevolucion.Arrepentimiento;
    protected override int PlazoMaximoDias => 7;

    protected override void InspeccionarCondicion(Pedido pedido, SolicitudDevolucion solicitud)
    {
        if (!solicitud.ProductoSinUso)
            throw new ReglaNegocioException("Por arrepentimiento el producto debe estar sin uso.");
    }
}
