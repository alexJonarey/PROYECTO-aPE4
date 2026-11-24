// ROL: resultado estructurado de una operación (éxito/fallo + mensaje). Evita usar excepciones
// como flujo normal para errores de negocio esperados y permite a la UI mostrar mensajes claros.
namespace LogiMarket.Application.Common;

public class Resultado
{
    protected Resultado(bool exito, string mensaje) { Exito = exito; Mensaje = mensaje; }

    public bool Exito { get; }
    public string Mensaje { get; }

    public static Resultado Ok(string mensaje = "OK") => new(true, mensaje);
    public static Resultado Fallo(string mensaje) => new(false, mensaje);
}
