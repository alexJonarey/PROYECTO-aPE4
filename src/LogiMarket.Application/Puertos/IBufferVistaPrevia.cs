// ROL: puerto del medio de salida "Vista previa" (Bridge). La UI se suscribe al evento para mostrar el contenido.
namespace LogiMarket.Application.Puertos;

public interface IBufferVistaPrevia
{
    string UltimoTitulo { get; }
    string UltimoContenido { get; }
    event Action<string, string>? Publicado;
    void Publicar(string titulo, string contenido);
}
