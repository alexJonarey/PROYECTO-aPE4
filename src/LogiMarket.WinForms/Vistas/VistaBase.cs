// PATRÓN: Mediator (lado COLEGA) + Template Method ligero.
// POR QUÉ: toda pantalla implementa IColega: NO conoce a otras pantallas; cuando algo cambia avisa al
// mediador (NotificarAsync) y cuando el mediador la llama ejecuta CargarAsync. Centraliza el manejo de
// errores (acceso denegado, reglas de negocio, filtro inválido) para mostrar mensajes claros.
using LogiMarket.Application.Common;
using LogiMarket.Application.Consultas.Interprete;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;

namespace LogiMarket.WinForms.Vistas;

public abstract class VistaBase : UserControl, IColega
{
    protected VistaBase(ContextoVista contexto)
    {
        Contexto = contexto;
        Dock = DockStyle.Fill;
        Padding = new Padding(6);
    }

    protected ContextoVista Contexto { get; }
    protected EjecutorOperaciones Ejecutor => Contexto.Ejecutor;

    public abstract string Nombre { get; }
    public virtual IReadOnlyCollection<EventoVista> Escucha => new[] { EventoVista.SesionCambio };

    protected abstract Task CargarAsync(EventoVista evento);

    public Task RefrescarAsync(EventoVista evento) => EjecutarSeguroAsync(() => CargarAsync(evento));

    protected bool Puede(Permiso permiso) => Contexto.Autorizador.Puede(permiso);

    protected Task NotificarAsync(EventoVista evento) => Contexto.Mediador.NotificarAsync(this, evento);

    protected void Mostrar(Resultado r) => FabricaControles.Informar(r.Mensaje, !r.Exito);

    protected async Task EjecutarSeguroAsync(Func<Task> accion)
    {
        try { await accion(); }
        catch (AccesoDenegadoException ex) { FabricaControles.Informar(ex.Message, true); }
        catch (ReglaNegocioException ex) { FabricaControles.Informar(ex.Message, true); }
        catch (SintaxisFiltroException ex) { FabricaControles.Informar($"Filtro inválido: {ex.Message}", true); }
        catch (FormatException ex) { FabricaControles.Informar(ex.Message, true); }
        catch (Exception ex) { FabricaControles.Informar($"Error inesperado: {ex.Message}", true); }
    }
}
