// ROL: almacén de la última vista previa emitida; avisa por evento para que la UI la muestre.
using LogiMarket.Application.Puertos;

namespace LogiMarket.Infrastructure.Salidas;

public sealed class BufferVistaPrevia : IBufferVistaPrevia
{
    public string UltimoTitulo { get; private set; } = "";
    public string UltimoContenido { get; private set; } = "";
    public event Action<string, string>? Publicado;

    public void Publicar(string titulo, string contenido)
    {
        UltimoTitulo = titulo;
        UltimoContenido = contenido;
        Publicado?.Invoke(titulo, contenido);
    }
}
