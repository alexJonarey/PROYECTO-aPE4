// ROL: datos que las estrategias de descuento necesitan para decidir si aplican.
using LogiMarket.Domain.Enums;

namespace LogiMarket.Domain.Descuentos;

public sealed record ContextoDescuento(CategoriaCliente Categoria, int UnidadesFisicas);
