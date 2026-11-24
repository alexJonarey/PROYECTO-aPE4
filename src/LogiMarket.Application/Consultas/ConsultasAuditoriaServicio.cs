// PATRÓN: CQRS básico — consulta de la bitácora de auditoría y del estado del Outbox.
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Consultas;

public sealed class ConsultasAuditoriaServicio
{
    private readonly IAutorizador _aut;
    private readonly IAuditoriaRepositorio _auditoria;
    private readonly IOutboxRepositorio _outbox;

    public ConsultasAuditoriaServicio(IAutorizador aut, IAuditoriaRepositorio auditoria, IOutboxRepositorio outbox)
    {
        _aut = aut; _auditoria = auditoria; _outbox = outbox;
    }

    public async Task<IReadOnlyList<Auditoria>> ListarAsync(string? tipo = null)
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _auditoria.ListarAsync(500, tipo);
    }

    public async Task<int> EventosPendientesAsync()
    {
        await _aut.ExigirAsync(Permiso.Consultar);
        return await _outbox.ContarPendientesAsync();
    }
}
