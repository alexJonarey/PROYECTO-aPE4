// PRUEBAS de Observer + Outbox + Factory Method: un evento, tres suscriptores; fallo del notificador deja el
// evento pendiente y se recupera sin duplicar cobros ni métricas; selección EMAIL/SMS por creador.
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Metricas;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Enums;
using LogiMarket.Tests.Soporte;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests;

public class OutboxObserverFactoryTests
{
    [Fact]
    public async Task PedidoPagado_ActivaTresObservadores_UnaVezCadaUno()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var id = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("KIT_TELETRABAJO", 1));
        Assert.True((await env.ConfirmarAsync(id)).Exito);
        var metricas = env.Proveedor.GetRequiredService<MetricasSesion>();
        Assert.Equal(1, metricas.PedidosPagados);
        Assert.Equal(59m, metricas.TotalVendido);
        var avisos = env.Proveedor.GetRequiredService<IRegistroNotificaciones>().Obtener();
        var aviso = Assert.Single(avisos);
        Assert.Equal(MedioNotificacion.Email, aviso.Medio);
        Assert.Equal("ana@ejemplo.test", aviso.Destinatario);
        Assert.Equal(1, await env.ContarAuditoriaAsync("PedidoPagado"));
        Assert.Equal(0, await env.EnScope(sp => sp.GetRequiredService<IOutboxRepositorio>().ContarPendientesAsync()));
    }

    [Fact]
    public async Task FalloDelNotificador_DejaPendiente_YSeRecuperaSinDuplicar()
    {
        using var env = await EntornoPruebas.CrearAsync();
        env.Config.ForzarFalloOutbox = true;
        var id = await env.CrearPedidoAsync("Ana", TipoEntrega.Estandar, ("P03", 1));
        var r = await env.ConfirmarAsync(id);
        Assert.True(r.Exito);   // el cobro NO depende del notificador
        Assert.Equal(1, await env.EnScope(sp => sp.GetRequiredService<IOutboxRepositorio>().ContarPendientesAsync()));
        Assert.Empty(env.Proveedor.GetRequiredService<IRegistroNotificaciones>().Obtener());

        env.Config.ForzarFalloOutbox = false;
        var procesados = await env.EnScope(sp => sp.GetRequiredService<ProcesadorOutbox>().ProcesarPendientesAsync());
        Assert.Equal(1, procesados);
        Assert.Single(env.Proveedor.GetRequiredService<IRegistroNotificaciones>().Obtener());
        Assert.Equal(0, await env.EnScope(sp => sp.GetRequiredService<ProcesadorOutbox>().ProcesarPendientesAsync()));
        Assert.Equal(1, env.Proveedor.GetRequiredService<MetricasSesion>().PedidosPagados);   // métricas una sola vez
        Assert.Equal(1, await env.ContarPagosAsync());
        Assert.Equal(1, await env.ContarAuditoriaAsync("PedidoPagado"));
    }

    [Fact]
    public async Task FactoryMethod_SeleccionaCreadorSegunMedio()
    {
        using var env = await EntornoPruebas.CrearAsync();
        var proveedor = env.Proveedor.GetRequiredService<ProveedorNotificador>();
        env.Config.Medio = MedioNotificacion.Sms;
        var creador = proveedor.Obtener();
        Assert.Equal(MedioNotificacion.Sms, creador.Medio);
        await creador.NotificarAsync(new AvisoNotificacion("0990000001", "Asunto", new string('x', 300)));
        var enviado = Assert.Single(env.Proveedor.GetRequiredService<IRegistroNotificaciones>().Obtener());
        Assert.Equal(MedioNotificacion.Sms, enviado.Medio);
        Assert.Equal(160, enviado.Mensaje.Length);   // el SMS trunca
        env.Config.Medio = MedioNotificacion.Email;
        Assert.Equal(MedioNotificacion.Email, proveedor.Obtener().Medio);
    }

    [Fact]
    public async Task Publicador_ObservadorFallido_NoImpideALosDemas_YPropagaError()
    {
        var ok = new ContadorObservador(); var mal = new ContadorObservador { Falla = true };
        var pub = new PublicadorEventos(new IObservadorEvento[] { mal, ok });
        await Assert.ThrowsAsync<AggregateException>(() => pub.PublicarAsync(new PedidoPagadoEvento()));
        Assert.Equal(1, ok.Llamadas);
    }
}
