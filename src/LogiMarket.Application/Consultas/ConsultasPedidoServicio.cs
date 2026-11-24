// PATRÓN: CQRS básico — lado de CONSULTAS (solo lectura, devuelve DTO, no cambia estado).
// Aplica el filtro Interpreter en memoria sobre los DTO (jamás SQL concatenado).
using LogiMarket.Application.Consultas.Interprete;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Consultas;

public sealed class ConsultasPedidoServicio
{
    private readonly IAutorizador _aut;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IDespachoRepositorio _despachos;

    public ConsultasPedidoServicio(IAutorizador aut, IPedidoRepositorio pedidos, IDespachoRepositorio despachos)
    {
        _aut = aut; _pedidos = pedidos; _despachos = despachos;
    }

    /// <exception cref="SintaxisFiltroException">si el filtro es inválido.</exception>
    public async Task<IReadOnlyList<PedidoResumenDto>> ListarAsync(string? filtro = null)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        var dtos = (await _pedidos.ListarAsync()).Select(Mapear).ToList();
        if (string.IsNullOrWhiteSpace(filtro)) return dtos;
        var expresion = AnalizadorFiltro.Analizar(filtro);
        return dtos.Where(expresion.Evaluar).ToList();
    }

    public async Task<Pedido?> ObtenerAsync(Guid id)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _pedidos.ObtenerAsync(id);
    }

    public async Task<SeguimientoDto?> SeguimientoPorGuiaAsync(string guia)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        var d = await _despachos.ObtenerPorGuiaAsync((guia ?? "").Trim().ToUpperInvariant());
        if (d is null) return null;
        var p = await _pedidos.ObtenerAsync(d.PedidoId);
        return new SeguimientoDto(d.Guia, p?.Numero ?? "", p?.Estado.ToString().ToUpperInvariant() ?? "", d.Servicio, d.Etiqueta, d.FechaEstimada, d.FechaEntrega);
    }

    private static PedidoResumenDto Mapear(Pedido p) =>
        new(p.Id, p.Numero, p.Cliente?.Nombre ?? "", p.Estado.ToString().ToUpperInvariant(), p.Entrega.ToString().ToUpperInvariant(),
            p.Subtotal, p.Descuento, p.Tarifa, p.Total, p.FechaCreacion, p.EstaDevuelto);
}
