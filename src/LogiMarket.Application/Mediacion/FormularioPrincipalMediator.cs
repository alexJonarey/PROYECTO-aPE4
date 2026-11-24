// PATRÓN: Mediator — MEDIADOR concreto.
// POR QUÉ: cuando se confirma un pedido, el catálogo, los pedidos, el inventario y las métricas deben
// refrescarse, pero ninguna vista llama a otra: todas notifican aquí y el mediador decide a quién avisar.
// Vive en Application (sin dependencia de WinForms) para poder probarlo con colegas falsos.
namespace LogiMarket.Application.Mediacion;

public sealed class FormularioPrincipalMediator : IMediador
{
    private readonly List<IColega> _colegas = new();
    private readonly object _candado = new();

    public void Registrar(IColega colega)
    {
        lock (_candado) { if (!_colegas.Contains(colega)) _colegas.Add(colega); }
    }

    public void Anular(IColega colega)
    {
        lock (_candado) _colegas.Remove(colega);
    }

    public async Task NotificarAsync(IColega? emisor, EventoVista evento)
    {
        List<IColega> destino;
        lock (_candado)
            destino = _colegas.Where(c => !ReferenceEquals(c, emisor) && c.Escucha.Contains(evento)).ToList();
        foreach (var c in destino) await c.RefrescarAsync(evento);
    }
}
