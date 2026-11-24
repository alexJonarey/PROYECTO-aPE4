// PATRÓN: Bridge — IMPLEMENTADOR CONCRETO #1: "VistaPrevia". Publica el contenido real en el búfer que
// la pantalla de reportes muestra.
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Reportes;

namespace LogiMarket.Infrastructure.Salidas;

public sealed class SalidaVistaPrevia : ISalidaDocumento
{
    private readonly IBufferVistaPrevia _buffer;

    public SalidaVistaPrevia(IBufferVistaPrevia buffer) => _buffer = buffer;

    public string Nombre => "VistaPrevia";

    public Task<string> EmitirAsync(string titulo, string contenido)
    {
        _buffer.Publicar(titulo, contenido);
        return Task.FromResult("Vista previa");
    }
}
