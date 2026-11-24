// PATRÓN: Command (comportamental) — contrato del comando.
// POR QUÉ: encapsula una acción (nombre, entrada y ejecución) como objeto; el invocador la ejecuta y la
// registra sin conocer el caso de uso. Un botón y una prueba usan EL MISMO comando (sin duplicar lógica).
using LogiMarket.Application.Common;

namespace LogiMarket.Application.Comandos;

public interface IComandoPedido
{
    string Nombre { get; }
    string Entrada { get; }
    Task<Resultado> EjecutarAsync();
}
