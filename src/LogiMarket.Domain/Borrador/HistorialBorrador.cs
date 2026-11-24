// PATRÓN: Memento — CUIDADOR (caretaker) con deshacer/rehacer, máximo 5 estados.
// POR QUÉ: separa la gestión del historial del objeto editado. Al confirmar el pedido se llama
// Bloquear(): el historial se limpia y ya no se puede "deshacer" un cobro/stock confirmado.
using LogiMarket.Domain.Common;

namespace LogiMarket.Domain.Borrador;

public sealed class HistorialBorrador
{
    public const int Capacidad = 5;
    private readonly LinkedList<MementoBorrador> _deshacer = new();
    private readonly Stack<MementoBorrador> _rehacer = new();
    private bool _bloqueado;

    public bool PuedeDeshacer => !_bloqueado && _deshacer.Count > 0;
    public bool PuedeRehacer => !_bloqueado && _rehacer.Count > 0;
    public bool Bloqueado => _bloqueado;

    /// <summary>Llamar ANTES de editar el borrador: guarda el estado actual.</summary>
    public void Registrar(PedidoBorrador borrador)
    {
        if (_bloqueado) throw new ReglaNegocioException("El historial está bloqueado: el pedido ya fue confirmado.");
        _deshacer.AddLast(borrador.CrearMemento());
        while (_deshacer.Count > Capacidad) _deshacer.RemoveFirst();
        _rehacer.Clear();
    }

    public bool Deshacer(PedidoBorrador borrador)
    {
        if (!PuedeDeshacer) return false;
        _rehacer.Push(borrador.CrearMemento());
        var m = _deshacer.Last!.Value;
        _deshacer.RemoveLast();
        borrador.Restaurar(m);
        return true;
    }

    public bool Rehacer(PedidoBorrador borrador)
    {
        if (!PuedeRehacer) return false;
        _deshacer.AddLast(borrador.CrearMemento());
        borrador.Restaurar(_rehacer.Pop());
        return true;
    }

    public void Bloquear() { _deshacer.Clear(); _rehacer.Clear(); _bloqueado = true; }
    public void Reiniciar() { _deshacer.Clear(); _rehacer.Clear(); _bloqueado = false; }
}
