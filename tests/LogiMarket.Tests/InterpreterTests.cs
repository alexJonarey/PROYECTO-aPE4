// PRUEBAS de Interpreter: gramática, precedencia AND > OR, paréntesis y errores de sintaxis legibles.
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Consultas.Interprete;

namespace LogiMarket.Tests;

public class InterpreterTests
{
    private static PedidoResumenDto D(string cliente, string estado, decimal total) =>
        new(Guid.NewGuid(), "N", cliente, estado, "ESTANDAR", total, 0, 0, total, DateTime.UtcNow, false);

    private static readonly PedidoResumenDto[] Datos =
    {
        D("Ana", "PAGADO", 59m), D("Luis", "PAGADO", 45m), D("Ana", "BORRADOR", 80m), D("Carmen", "ENTREGADO", 90m)
    };

    private static int Cuenta(string filtro) => Datos.Count(AnalizadorFiltro.Analizar(filtro).Evaluar);

    [Fact] public void EstadoYTotal() => Assert.Equal(1, Cuenta("ESTADO = PAGADO AND TOTAL >= 50"));
    [Fact] public void Or_SeparaCondiciones() => Assert.Equal(3, Cuenta("ESTADO = PAGADO OR ESTADO = ENTREGADO"));
    [Fact] public void Precedencia_AndAntesQueOr() => Assert.Equal(2, Cuenta("ESTADO = ENTREGADO OR ESTADO = PAGADO AND TOTAL >= 50"));
    [Fact] public void Parentesis_CambianPrecedencia() => Assert.Equal(1, Cuenta("(ESTADO = ENTREGADO OR ESTADO = PAGADO) AND TOTAL >= 90"));
    [Fact] public void ClienteConTextoEntreComillas() => Assert.Equal(2, Cuenta("CLIENTE = 'ana'"));
    [Fact] public void MinusculasYOperadoresVarios() => Assert.Equal(2, Cuenta("total < 60 and total > 40"));

    [Theory]
    [InlineData("ESTADO PAGADO")]
    [InlineData("TOTAL >= abc")]
    [InlineData("ESTADO = PAGADO AND")]
    [InlineData("(ESTADO = PAGADO")]
    [InlineData("FOO = 1")]
    [InlineData("ESTADO = PAGADO; DROP TABLE Pedidos")]
    public void SintaxisInvalida_LanzaErrorLegible(string filtro) =>
        Assert.Throws<SintaxisFiltroException>(() => AnalizadorFiltro.Analizar(filtro));
}
