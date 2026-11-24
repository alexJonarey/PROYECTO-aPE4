// ROL: selecciona la fábrica según TipoEntrega. La selección ocurre FUERA de los formularios y de
// los casos de uso; agregar una familia nueva solo requiere registrar otra IFabricaEntrega.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entrega;

public sealed class RegistroFabricasEntrega
{
    private readonly Dictionary<TipoEntrega, IFabricaEntrega> _fabricas;

    public RegistroFabricasEntrega(IEnumerable<IFabricaEntrega> fabricas) => _fabricas = fabricas.ToDictionary(f => f.Tipo);

    public IFabricaEntrega Obtener(TipoEntrega tipo) =>
        _fabricas.TryGetValue(tipo, out var f) ? f : throw new ReglaNegocioException($"No existe familia de entrega {tipo}.");
}
