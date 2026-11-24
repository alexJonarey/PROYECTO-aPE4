// ROL: eventos de interfaz que las vistas notifican al mediador tras una operación.
namespace LogiMarket.Application.Mediacion;

public enum EventoVista
{
    SesionCambio, CatalogoCambio, ClientesCambio, PedidoCambio, PedidoConfirmado, DespachoCambio,
    DevolucionProcesada, ConfiguracionCambio
}
