// PATRÓN: Prototype (Clonar) + Memento (CrearMemento/Restaurar) — es a la vez el prototipo
// "plantilla de carrito" y el ORIGINANTE del historial de edición.
// POR QUÉ: Clonar() crea una copia profunda SIN identificador ni estado de pago (el borrador no los tiene);
// CrearMemento() captura el estado completo (incluidos ítems anidados) sin exponer sus campos.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Borrador;

public sealed class PedidoBorrador : IPrototipo<PedidoBorrador>
{
    private readonly List<LineaBorrador> _lineas = new();

    public Guid? ClienteId { get; private set; }
    public TipoEntrega Entrega { get; private set; } = TipoEntrega.Estandar;
    public IReadOnlyList<LineaBorrador> Lineas => _lineas;

    public void SeleccionarCliente(Guid? clienteId) => ClienteId = clienteId;
    public void DefinirEntrega(TipoEntrega entrega) => Entrega = entrega;

    public void AgregarLinea(LineaBorrador linea)
    {
        var existente = _lineas.FirstOrDefault(l => l.Sku == linea.Sku);
        if (existente is null) _lineas.Add(linea);
        else existente.CambiarCantidad(existente.Cantidad + linea.Cantidad);
    }

    public void CambiarCantidad(string sku, int cantidad)
    {
        var l = _lineas.FirstOrDefault(x => x.Sku == sku) ?? throw new ReglaNegocioException($"El SKU {sku} no está en el borrador.");
        l.CambiarCantidad(cantidad);
    }

    public void QuitarLinea(string sku) => _lineas.RemoveAll(l => l.Sku == sku);
    public void Vaciar() => _lineas.Clear();

    // ---- Prototype ----
    public PedidoBorrador Clonar()
    {
        var copia = new PedidoBorrador { ClienteId = ClienteId, Entrega = Entrega };
        copia._lineas.AddRange(_lineas.Select(l => l.Clonar()));
        return copia;
    }

    // ---- Memento ----
    public MementoBorrador CrearMemento() => new(ClienteId, Entrega, _lineas.Select(l => l.Clonar()).ToList());

    public void Restaurar(MementoBorrador memento)
    {
        ClienteId = memento.ClienteId;
        Entrega = memento.Entrega;
        _lineas.Clear();
        _lineas.AddRange(memento.Lineas.Select(l => l.Clonar()));
    }
}
