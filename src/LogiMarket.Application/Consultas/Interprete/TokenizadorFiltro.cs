// PATRÓN: Interpreter — análisis léxico. Convierte el texto en tokens; rechaza caracteres no válidos.
namespace LogiMarket.Application.Consultas.Interprete;

public static class TokenizadorFiltro
{
    public static List<TokenFiltro> Tokenizar(string texto)
    {
        var tokens = new List<TokenFiltro>();
        int i = 0;
        while (i < texto.Length)
        {
            char c = texto[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }
            if (c == '(') { tokens.Add(new(TipoToken.ParenIzq, "(", i++)); continue; }
            if (c == ')') { tokens.Add(new(TipoToken.ParenDer, ")", i++)); continue; }
            if (c is '=' or '>' or '<')
            {
                int ini = i++;
                if (c != '=' && i < texto.Length && texto[i] == '=') i++;
                tokens.Add(new(TipoToken.Operador, texto[ini..i], ini));
                continue;
            }
            if (c is '\'' or '"')
            {
                int ini = i++;
                int fin = texto.IndexOf(c, i);
                if (fin < 0) throw new SintaxisFiltroException($"Texto sin cerrar en la posición {ini}.");
                tokens.Add(new(TipoToken.Texto, texto[i..fin], ini));
                i = fin + 1;
                continue;
            }
            if (char.IsDigit(c))
            {
                int ini = i;
                while (i < texto.Length && (char.IsDigit(texto[i]) || texto[i] == '.')) i++;
                tokens.Add(new(TipoToken.Numero, texto[ini..i], ini));
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                int ini = i;
                while (i < texto.Length && (char.IsLetterOrDigit(texto[i]) || texto[i] == '_')) i++;
                tokens.Add(new(TipoToken.Palabra, texto[ini..i], ini));
                continue;
            }
            throw new SintaxisFiltroException($"Carácter no válido '{c}' en la posición {i}.");
        }
        tokens.Add(new(TipoToken.Fin, "", texto.Length));
        return tokens;
    }
}
