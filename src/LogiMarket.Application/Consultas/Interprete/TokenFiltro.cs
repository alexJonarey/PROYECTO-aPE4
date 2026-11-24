// ROL: token léxico con su posición (para mensajes de error claros).
namespace LogiMarket.Application.Consultas.Interprete;

public sealed record TokenFiltro(TipoToken Tipo, string Valor, int Posicion);
