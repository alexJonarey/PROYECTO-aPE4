// ROL: puerto de cobro (DIP + ISP: una sola operación). Implementaciones sustituibles (LSP):
// adaptador del proveedor legado y proveedor alternativo; Proxy y Decorator también la implementan.
namespace LogiMarket.Application.Pagos;

public interface IPasarelaPago
{
    Task<ResultadoCobro> CobrarAsync(decimal monto, string claveIdempotencia);
}
