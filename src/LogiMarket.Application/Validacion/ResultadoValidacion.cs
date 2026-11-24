// ROL: rechazo ESTRUCTURADO de un eslabón: indica cuál eslabón falló y por qué (orden y causa observables).
namespace LogiMarket.Application.Validacion;

public sealed record ResultadoValidacion(bool Valido, string Eslabon, string Mensaje)
{
    public static ResultadoValidacion Ok { get; } = new(true, "", "Validación superada.");
    public static ResultadoValidacion Rechazo(string eslabon, string mensaje) => new(false, eslabon, mensaje);
}
