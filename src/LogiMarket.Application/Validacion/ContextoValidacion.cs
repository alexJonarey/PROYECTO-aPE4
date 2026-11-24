// ROL: datos que recorren la cadena de validación. El cliente puede ser null (caso "pedido sin cliente").
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Validacion;

public sealed record ContextoValidacion(
    Cliente? Cliente,
    IReadOnlyDictionary<string, int> Requerimientos,
    IReadOnlyDictionary<string, int> Stock,
    bool UsuarioAutorizado);
