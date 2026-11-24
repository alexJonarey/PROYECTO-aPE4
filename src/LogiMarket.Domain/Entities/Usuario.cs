// ROL: entidad de seguridad local. Solo guarda el HASH de la contraseña (nunca texto claro).
// Sin setters públicos: el estado solo cambia mediante métodos que respetan las invariantes.
using LogiMarket.Domain.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string NombreUsuario { get; private set; } = "";
    public string HashContrasena { get; private set; } = "";
    public RolUsuario Rol { get; private set; }
    public bool Activo { get; private set; } = true;

    private Usuario() { }

    public Usuario(string nombreUsuario, string hashContrasena, RolUsuario rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario)) throw new ReglaNegocioException("El usuario es obligatorio.");
        if (string.IsNullOrWhiteSpace(hashContrasena)) throw new ReglaNegocioException("El hash de contraseña es obligatorio.");
        Id = Guid.NewGuid();
        NombreUsuario = nombreUsuario.Trim().ToLowerInvariant();
        HashContrasena = hashContrasena;
        Rol = rol;
    }

    public void Desactivar() => Activo = false;
}
