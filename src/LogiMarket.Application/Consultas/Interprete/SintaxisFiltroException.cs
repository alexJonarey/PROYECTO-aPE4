// ROL: error de sintaxis legible del filtro (indica posición). No se ejecuta nada si el texto es inválido.
namespace LogiMarket.Application.Consultas.Interprete;

public class SintaxisFiltroException : Exception
{
    public SintaxisFiltroException(string mensaje) : base(mensaje) { }
}
