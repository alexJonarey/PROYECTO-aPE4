// PATRÓN: Bridge — ABSTRACCIÓN. Contiene una referencia a ISalidaDocumento (el "puente") y delega la emisión.
namespace LogiMarket.Application.Reportes;

public abstract class Comprobante
{
    private readonly ISalidaDocumento _salida;

    protected Comprobante(ISalidaDocumento salida) => _salida = salida;

    protected abstract string Titulo { get; }
    protected abstract string ConstruirContenido();

    public Task<string> EmitirAsync() => _salida.EmitirAsync(Titulo, ConstruirContenido());
}
