// ROL: caso de uso de acceso local. Verifica el HASH de la contraseña (no texto claro) y abre la sesión.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Seguridad;

public sealed class AutenticacionServicio
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHasheadorContrasena _hasheador;
    private readonly ISesionUsuario _sesion;
    private readonly IRegistradorAuditoria _auditoria;

    public AutenticacionServicio(IUsuarioRepositorio usuarios, IHasheadorContrasena hasheador,
                                 ISesionUsuario sesion, IRegistradorAuditoria auditoria)
    {
        _usuarios = usuarios; _hasheador = hasheador; _sesion = sesion; _auditoria = auditoria;
    }

    public async Task<Resultado<UsuarioSesion>> IniciarSesionAsync(string usuario, string contrasena)
    {
        var u = await _usuarios.ObtenerPorNombreAsync((usuario ?? "").Trim().ToLowerInvariant());
        if (u is null || !u.Activo || !_hasheador.Verificar(contrasena ?? "", u.HashContrasena))
        {
            await _auditoria.RegistrarAsync("SEGURIDAD", "LOGIN_FALLIDO", $"Usuario '{usuario}'.");
            return Resultado<UsuarioSesion>.Fallo("Usuario o contraseña incorrectos.");
        }
        var sesion = new UsuarioSesion(u.Id, u.NombreUsuario, u.Rol);
        _sesion.Iniciar(sesion);
        await _auditoria.RegistrarAsync("SEGURIDAD", "LOGIN", $"Inicio de sesión ({u.Rol}).");
        return Resultado<UsuarioSesion>.Ok(sesion);
    }

    public async Task CerrarSesionAsync()
    {
        await _auditoria.RegistrarAsync("SEGURIDAD", "LOGOUT", "Cierre de sesión.");
        _sesion.Cerrar();
    }
}
