// ROL: resultado estructurado con valor de retorno tipado.
namespace LogiMarket.Application.Common;

public sealed class Resultado<T> : Resultado
{
    private Resultado(bool exito, string mensaje, T? valor) : base(exito, mensaje) { Valor = valor; }

    public T? Valor { get; }

    public static Resultado<T> Ok(T valor, string mensaje = "OK") => new(true, mensaje, valor);
    public static new Resultado<T> Fallo(string mensaje) => new(false, mensaje, default);
}
