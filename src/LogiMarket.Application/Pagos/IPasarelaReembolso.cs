// ROL: puerto de reembolso simulado (ISP: separado del cobro porque no todos los clientes de pago reembolsan).
namespace LogiMarket.Application.Pagos;

public interface IPasarelaReembolso
{
    Task<ResultadoCobro> ReembolsarAsync(decimal monto, string referenciaPago);
}
