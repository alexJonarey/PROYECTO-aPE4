// ROL: entidad Cliente con invariantes (nombre obligatorio, categoría válida).
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entities;

public class Cliente
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string Telefono { get; private set; } = "";
    public CategoriaCliente Categoria { get; private set; }
    public bool Activo { get; private set; } = true;

    private Cliente() { }

    public Cliente(string nombre, string email, string telefono, CategoriaCliente categoria)
    {
        Id = Guid.NewGuid();
        Actualizar(nombre, email, telefono, categoria);
    }

    public void Actualizar(string nombre, string email, string telefono, CategoriaCliente categoria)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ReglaNegocioException("El nombre del cliente es obligatorio.");
        Nombre = nombre.Trim();
        Email = (email ?? "").Trim();
        Telefono = (telefono ?? "").Trim();
        Categoria = categoria;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
