// PATRÓN: Template Method (comportamental) — clase abstracta con el ALGORITMO INVARIANTE.
// POR QUÉ: la secuencia (verificar elegibilidad -> inspeccionar -> calcular reembolso -> registrar -> generar evento)
// es siempre la misma; las variantes DEFECTO/ARREPENTIMIENTO solo personalizan plazo e inspección.
// Procesar() NO es virtual: ninguna subclase puede saltarse un paso.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Devoluciones;

public abstract class ProcesoDevolucionBase
{
    public abstract MotivoDevolucion Motivo { get; }
    protected abstract int PlazoMaximoDias { get; }
    protected abstract void InspeccionarCondicion(Pedido pedido, SolicitudDevolucion solicitud);

    public ResultadoProcesoDevolucion Procesar(Pedido pedido, SolicitudDevolucion solicitud)
    {
        VerificarElegibilidad(pedido, solicitud);
        InspeccionarCondicion(pedido, solicitud);
        var reembolso = CalcularReembolso(pedido);
        var devolucion = RegistrarDevolucion(pedido, solicitud, reembolso);
        return GenerarEvento(pedido, devolucion, reembolso);
    }

    protected virtual void VerificarElegibilidad(Pedido pedido, SolicitudDevolucion solicitud)
    {
        if (pedido.Estado != EstadoPedido.Entregado) throw new ReglaNegocioException("Solo se devuelven pedidos ENTREGADOS.");
        if (pedido.EstaDevuelto) throw new ReglaNegocioException("El pedido ya fue devuelto.");
        if (pedido.FechaEntrega is null) throw new ReglaNegocioException("El pedido no tiene fecha de entrega.");
        var dias = (solicitud.Ahora.Date - pedido.FechaEntrega.Value.Date).Days;
        if (dias > PlazoMaximoDias)
            throw new ReglaNegocioException($"Plazo vencido: {Motivo} admite hasta {PlazoMaximoDias} días y han pasado {dias}.");
    }

    // El reembolso es el importe de productos con descuento; NO devuelve la tarifa de envío.
    protected virtual decimal CalcularReembolso(Pedido pedido) => Dinero.Redondear(pedido.Subtotal - pedido.Descuento);

    private Devolucion RegistrarDevolucion(Pedido pedido, SolicitudDevolucion s, decimal reembolso)
    {
        pedido.MarcarDevuelto();
        return new Devolucion(pedido.Id, Motivo, s.Ahora, reembolso, s.Observacion);
    }

    private ResultadoProcesoDevolucion GenerarEvento(Pedido pedido, Devolucion devolucion, decimal reembolso) =>
        new(devolucion, pedido.RequerimientosFisicos(), reembolso, "DevolucionAceptada");
}
