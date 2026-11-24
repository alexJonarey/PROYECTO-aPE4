// ROL: pago simulado. Referencia y ClaveIdempotencia tienen índice ÚNICO en BD: protegen contra
// cobros duplicados incluso si el código falla. Un pedido tiene a lo sumo un pago.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entities;

public class Pago
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string Referencia { get; private set; } = "";
    public string ClaveIdempotencia { get; private set; } = "";
    public decimal Monto { get; private set; }
    public string Proveedor { get; private set; } = "";
    public EstadoPago Estado { get; private set; }
    public DateTime Fecha { get; private set; }
    public string? ReferenciaReembolso { get; private set; }
    public decimal? MontoReembolso { get; private set; }

    private Pago() { }

    public Pago(Guid pedidoId, string referencia, string claveIdempotencia, decimal monto, string proveedor, DateTime fecha)
    {
        if (monto <= 0) throw new ReglaNegocioException("El monto del pago debe ser positivo.");
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        Referencia = referencia;
        ClaveIdempotencia = claveIdempotencia;
        Monto = monto;
        Proveedor = proveedor;
        Estado = EstadoPago.Aprobado;
        Fecha = fecha;
    }

    public void RegistrarReembolso(decimal monto, string referencia)
    {
        if (Estado == EstadoPago.Reembolsado) throw new ReglaNegocioException("El pago ya fue reembolsado.");
        Estado = EstadoPago.Reembolsado;
        MontoReembolso = monto;
        ReferenciaReembolso = referencia;
    }
}
