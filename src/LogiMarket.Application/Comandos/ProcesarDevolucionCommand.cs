// PATRÓN: Command — comando concreto "ProcesarDevolucion". Receptor: ProcesarDevolucionServicio.
using LogiMarket.Application.Common;
using LogiMarket.Domain.Enums;

namespace LogiMarket.Application.Comandos;

public sealed class ProcesarDevolucionCommand : IComandoPedido
{
    private readonly ProcesarDevolucionServicio _servicio;
    private readonly Guid _pedidoId;
    private readonly MotivoDevolucion _motivo;
    private readonly bool _sinUso;

    public ProcesarDevolucionCommand(ProcesarDevolucionServicio servicio, Guid pedidoId, MotivoDevolucion motivo, bool productoSinUso)
    {
        _servicio = servicio; _pedidoId = pedidoId; _motivo = motivo; _sinUso = productoSinUso;
    }

    public string Nombre => "ProcesarDevolucion";
    public string Entrada => $"pedido={_pedidoId:N} motivo={_motivo} sinUso={_sinUso}";
    public async Task<Resultado> EjecutarAsync() => await _servicio.ProcesarAsync(_pedidoId, _motivo, _sinUso);
}
