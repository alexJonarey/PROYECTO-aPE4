// PATRÓN: Repository — puerto de CONSULTA de auditoría (CQRS: la escritura va por IRegistradorAuditoria).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IAuditoriaRepositorio
{
    Task<IReadOnlyList<Auditoria>> ListarAsync(int maximo = 500, string? tipo = null);
}
