// ROL: matriz rol -> permisos (única fuente de verdad). ADMIN todo; VENTAS clientes/pedidos/cobro;
// BODEGA despacho y entrega; CONSULTA solo lectura.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Seguridad;

public static class PoliticaPermisos
{
    private static readonly Dictionary<RolUsuario, HashSet<Permiso>> Matriz = new()
    {
        [RolUsuario.Admin] = new(Enum.GetValues<Permiso>()),
        [RolUsuario.Ventas] = new()
        {
            Permiso.Consultar, Permiso.GestionarClientes, Permiso.CrearPedido, Permiso.ValidarPedido,
            Permiso.CobrarPedido, Permiso.CancelarPedido, Permiso.DevolverPedido
        },
        [RolUsuario.Bodega] = new() { Permiso.Consultar, Permiso.DespacharPedido, Permiso.EntregarPedido },
        [RolUsuario.Consulta] = new() { Permiso.Consultar }
    };

    public static bool Tiene(RolUsuario rol, Permiso permiso) => Matriz[rol].Contains(permiso);
}
