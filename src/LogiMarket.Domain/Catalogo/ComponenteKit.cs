// ROL: par (elemento, cantidad) dentro de un kit. Objeto de valor inmutable.
namespace LogiMarket.Domain.Catalogo;

public sealed record ComponenteKit(IElementoCatalogo Elemento, int Cantidad);
