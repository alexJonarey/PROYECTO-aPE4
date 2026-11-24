// PATRÓN: Chain of Responsibility — ENSAMBLADOR de la cadena.
// POR QUÉ: define el ORDEN (cliente -> líneas -> stock -> condiciones) en un solo lugar.
namespace LogiMarket.Application.Validacion;

public sealed class PipelineValidacionPedido
{
    private readonly IEslabonValidacion _cabeza;

    public PipelineValidacionPedido()
    {
        var cliente = new EslabonClienteActivo();
        cliente.Enlazar(new EslabonLineasCantidades())
               .Enlazar(new EslabonStock())
               .Enlazar(new EslabonCondicionesConfirmacion());
        _cabeza = cliente;
    }

    public ResultadoValidacion Validar(ContextoValidacion contexto) => _cabeza.Validar(contexto);
}
