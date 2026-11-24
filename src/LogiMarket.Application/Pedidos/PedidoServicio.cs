// ROL: casos de uso del carrito/borrador: cotizar, guardar (Builder), cargar un borrador y validar (Chain).
// Orquesta: Builder + Composite + Strategy + Abstract Factory, sin SQL ni reglas de descuento propias.
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Application.Validacion;
using LogiMarket.Domain.Borrador;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Enums;
using LogiMarket.Domain.Pedidos;

namespace LogiMarket.Application.Pedidos;

public sealed class PedidoServicio
{
    private readonly IAutorizador _aut;
    private readonly ConstructorCatalogo _catalogo;
    private readonly IClienteRepositorio _clientes;
    private readonly IPedidoRepositorio _pedidos;
    private readonly IProductoRepositorio _productos;
    private readonly RegistroFabricasEntrega _fabricas;
    private readonly CotizadorPedido _cotizador;
    private readonly PipelineValidacionPedido _pipeline;
    private readonly IUnitOfWork _uow;
    private readonly ISesionUsuario _sesion;
    private readonly IReloj _reloj;
    private readonly IRegistradorAuditoria _auditoria;

    public PedidoServicio(IAutorizador aut, ConstructorCatalogo catalogo, IClienteRepositorio clientes,
                          IPedidoRepositorio pedidos, IProductoRepositorio productos, RegistroFabricasEntrega fabricas,
                          CotizadorPedido cotizador, PipelineValidacionPedido pipeline, IUnitOfWork uow,
                          ISesionUsuario sesion, IReloj reloj, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _catalogo = catalogo; _clientes = clientes; _pedidos = pedidos; _productos = productos;
        _fabricas = fabricas; _cotizador = cotizador; _pipeline = pipeline; _uow = uow; _sesion = sesion;
        _reloj = reloj; _auditoria = auditoria;
    }

    /// <summary>Crea una línea de borrador (con subcomponentes anidados) a partir del catálogo vigente.</summary>
    public async Task<LineaBorrador> CrearLineaAsync(string sku, int cantidad)
    {
        await _aut.ExigirAsync(Permiso.CrearPedido);
        var catalogo = await _catalogo.CargarAsync();
        if (!catalogo.TryGetValue(sku, out var elemento)) throw new ReglaNegocioException($"No existe el SKU {sku}.");
        var subs = new List<LineaBorrador>();
        if (elemento is Domain.Catalogo.KitCompuesto kit)
            subs.AddRange(kit.Componentes.Select(c => new LineaBorrador(c.Elemento.Sku, c.Elemento.Nombre, c.Cantidad, c.Elemento.EsKit)));
        return new LineaBorrador(elemento.Sku, elemento.Nombre, cantidad, elemento.EsKit, subs);
    }

    public async Task<Cotizacion> CotizarAsync(PedidoBorrador borrador)
    {
        await _aut.ExigirAsync(Permiso.CrearPedido);
        var catalogo = await _catalogo.CargarAsync();
        var lineas = ConstruirDetalles(borrador, catalogo);
        var categoria = CategoriaCliente.Normal;
        if (borrador.ClienteId is Guid id && await _clientes.ObtenerAsync(id) is { } c) categoria = c.Categoria;
        return _cotizador.Cotizar(lineas, categoria, _fabricas.Obtener(borrador.Entrega));
    }

    public async Task<Resultado<Guid>> GuardarBorradorAsync(PedidoBorrador borrador, Guid? pedidoExistenteId = null)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.CrearPedido);
            var catalogo = await _catalogo.CargarAsync();
            var fabrica = _fabricas.Obtener(borrador.Entrega);
            var ahora = _reloj.Ahora;
            var usuario = _sesion.Actual?.Nombre ?? "sistema";
            Cliente? cliente = borrador.ClienteId is Guid cid ? await _clientes.ObtenerAsync(cid) : null;

            if (pedidoExistenteId is Guid pid)
            {
                var existente = await _pedidos.ObtenerAsync(pid) ?? throw new ReglaNegocioException("Pedido no encontrado.");
                var detalles = ConstruirDetalles(borrador, catalogo);
                var cot = _cotizador.Cotizar(detalles, existente.Cliente!.Categoria, fabrica);
                existente.ReemplazarLineas(detalles, cot);
                await _uow.GuardarCambiosAsync();
                await _auditoria.RegistrarAsync("NEGOCIO", "BORRADOR_ACTUALIZADO", existente.Numero);
                return Resultado<Guid>.Ok(existente.Id, "Borrador actualizado.");
            }

            var builder = new PedidoBuilder(_cotizador).ConAuditoria(ahora, usuario).ConEntrega(fabrica);
            if (cliente is not null) builder.ConCliente(cliente);
            foreach (var l in borrador.Lineas)
            {
                if (!catalogo.TryGetValue(l.Sku, out var elemento)) throw new ReglaNegocioException($"No existe el SKU {l.Sku}.");
                builder.AgregarLinea(elemento, l.Cantidad);
            }
            var pedido = builder.Construir();   // lanza si falta cliente o líneas
            await _pedidos.AgregarAsync(pedido);
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "BORRADOR_CREADO", pedido.Numero);
            return Resultado<Guid>.Ok(pedido.Id, $"Pedido {pedido.Numero} registrado en BORRADOR.");
        }
        catch (AccesoDenegadoException ex) { return Resultado<Guid>.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado<Guid>.Fallo(ex.Message); }
    }

    public async Task<PedidoBorrador?> CargarComoBorradorAsync(Guid pedidoId)
    {
        await _aut.ExigirAsync(Permiso.CrearPedido);
        var p = await _pedidos.ObtenerAsync(pedidoId);
        if (p is null) return null;
        var borrador = new PedidoBorrador();
        borrador.SeleccionarCliente(p.ClienteId);
        borrador.DefinirEntrega(p.Entrega);
        foreach (var l in p.Lineas)
        {
            var subs = l.EsKit ? l.Componentes.Select(c => new LineaBorrador(c.Sku, c.Nombre, c.CantidadPorUnidad, false)) : null;
            borrador.AgregarLinea(new LineaBorrador(l.Sku, l.Nombre, l.Cantidad, l.EsKit, subs));
        }
        return borrador;
    }

    public async Task<Resultado> ValidarAsync(Guid pedidoId)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.ValidarPedido);
            var pedido = await _pedidos.ObtenerAsync(pedidoId);
            if (pedido is null) return Resultado.Fallo("Pedido no encontrado.");
            var req = pedido.RequerimientosFisicos();
            var productos = await _productos.ObtenerPorSkusAsync(req.Keys);
            var ctx = new ContextoValidacion(pedido.Cliente, req, productos.ToDictionary(p => p.Sku, p => p.Stock), true);
            var val = _pipeline.Validar(ctx);
            if (!val.Valido) return Resultado.Fallo($"[{val.Eslabon}] {val.Mensaje}");
            pedido.Validar(_reloj.Ahora, _sesion.Actual?.Nombre ?? "sistema");
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "PEDIDO_VALIDADO", pedido.Numero);
            return Resultado.Ok("Pedido validado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
    }

    private static List<PedidoDetalle> ConstruirDetalles(PedidoBorrador borrador, IReadOnlyDictionary<string, Domain.Catalogo.IElementoCatalogo> catalogo)
    {
        var lista = new List<PedidoDetalle>();
        foreach (var l in borrador.Lineas)
        {
            if (!catalogo.TryGetValue(l.Sku, out var elemento)) throw new ReglaNegocioException($"No existe el SKU {l.Sku}.");
            lista.Add(PedidoDetalle.Desde(elemento, l.Cantidad));
        }
        return lista;
    }
}
