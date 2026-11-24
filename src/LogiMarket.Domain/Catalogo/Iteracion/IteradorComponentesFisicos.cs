// PATRÓN: Iterator — iterador concreto.
// POR QUÉ: recorrido determinista (profundidad primero) con una PILA explícita en vez de recursión;
// propaga cantidades (KIT_TELETRABAJO -> P01, P02, P03) y termina siempre (guarda de tamaño de pila).
namespace LogiMarket.Domain.Catalogo.Iteracion;

public sealed class IteradorComponentesFisicos : IIteradorComponentes
{
    private const int LimitePila = 10_000;
    private readonly Stack<(IElementoCatalogo Elemento, int Multiplicador)> _pila = new();

    public IteradorComponentesFisicos(IElementoCatalogo raiz, int multiplicador = 1)
    {
        _pila.Push((raiz, multiplicador));
        AvanzarHastaHoja();
    }

    public bool HaySiguiente => _pila.Count > 0;

    public ComponenteFisico Siguiente()
    {
        if (!HaySiguiente) throw new InvalidOperationException("No hay más componentes.");
        var (elemento, mult) = _pila.Pop();
        AvanzarHastaHoja();
        return new ComponenteFisico(elemento.Sku, elemento.Nombre, mult, elemento.Precio, elemento.Peso);
    }

    // Expande kits del tope de la pila hasta dejar una hoja (producto simple) en el tope.
    private void AvanzarHastaHoja()
    {
        while (_pila.Count > 0 && _pila.Peek().Elemento is KitCompuesto kit)
        {
            var (_, mult) = _pila.Pop();
            for (int i = kit.Componentes.Count - 1; i >= 0; i--)
                _pila.Push((kit.Componentes[i].Elemento, mult * kit.Componentes[i].Cantidad));
            if (_pila.Count > LimitePila) throw new InvalidOperationException("Estructura de kit demasiado profunda.");
        }
    }
}
