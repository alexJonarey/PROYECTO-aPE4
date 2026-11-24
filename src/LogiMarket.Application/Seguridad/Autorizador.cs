// ROL: implementación de IAutorizador. Si el permiso falta registra una auditoría de SEGURIDAD y lanza
// AccesoDenegadoException, de modo que la regla se cumple aunque se invoque el caso de uso sin UI.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Seguridad;

public sealed class Autorizador : IAutorizador
{
    private readonly ISesionUsuario _sesion;
    private readonly IRegistradorAuditoria _auditoria;

    public Autorizador(ISesionUsuario sesion, IRegistradorAuditoria auditoria)
    {
        _sesion = sesion; _auditoria = auditoria;
    }

    public bool Puede(Permiso permiso) => _sesion.Actual is { } u && PoliticaPermisos.Tiene(u.Rol, permiso);

    public async Task ExigirAsync(Permiso permiso)
    {
        if (Puede(permiso)) return;
        var quien = _sesion.Actual?.Nombre ?? "anónimo";
        await _auditoria.RegistrarAsync("SEGURIDAD", "ACCESO_DENEGADO", $"{quien} sin permiso {permiso}.");
        throw new AccesoDenegadoException($"No tiene permiso para esta operación ({permiso}).");
    }
}
