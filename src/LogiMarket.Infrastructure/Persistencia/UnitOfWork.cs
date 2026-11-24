// PATRÓN: Unit of Work (arquitectura) — implementación REAL sobre DbContext + transacción de SQLite.
// POR QUÉ: confirma juntos stock, pedido, pago y Outbox. Traduce las excepciones de EF/SQLite a las de
// Application (concurrencia, duplicado) para que las capas internas no dependan de EF Core.
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Persistencia;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly LogiMarketDbContext _ctx;

    public UnitOfWork(LogiMarketDbContext ctx) => _ctx = ctx;

    public async Task GuardarCambiosAsync()
    {
        try { await _ctx.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrenciaException("Otro proceso modificó los mismos datos (concurrencia optimista).", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException s)
        {
            throw Traducir(s, ex);
        }
    }

    public async Task<T> EjecutarEnTransaccionAsync<T>(Func<Task<T>> operacion)
    {
        if (_ctx.Database.CurrentTransaction is not null) return await operacion();
        try
        {
            await using var tx = await _ctx.Database.BeginTransactionAsync();
            try
            {
                var resultado = await operacion();
                await tx.CommitAsync();
                return resultado;
            }
            catch
            {
                await tx.RollbackAsync();
                _ctx.ChangeTracker.Clear();   // descarta cambios en memoria: coherencia tras el rollback
                throw;
            }
        }
        catch (SqliteException s) when (s.SqliteErrorCode is 5 or 6)
        {
            throw new ConcurrenciaException("La base de datos está ocupada por otra operación.", s);
        }
    }

    private static Exception Traducir(SqliteException s, Exception original)
    {
        if (s.SqliteErrorCode is 5 or 6) return new ConcurrenciaException("La base de datos está ocupada por otra operación.", original);
        if (s.SqliteErrorCode == 19)
        {
            return s.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
                ? new DuplicadoException("Registro duplicado (restricción de unicidad).", original)
                : new InvalidOperationException("Operación bloqueada por integridad referencial (el registro está en uso).", original);
        }
        return original;
    }
}
