// ROL: utilidad de valor monetario (DRY). Centraliza el redondeo exigido por el caso:
// decimal + MidpointRounding.AwayFromZero a 2 decimales. Evita repetir Math.Round por todo el código.
using System.Globalization;

namespace LogiMarket.Domain.Common;

public static class Dinero
{
    public static decimal Redondear(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    public static string Formato(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);
}
