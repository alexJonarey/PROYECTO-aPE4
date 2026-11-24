// ROL: servicio de dominio puro que valora un conjunto de líneas. Reúne Strategy (descuento) y
// Abstract Factory (tarifa) en un único lugar (DRY): lo usan el Builder y la vista previa del carrito.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Descuentos;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Pedidos;

public sealed class CotizadorPedido
{
    private readonly CalculadoraDescuento _descuentos;

    public CotizadorPedido(CalculadoraDescuento descuentos) => _descuentos = descuentos;

    public Cotizacion Cotizar(IEnumerable<PedidoDetalle> lineas, CategoriaCliente categoria, IFabricaEntrega fabrica)
    {
        var lista = lineas.ToList();
        var subtotal = Dinero.Redondear(lista.Sum(l => l.Subtotal));
        var unidades = lista.Sum(l => l.UnidadesFisicas);
        var desc = _descuentos.Calcular(subtotal, new ContextoDescuento(categoria, unidades));
        var tarifa = fabrica.CrearCalculadorTarifa().Calcular();
        var total = Dinero.Redondear(subtotal - desc.Monto + tarifa);
        return new Cotizacion(subtotal, desc.Monto, desc.Politica, tarifa, total, unidades);
    }
}
