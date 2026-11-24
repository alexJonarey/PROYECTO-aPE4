// PATRÓN: Builder (creacional).
// POR QUÉ: un pedido válido requiere cliente, forma de entrega y líneas con instantáneas de precio.
// El Builder ensambla los pasos y Construir() rechaza objetos incompletos; el agregado Pedido no
// expone setters públicos, así que NO se puede crear a medias de otra manera.
using LogiMarket.Domain.Catalogo;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Entrega;

namespace LogiMarket.Domain.Pedidos;

public sealed class PedidoBuilder
{
    private readonly CotizadorPedido _cotizador;
    private readonly List<PedidoDetalle> _lineas = new();
    private Cliente? _cliente;
    private IFabricaEntrega? _fabrica;
    private DateTime _ahora = DateTime.UtcNow;
    private string _usuario = "sistema";

    public PedidoBuilder(CotizadorPedido cotizador) => _cotizador = cotizador;

    public PedidoBuilder ConCliente(Cliente cliente) { _cliente = cliente; return this; }
    public PedidoBuilder ConEntrega(IFabricaEntrega fabrica) { _fabrica = fabrica; return this; }
    public PedidoBuilder ConAuditoria(DateTime ahora, string usuario) { _ahora = ahora; _usuario = usuario; return this; }

    public PedidoBuilder AgregarLinea(IElementoCatalogo elemento, int cantidad)
    {
        _lineas.Add(PedidoDetalle.Desde(elemento, cantidad));
        return this;
    }

    public Pedido Construir()
    {
        if (_cliente is null) throw new ReglaNegocioException("El pedido requiere un cliente.");
        if (_fabrica is null) throw new ReglaNegocioException("El pedido requiere una forma de entrega.");
        if (_lineas.Count == 0) throw new ReglaNegocioException("El pedido requiere al menos una línea.");
        var cotizacion = _cotizador.Cotizar(_lineas, _cliente.Categoria, _fabrica);
        return Pedido.Crear(_cliente, _fabrica.Tipo, _lineas, cotizacion, _ahora, _usuario);
    }
}
