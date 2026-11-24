// ROL: configuración de Infrastructure (ruta de la BD SQLite y carpeta de comprobantes TXT).
namespace LogiMarket.Infrastructure;

public sealed record OpcionesInfraestructura(string RutaBaseDatos, string DirectorioSalidas);
