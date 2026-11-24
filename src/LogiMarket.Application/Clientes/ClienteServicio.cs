// ROL: casos de uso de clientes (alta, edición, búsqueda y activación) con autorización en Application.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Clientes;

public sealed class ClienteServicio
{
    private readonly IAutorizador _aut;
    private readonly IClienteRepositorio _clientes;
    private readonly IUnitOfWork _uow;
    private readonly IRegistradorAuditoria _auditoria;

    public ClienteServicio(IAutorizador aut, IClienteRepositorio clientes, IUnitOfWork uow, IRegistradorAuditoria auditoria)
    {
        _aut = aut; _clientes = clientes; _uow = uow; _auditoria = auditoria;
    }

    public async Task<IReadOnlyList<Cliente>> ListarAsync(string? filtro = null)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _clientes.ListarAsync(filtro);
    }

    public async Task<Resultado> CrearAsync(string nombre, string email, string telefono, CategoriaCliente categoria)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarClientes);
            await _clientes.AgregarAsync(new Cliente(nombre, email, telefono, categoria));
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "CLIENTE_CREADO", nombre);
            return Resultado.Ok("Cliente creado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
    }

    public async Task<Resultado> ActualizarAsync(Guid id, string nombre, string email, string telefono, CategoriaCliente categoria, bool activo)
    {
        try
        {
            await _aut.ExigirAsync(Permiso.GestionarClientes);
            var c = await _clientes.ObtenerAsync(id);
            if (c is null) return Resultado.Fallo("Cliente no encontrado.");
            c.Actualizar(nombre, email, telefono, categoria);
            if (activo) c.Activar(); else c.Desactivar();
            await _uow.GuardarCambiosAsync();
            await _auditoria.RegistrarAsync("NEGOCIO", "CLIENTE_ACTUALIZADO", nombre);
            return Resultado.Ok("Cliente actualizado.");
        }
        catch (AccesoDenegadoException ex) { return Resultado.Fallo(ex.Message); }
        catch (ReglaNegocioException ex) { return Resultado.Fallo(ex.Message); }
    }
}
