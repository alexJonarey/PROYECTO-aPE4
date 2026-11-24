// ROL: AGREGADO RAÍZ del pedido. No tiene setters públicos: solo se crea con PedidoBuilder (Builder) y
// sus transiciones se delegan en objetos IEstadoPedido (State), nunca con un switch gigante.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;
using LogiMarket.Domain.Pedidos;
using LogiMarket.Domain.Pedidos.Estados;

namespace LogiMarket.Domain.Entities;

public class Pedido
{
    private readonly List<PedidoDetalle> _lineas = new();
    private readonly List<PedidoHistorial> _historial = new();

    public Guid Id { get; private set; }
    public string Numero { get; private set; } = "";
    public Guid ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }
    public TipoEntrega Entrega { get; private set; }
    public EstadoPedido Estado { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Descuento { get; private set; }
    public string PoliticaDescuento { get; private set; } = "";
    public decimal Tarifa { get; private set; }
    public decimal Total { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaEntrega { get; private set; }
    public bool EstaDevuelto { get; private set; }
    public Guid Version { get; private set; }
    public IReadOnlyCollection<PedidoDetalle> Lineas => _lineas;
    public IReadOnlyCollection<PedidoHistorial> Historial => _historial;

    private Pedido() { }

    private IEstadoPedido Comportamiento => FabricaEstadosPedido.Para(Estado);

    internal static Pedido Crear(Cliente cliente, TipoEntrega entrega, IEnumerable<PedidoDetalle> lineas,
                                 Cotizacion cotizacion, DateTime ahora, string usuario)
    {
        var p = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = cliente.Id,
            Cliente = cliente,
            Entrega = entrega,
            Estado = EstadoPedido.Borrador,
            FechaCreacion = ahora,
            Version = Guid.NewGuid()
        };
        p.Numero = $"PED-{ahora:yyyyMMdd}-{p.Id.ToString("N")[..6].ToUpperInvariant()}";
        p.AplicarLineas(lineas, cotizacion);
        p._historial.Add(new PedidoHistorial(p.Id, null, EstadoPedido.Borrador, ahora, usuario));
        return p;
    }

    public void ReemplazarLineas(IEnumerable<PedidoDetalle> lineas, Cotizacion cotizacion)
    {
        if (!Comportamiento.PermiteEditar)
            throw new ReglaNegocioException($"No se puede editar un pedido en estado {Estado}.");
        _lineas.Clear();
        AplicarLineas(lineas, cotizacion);
        Version = Guid.NewGuid();
    }

    private void AplicarLineas(IEnumerable<PedidoDetalle> lineas, Cotizacion cot)
    {
        foreach (var l in lineas) { l.AsignarPedido(Id); _lineas.Add(l); }
        Subtotal = cot.Subtotal;
        Descuento = cot.Descuento;
        PoliticaDescuento = cot.PoliticaDescuento;
        Tarifa = cot.Tarifa;
        Total = cot.Total;
    }

    public void Validar(DateTime ahora, string usuario) => Transicionar(Comportamiento.Validar(), ahora, usuario);
    public void MarcarPagado(DateTime ahora, string usuario) => Transicionar(Comportamiento.Pagar(), ahora, usuario);
    public void Despachar(DateTime ahora, string usuario) => Transicionar(Comportamiento.Despachar(), ahora, usuario);
    public void Cancelar(DateTime ahora, string usuario) => Transicionar(Comportamiento.Cancelar(), ahora, usuario);

    public void Entregar(DateTime ahora, string usuario)
    {
        Transicionar(Comportamiento.Entregar(), ahora, usuario);
        FechaEntrega = ahora;
    }

    public void MarcarDevuelto()
    {
        if (Estado != EstadoPedido.Entregado) throw new ReglaNegocioException("Solo se devuelven pedidos ENTREGADOS.");
        if (EstaDevuelto) throw new ReglaNegocioException("El pedido ya fue devuelto.");
        EstaDevuelto = true;
        Version = Guid.NewGuid();
    }

    private void Transicionar(EstadoPedido nuevo, DateTime ahora, string usuario)
    {
        _historial.Add(new PedidoHistorial(Id, Estado, nuevo, ahora, usuario));
        Estado = nuevo;
        Version = Guid.NewGuid();
    }

    /// <summary>SKU final -> unidades físicas requeridas (expande kits y multiplica por cantidad).</summary>
    public Dictionary<string, int> RequerimientosFisicos()
    {
        var req = new Dictionary<string, int>();
        foreach (var l in _lineas)
            foreach (var c in l.Componentes)
                req[c.Sku] = req.GetValueOrDefault(c.Sku) + l.Cantidad * c.CantidadPorUnidad;
        return req;
    }

    public int UnidadesFisicas => _lineas.Sum(l => l.UnidadesFisicas);
}
