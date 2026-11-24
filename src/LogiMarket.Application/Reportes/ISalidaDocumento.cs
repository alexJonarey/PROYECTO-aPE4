// PATRÓN: Bridge (estructural) — IMPLEMENTADOR.
// POR QUÉ: separa "qué documento" (abstracción: venta/devolución) de "dónde se emite" (VistaPrevia, ArchivoTXT).
// Así 2 abstracciones x 2 salidas = 4 combinaciones SIN escribir 4 clases.
namespace LogiMarket.Application.Reportes;

public interface ISalidaDocumento
{
    string Nombre { get; }
    Task<string> EmitirAsync(string titulo, string contenido);
}
