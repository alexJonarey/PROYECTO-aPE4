// PATRÓN: Command — INVOCADOR.
// POR QUÉ: ejecuta cualquier IComandoPedido, guarda su historial (comando + entrada + resultado) y deja
// auditoría. Separa la interfaz (botones) del receptor (casos de uso).
using LogiMarket.Application.Common;
using LogiMarket.Application.Puertos;

namespace LogiMarket.Application.Comandos;

public sealed class InvocadorComandos
{
    private readonly List<RegistroComando> _historial = new();
    private readonly object _candado = new();
    private readonly IRegistradorAuditoria _auditoria;
    private readonly IReloj _reloj;

    public InvocadorComandos(IRegistradorAuditoria auditoria, IReloj reloj)
    {
        _auditoria = auditoria; _reloj = reloj;
    }

    public IReadOnlyList<RegistroComando> Historial { get { lock (_candado) return _historial.ToList(); } }

    public async Task<Resultado> EjecutarAsync(IComandoPedido comando)
    {
        Resultado resultado;
        try { resultado = await comando.EjecutarAsync(); }
        catch (Exception ex) { resultado = Resultado.Fallo(ex.Message); }
        lock (_candado) _historial.Add(new RegistroComando(_reloj.Ahora, comando.Nombre, comando.Entrada, resultado.Exito, resultado.Mensaje));
        await _auditoria.RegistrarAsync("COMANDO", comando.Nombre, $"{comando.Entrada} => {(resultado.Exito ? "OK" : "FALLO")}: {resultado.Mensaje}");
        return resultado;
    }
}
