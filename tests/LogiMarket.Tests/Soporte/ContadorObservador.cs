// ROL: doble de prueba de IObservadorEvento: cuenta llamadas y puede fallar a propósito.
using LogiMarket.Application.Eventos;

namespace LogiMarket.Tests.Soporte;

public sealed class ContadorObservador : IObservadorEvento
{
    public bool Falla { get; set; }
    public int Llamadas { get; private set; }
    public string Nombre => "contador";

    public Task ManejarAsync(EventoNegocio e)
    {
        Llamadas++;
        return Falla ? throw new InvalidOperationException("x") : Task.CompletedTask;
    }
}
