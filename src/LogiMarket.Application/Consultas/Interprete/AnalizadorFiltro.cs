// PATRÓN: Interpreter — PARSER de descenso recursivo que construye el árbol de expresiones.
// Gramática:  or := and ('OR' and)* ;  and := prim ('AND' prim)* ;  prim := '(' or ')' | ESTADO '=' v | CLIENTE '=' v | TOTAL op n
// Precedencia: paréntesis > AND > OR.
using System.Globalization;

namespace LogiMarket.Application.Consultas.Interprete;

public sealed class AnalizadorFiltro
{
    private readonly List<TokenFiltro> _tokens;
    private int _pos;

    private AnalizadorFiltro(List<TokenFiltro> tokens) => _tokens = tokens;

    public static IExpresionFiltro Analizar(string texto)
    {
        var parser = new AnalizadorFiltro(TokenizadorFiltro.Tokenizar(texto));
        var expr = parser.Or();
        if (parser.Actual.Tipo != TipoToken.Fin)
            throw new SintaxisFiltroException($"Se esperaba fin de expresión en la posición {parser.Actual.Posicion}.");
        return expr;
    }

    private TokenFiltro Actual => _tokens[_pos];
    private bool EsPalabra(string p) => Actual.Tipo == TipoToken.Palabra && Actual.Valor.Equals(p, StringComparison.OrdinalIgnoreCase);

    private IExpresionFiltro Or()
    {
        var izq = And();
        while (EsPalabra("OR")) { _pos++; izq = new ExpresionOr(izq, And()); }
        return izq;
    }

    private IExpresionFiltro And()
    {
        var izq = Primario();
        while (EsPalabra("AND")) { _pos++; izq = new ExpresionAnd(izq, Primario()); }
        return izq;
    }

    private IExpresionFiltro Primario()
    {
        if (Actual.Tipo == TipoToken.ParenIzq)
        {
            _pos++;
            var e = Or();
            if (Actual.Tipo != TipoToken.ParenDer) throw new SintaxisFiltroException($"Falta cerrar paréntesis en la posición {Actual.Posicion}.");
            _pos++;
            return e;
        }
        if (Actual.Tipo != TipoToken.Palabra) throw new SintaxisFiltroException($"Se esperaba ESTADO, TOTAL o CLIENTE en la posición {Actual.Posicion}.");
        var campo = Actual.Valor.ToUpperInvariant();
        _pos++;
        if (Actual.Tipo != TipoToken.Operador) throw new SintaxisFiltroException($"Se esperaba un operador en la posición {Actual.Posicion}.");
        var op = Actual.Valor;
        _pos++;
        switch (campo)
        {
            case "ESTADO":
                if (op != "=") throw new SintaxisFiltroException("ESTADO solo admite '='.");
                return new ExpresionEstado(Valor());
            case "CLIENTE":
                if (op != "=") throw new SintaxisFiltroException("CLIENTE solo admite '='.");
                return new ExpresionCliente(Valor());
            case "TOTAL":
                if (Actual.Tipo != TipoToken.Numero || !decimal.TryParse(Actual.Valor, NumberStyles.Number, CultureInfo.InvariantCulture, out var n))
                    throw new SintaxisFiltroException($"TOTAL requiere un número en la posición {Actual.Posicion}.");
                _pos++;
                return new ExpresionTotal(Operador(op), n);
            default:
                throw new SintaxisFiltroException($"Campo desconocido '{campo}'. Use ESTADO, TOTAL o CLIENTE.");
        }
    }

    private string Valor()
    {
        if (Actual.Tipo is not (TipoToken.Palabra or TipoToken.Texto or TipoToken.Numero))
            throw new SintaxisFiltroException($"Se esperaba un valor en la posición {Actual.Posicion}.");
        var v = Actual.Valor;
        _pos++;
        return v;
    }

    private static OperadorComparacion Operador(string op) => op switch
    {
        "=" => OperadorComparacion.Igual,
        ">=" => OperadorComparacion.MayorIgual,
        "<=" => OperadorComparacion.MenorIgual,
        ">" => OperadorComparacion.Mayor,
        "<" => OperadorComparacion.Menor,
        _ => throw new SintaxisFiltroException($"Operador no válido '{op}'.")
    };
}
