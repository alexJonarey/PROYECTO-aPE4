// PATRÓN: Bridge — IMPLEMENTADOR CONCRETO #2: "ArchivoTXT". Escribe un archivo real en disco.
using System.Text;
using LogiMarket.Application.Reportes;

namespace LogiMarket.Infrastructure.Salidas;

public sealed class SalidaArchivoTxt : ISalidaDocumento
{
    private readonly string _directorio;

    public SalidaArchivoTxt(OpcionesInfraestructura opciones) => _directorio = opciones.DirectorioSalidas;

    public string Nombre => "ArchivoTXT";

    public async Task<string> EmitirAsync(string titulo, string contenido)
    {
        Directory.CreateDirectory(_directorio);
        var seguro = string.Concat(titulo.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        var ruta = Path.Combine(_directorio, $"{seguro}_{DateTime.Now:yyyyMMdd_HHmmssfff}.txt");
        await File.WriteAllTextAsync(ruta, contenido, Encoding.UTF8);
        return ruta;
    }
}
