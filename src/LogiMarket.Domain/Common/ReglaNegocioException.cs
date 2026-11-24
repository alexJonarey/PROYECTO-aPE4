// ROL: excepción de dominio. Se lanza cuando se viola una invariante o regla de negocio.
// POR QUÉ: el Dominio protege sus propias reglas (no depende de la UI ni de la BD) y las capas
// superiores la convierten en un resultado estructurado para el usuario.
namespace LogiMarket.Domain.Common;

public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}
