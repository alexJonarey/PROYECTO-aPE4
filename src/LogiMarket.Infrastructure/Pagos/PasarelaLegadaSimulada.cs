// ROL: SISTEMA LEGADO SIMULADO (el "Adaptee" del Adapter). Su API es incompatible a propósito:
// CobrarCentavos(long, string) devuelve texto "OK|ref" o "ERR|motivo". NO se modifica para adaptarse.
namespace LogiMarket.Infrastructure.Pagos;

public sealed class PasarelaLegadaSimulada
{
    public bool ModoFallo { get; set; }

    public string CobrarCentavos(long centavos, string referenciaInterna)
    {
        if (centavos <= 0) return "ERR|Monto inválido";
        if (ModoFallo) return "ERR|Fondos insuficientes (fallo simulado)";
        return $"OK|LEG-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
    }
}
