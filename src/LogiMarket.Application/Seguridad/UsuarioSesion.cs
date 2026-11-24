// ROL: datos mínimos del usuario autenticado (sin hash de contraseña).
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Seguridad;

public sealed record UsuarioSesion(Guid Id, string Nombre, RolUsuario Rol);
