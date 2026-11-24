// ROL: permisos por operación. Se autorizan en Application; los botones deshabilitados no son seguridad.
namespace LogiMarket.Application.Seguridad;

public enum Permiso
{
    Consultar, GestionarCatalogo, GestionarClientes, CrearPedido, ValidarPedido,
    CobrarPedido, CancelarPedido, DespacharPedido, EntregarPedido, DevolverPedido, Demostracion
}
