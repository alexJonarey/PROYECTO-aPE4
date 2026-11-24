// ROL: casos de uso de reportes: comprobantes (Bridge) y reportes de kits (Visitor). Selecciona la
// salida por nombre entre las registradas (OCP: nuevas salidas = nuevas clases registradas).
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Catalogo.Visitantes;
using LogiMarket.Domain.Common;

namespace LogiMarket.Application.Reportes;

public sealed class ReportesServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IPagoRepositorio _pagos;
    private readonly IDevolucionRepositorio _devoluciones;
    private readonly ConstructorCatalogo _catalogo;
    private readonly IReadOnlyList<ISalidaDocumento> _salidas;

    public ReportesServicio(IAutorizador aut, IPedidoRepositorio pedidos, IPagoRepositorio pagos,
                            IDevolucionRepositorio devoluciones, ConstructorCatalogo catalogo, IEnumerable<ISalidaDocumento> salidas)
    {
        _aut = aut; _pedidos = pedidos; _pagos = pagos; _devoluciones = devoluciones; _catalogo = catalogo; _salidas = salidas.ToList();
    }

    public IReadOnlyList<string> NombresSalidas() => _salidas.Select(s => s.Nombre).ToList();

    public async Task<Resultado<string>> EmitirComprobanteVentaAsync(Guid pedidoId, string salida)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        var pedido = await _pedidos.ObtenerAsync(pedidoId);
        if (pedido is null) return Resultado<string>.Fallo("Pedido no encontrado.");
        var s = Buscar(salida);
        var destino = await new ComprobanteVenta(pedido, await _pagos.ObtenerPorPedidoAsync(pedidoId), s).EmitirAsync();
        return Resultado<string>.Ok(destino, $"Comprobante de venta emitido en {s.Nombre}.");
    }

    public async Task<Resultado<string>> EmitirComprobanteDevolucionAsync(Guid pedidoId, string salida)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        var pedido = await _pedidos.ObtenerAsync(pedidoId);
        var devolucion = await _devoluciones.ObtenerPorPedidoAsync(pedidoId);
        if (pedido is null || devolucion is null) return Resultado<string>.Fallo("El pedido no tiene devolución registrada.");
        var s = Buscar(salida);
        var destino = await new ComprobanteDevolucion(pedido, devolucion, s).EmitirAsync();
        return Resultado<string>.Ok(destino, $"Comprobante de devolución emitido en {s.Nombre}.");
    }

    /// <summary>Visitor: desglose físico por SKU y peso logístico de un kit o producto.</summary>
    public async Task<(IReadOnlyDictionary<string, int> Desglose, decimal Peso)> ReporteKitAsync(string sku)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        var catalogo = await _catalogo.CargarAsync();
        if (!catalogo.TryGetValue(sku.Trim().ToUpperInvariant(), out var elemento))
            throw new ReglaNegocioException($"No existe el SKU {sku}.");
        var desglose = new DesgloseFisicoVisitante();
        var peso = new PesoLogisticoVisitante();
        elemento.Aceptar(desglose);
        elemento.Aceptar(peso);
        return (desglose.Desglose, peso.PesoTotal);
    }

    private ISalidaDocumento Buscar(string nombre) =>
        _salidas.FirstOrDefault(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        ?? throw new ReglaNegocioException($"Salida desconocida: {nombre}.");
}
