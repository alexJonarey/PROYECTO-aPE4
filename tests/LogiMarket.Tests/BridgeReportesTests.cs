// PRUEBAS de Bridge: el mismo comprobante se emite por dos salidas distintas (vista previa y archivo TXT)
// y el reporte de kit (Visitor) llega al servicio.
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Reportes;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class BridgeReportesTests
{
    [Fact]
    public async Task ComprobanteVenta_VistaPrevia_Y_ArchivoTxt()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        await env.ConfirmarAsync(id);
        var numero = (await env.PedidoAsync(id)).Numero;

        var vp = await env.EnScope(sp => sp.GetRequiredService<ReportesServicio>().EmitirComprobanteVentaAsync(id, "VistaPrevia"));
        Assert.True(vp.Exito);
        var buffer = env.Proveedor.GetRequiredService<IBufferVistaPrevia>();
        Assert.Contains(numero, buffer.UltimoContenido);
        Assert.Contains("TOTAL    : 59.00", buffer.UltimoContenido);

        var txt = await env.EnScope(sp => sp.GetRequiredService<ReportesServicio>().EmitirComprobanteVentaAsync(id, "ArchivoTXT"));
        Assert.True(txt.Exito);
        Assert.True(File.Exists(txt.Valor));
        Assert.Contains(numero, await File.ReadAllTextAsync(txt.Valor!));
    }

    [Fact]
    public async Task ComprobanteDevolucion_SinDevolucion_Falla_ConDevolucion_Emite()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.EntregadoAsync("Ana", TipoEntrega.Estandar, ("P01", 1));
        var sin = await env.EnScope(sp => sp.GetRequiredService<ReportesServicio>().EmitirComprobanteDevolucionAsync(id, "VistaPrevia"));
        Assert.False(sin.Exito);
        await env.EnScope(sp => sp.GetRequiredService<LogiMarket.Application.Comandos.ProcesarDevolucionServicio>().ProcesarAsync(id, MotivoDevolucion.Defecto, false));
        var con = await env.EnScope(sp => sp.GetRequiredService<ReportesServicio>().EmitirComprobanteDevolucionAsync(id, "VistaPrevia"));
        Assert.True(con.Exito);
        Assert.Contains("Reembolso simulado: USD 18.00", env.Proveedor.GetRequiredService<IBufferVistaPrevia>().UltimoContenido);
    }

    [Fact]
    public async Task ReporteKit_Visitor_DesgloseYPeso()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var (desglose, peso) = await env.EnScope(sp => sp.GetRequiredService<ReportesServicio>().ReporteKitAsync("KIT_TELETRABAJO"));
        Assert.Equal(3, desglose.Count);
        Assert.Equal(1.00m, peso);
    }
}
