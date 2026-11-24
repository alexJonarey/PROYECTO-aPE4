// PRUEBAS de seguridad por rol, Proxy de protección, Decorator de auditoría, Adapter y proveedor sustituible.
using LogiMarket.Application.Common;
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Pagos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Enums;
using LogiMarket.Infrastructure.Pagos;
using LogiMarket.Infrastructure.Seguridad;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class SeguridadYPagosTests
{
    [Fact]
    public async Task Consulta_NoPuedeConfirmar_SeAuditaSeguridad_YNoHayPago()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        env.IniciarSesion(RolUsuario.Consulta);
        var r = await env.ConfirmarAsync(id);
        Assert.False(r.Exito);
        Assert.Equal(0, await env.ContarPagosAsync());
        Assert.True(await env.ContarAuditoriaAsync("ACCESO_DENEGADO") >= 1);
    }

    [Fact]
    public async Task Bodega_NoPuedeCobrar_PeroSiDespachar()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        Assert.True((await env.ConfirmarAsync(id)).Exito);
        env.IniciarSesion(RolUsuario.Bodega);
        Assert.False((await env.ConfirmarAsync(id)).Exito);
        Assert.True((await env.DespacharAsync(id)).Exito);
    }

    [Fact]
    public void Matriz_DeRoles()
    {
        Assert.True(PoliticaPermisos.Tiene(RolUsuario.Admin, Permiso.Demostracion));
        Assert.True(PoliticaPermisos.Tiene(RolUsuario.Ventas, Permiso.CobrarPedido));
        Assert.False(PoliticaPermisos.Tiene(RolUsuario.Ventas, Permiso.DespacharPedido));
        Assert.False(PoliticaPermisos.Tiene(RolUsuario.Consulta, Permiso.CrearPedido));
    }

    [Fact]
    public async Task Proxy_RolSinPermiso_NuncaLlegaALaPasarela()
    {
        var sesion = new SesionUsuario(); sesion.Iniciar(new UsuarioSesion(Guid.NewGuid(), "b", RolUsuario.Bodega));
        var real = new PasarelaFalsa(); var aud = new AuditoriaFalsa();
        var proxy = new PagoAutorizadoProxy(real, sesion, aud);
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => proxy.CobrarAsync(10m, "k"));
        Assert.Equal(0, real.Llamadas);
        Assert.Equal(new[] { "COBRO_DENEGADO" }, aud.Acciones);
    }

    [Fact]
    public async Task Proxy_Ventas_Delega()
    {
        var sesion = new SesionUsuario(); sesion.Iniciar(new UsuarioSesion(Guid.NewGuid(), "v", RolUsuario.Ventas));
        var real = new PasarelaFalsa();
        var r = await new PagoAutorizadoProxy(real, sesion, new AuditoriaFalsa()).CobrarAsync(10m, "k");
        Assert.True(r.Aprobado); Assert.Equal(1, real.Llamadas);
    }

    [Fact]
    public async Task Decorator_RegistraInicioYFin_YInicioYError()
    {
        var aud = new AuditoriaFalsa(); var real = new PasarelaFalsa();
        await new AuditoriaPagoDecorator(real, aud).CobrarAsync(5m, "k");
        Assert.Equal(new[] { "COBRO_INICIO", "COBRO_FIN" }, aud.Acciones);

        var aud2 = new AuditoriaFalsa();
        await Assert.ThrowsAsync<InvalidOperationException>(() => new AuditoriaPagoDecorator(new PasarelaFalsa { Lanzar = true }, aud2).CobrarAsync(5m, "k"));
        Assert.Equal(new[] { "COBRO_INICIO", "COBRO_ERROR" }, aud2.Acciones);
    }

    [Fact]
    public async Task Adapter_ConvierteDolaresACentavosYTextoAResultado()
    {
        var cfg = new ConfiguracionDemostracion();
        var adapter = new PasarelaLegadaAdapter(new PasarelaLegadaSimulada(), cfg);
        var ok = await adapter.CobrarAsync(25.50m, "k");
        Assert.True(ok.Aprobado); Assert.StartsWith("LEG-", ok.Referencia); Assert.Equal("LEGADO", ok.Proveedor);
        cfg.ForzarFalloCobro = true;
        var mal = await adapter.CobrarAsync(25.50m, "k");
        Assert.False(mal.Aprobado);
    }

    [Fact]
    public async Task ProveedorAlternativo_SeSustituyePorDI_ConMismoResultado()
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.Proveedor = ProveedorPagoDemo.Alternativo;
        var id = await env.CrearPedidoAsync("Luis", TipoEntrega.Estandar, ("P03", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.True(r.Exito, r.Mensaje);
        Assert.StartsWith("ALT-", r.Valor!.ReferenciaPago);
        Assert.Equal(15m, (await env.PedidoAsync(id)).Total);
    }

    [Fact]
    public void Hash_PBKDF2_VerificaYNoEsTextoClaro()
    {
        var h = new HasheadorContrasenaPbkdf2();
        var hash = h.Hashear("Secreta1*");
        Assert.DoesNotContain("Secreta1*", hash);
        Assert.True(h.Verificar("Secreta1*", hash));
        Assert.False(h.Verificar("otra", hash));
        Assert.NotEqual(hash, h.Hashear("Secreta1*"));
    }

    [Fact]
    public async Task Login_ValidoEInvalido()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var ok = await env.EnScope(sp => sp.GetRequiredService<AutenticacionServicio>().IniciarSesionAsync("ventas", "Ventas123*"));
        var mal = await env.EnScope(sp => sp.GetRequiredService<AutenticacionServicio>().IniciarSesionAsync("ventas", "mala"));
        Assert.True(ok.Exito); Assert.Equal(RolUsuario.Ventas, ok.Valor!.Rol);
        Assert.False(mal.Exito);
    }
}
