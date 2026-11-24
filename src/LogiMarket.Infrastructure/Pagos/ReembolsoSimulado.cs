// ROL: reembolso simulado (colaborador real, sin banco): genera una referencia única de reembolso.
using LogiMarket.Application.Pagos;

namespace LogiMarket.Infrastructure.Pagos;

public sealed class ReembolsoSimulado : IPasarelaReembolso
{
    public Task<ResultadoCobro> ReembolsarAsync(decimal monto, string referenciaPago) =>
        Task.FromResult(monto <= 0
            ? new ResultadoCobro(false, "", "Monto de reembolso inválido", "SIMULADO")
            : new ResultadoCobro(true, $"RMB-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}", $"Reembolso de {referenciaPago}", "SIMULADO"));
}
