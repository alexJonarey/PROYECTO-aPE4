// PATRÓN: Chain of Responsibility — eslabón 4: autorización/condiciones para confirmar. No reemplaza
// las invariantes del Dominio (State/Builder): es una validación previa que devuelve rechazo estructurado.
namespace LogiMarket.Application.Validacion;

public sealed class EslabonCondicionesConfirmacion : EslabonValidacionBase
{
    protected override ResultadoValidacion Evaluar(ContextoValidacion c) =>
        c.UsuarioAutorizado
            ? ResultadoValidacion.Ok
            : ResultadoValidacion.Rechazo("CondicionesConfirmacion", "El usuario no está autorizado para confirmar pedidos.");
}
