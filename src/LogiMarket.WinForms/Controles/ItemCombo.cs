// ROL: elemento de ComboBox con texto visible y valor asociado (evita índices paralelos frágiles).
namespace LogiMarket.WinForms.Controles;

public sealed record ItemCombo(string Texto, object? Valor)
{
    public override string ToString() => Texto;
}
