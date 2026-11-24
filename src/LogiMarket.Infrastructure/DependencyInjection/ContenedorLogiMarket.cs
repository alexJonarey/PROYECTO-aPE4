// ROL: REGISTRO CENTRAL de dependencias (lo invoca el composition root de WinForms y las pruebas).
// DIP: las capas internas solo dependen de interfaces; aquí se enlazan con sus implementaciones.
// Ciclos de vida: Singleton = estado compartido (sesión, métricas, publicador, mediador, flyweight);
// Scoped = una unidad de trabajo por operación (DbContext, repositorios, casos de uso).
using LogiMarket.Application.Catalogo;
using LogiMarket.Application.Clientes;
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Eventos;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Metricas;
using LogiMarket.Application.Notificaciones;
using LogiMarket.Application.Pagos;
using LogiMarket.Application.Pedidos;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Reportes;
using LogiMarket.Application.Seguridad;
using LogiMarket.Application.Validacion;
using LogiMarket.Domain.Descuentos;
using LogiMarket.Domain.Devoluciones;
using LogiMarket.Domain.Entrega;
using LogiMarket.Domain.Pedidos;
using LogiMarket.Infrastructure.Notificaciones;
using LogiMarket.Infrastructure.Pagos;
using LogiMarket.Infrastructure.Persistencia;
using LogiMarket.Infrastructure.Repositorios;
using LogiMarket.Infrastructure.Salidas;
using LogiMarket.Infrastructure.Seguridad;
using LogiMarket.Infrastructure.Tiempo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Infrastructure.DependencyInjection;

public static class ContenedorLogiMarket
{
    public static IServiceCollection AgregarLogiMarket(this IServiceCollection s, OpcionesInfraestructura opciones)
    {
        // --- Persistencia ---
        s.AddSingleton(opciones);
        s.AddDbContextFactory<LogiMarketDbContext>(o => o.UseSqlite($"Data Source={opciones.RutaBaseDatos}"));
        s.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<LogiMarketDbContext>>().CreateDbContext());
        s.AddScoped<IUnitOfWork, UnitOfWork>();
        s.AddScoped<IProductoRepositorio, ProductoRepositorio>();
        s.AddScoped<IKitRepositorio, KitRepositorio>();
        s.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        s.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
        s.AddScoped<IPagoRepositorio, PagoRepositorio>();
        s.AddScoped<IMovimientoRepositorio, MovimientoRepositorio>();
        s.AddScoped<IOutboxRepositorio, OutboxRepositorio>();
        s.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        s.AddScoped<IAuditoriaRepositorio, AuditoriaRepositorio>();
        s.AddScoped<IDespachoRepositorio, DespachoRepositorio>();
        s.AddScoped<IDevolucionRepositorio, DevolucionRepositorio>();

        // --- Servicios transversales (singletons) ---
        s.AddSingleton<IReloj, RelojSistema>();
        s.AddSingleton<IHasheadorContrasena, HasheadorContrasenaPbkdf2>();
        s.AddSingleton<ISesionUsuario, SesionUsuario>();
        s.AddSingleton<IRegistradorAuditoria, RegistradorAuditoria>();
        s.AddSingleton<IAutorizador, Autorizador>();
        s.AddSingleton<ConfiguracionDemostracion>();
        s.AddSingleton<MetricasSesion>();                       // Singleton (patrón creacional)
        s.AddSingleton<CatalogoVisualFlyweightFactory>();       // Flyweight

        // --- Strategy / Abstract Factory / Template Method (dominio puro) ---
        s.AddSingleton<IPoliticaDescuento, PoliticaSinDescuento>();
        s.AddSingleton<IPoliticaDescuento, PoliticaVip10>();
        s.AddSingleton<IPoliticaDescuento, PoliticaMayorista15>();
        s.AddSingleton<CalculadoraDescuento>();
        s.AddSingleton<CotizadorPedido>();
        s.AddSingleton<IFabricaEntrega, FabricaEntregaEstandar>();
        s.AddSingleton<IFabricaEntrega, FabricaEntregaExpres>();
        s.AddSingleton<RegistroFabricasEntrega>();
        s.AddSingleton<ProcesoDevolucionBase, ProcesoDevolucionDefecto>();
        s.AddSingleton<ProcesoDevolucionBase, ProcesoDevolucionArrepentimiento>();

        // --- Pagos: Proxy -> Decorator -> Adapter/Proveedor ---
        s.AddSingleton<PasarelaLegadaSimulada>();
        s.AddScoped<PasarelaLegadaAdapter>();
        s.AddScoped<PasarelaAlternativaSimulada>();
        s.AddScoped<IPasarelaPago>(sp =>
        {
            var config = sp.GetRequiredService<ConfiguracionDemostracion>();
            IPasarelaPago proveedor = config.Proveedor == ProveedorPagoDemo.Legado
                ? sp.GetRequiredService<PasarelaLegadaAdapter>()
                : sp.GetRequiredService<PasarelaAlternativaSimulada>();
            var auditoria = sp.GetRequiredService<IRegistradorAuditoria>();
            var decorado = new AuditoriaPagoDecorator(proveedor, auditoria);
            return new PagoAutorizadoProxy(decorado, sp.GetRequiredService<ISesionUsuario>(), auditoria);
        });
        s.AddSingleton<IPasarelaReembolso, ReembolsoSimulado>();

        // --- Notificaciones (Factory Method) + Observer + Outbox ---
        s.AddSingleton<IRegistroNotificaciones, RegistroNotificacionesMemoria>();
        s.AddSingleton<CreadorNotificador, CreadorNotificadorEmail>();
        s.AddSingleton<CreadorNotificador, CreadorNotificadorSms>();
        s.AddSingleton<ProveedorNotificador>();
        s.AddSingleton<IObservadorEvento, ObservadorMetricas>();
        s.AddSingleton<IObservadorEvento, ObservadorAuditoria>();
        s.AddSingleton<IObservadorEvento, ObservadorNotificacion>();
        s.AddSingleton<IPublicadorEventos, PublicadorEventos>();
        s.AddScoped<ProcesadorOutbox>();

        // --- Bridge ---
        s.AddSingleton<IBufferVistaPrevia, BufferVistaPrevia>();
        s.AddSingleton<ISalidaDocumento, SalidaVistaPrevia>();
        s.AddSingleton<ISalidaDocumento, SalidaArchivoTxt>();

        // --- Chain, Command, Mediator ---
        s.AddSingleton<PipelineValidacionPedido>();
        s.AddSingleton<InvocadorComandos>();
        s.AddSingleton<IMediador, FormularioPrincipalMediator>();

        // --- Casos de uso (scoped) ---
        s.AddScoped<AutenticacionServicio>();
        s.AddScoped<ConstructorCatalogo>();
        s.AddScoped<CatalogoServicio>();
        s.AddScoped<ClienteServicio>();
        s.AddScoped<PedidoServicio>();
        s.AddScoped<ConfirmacionPedidoFacade>();
        s.AddScoped<CancelarPedidoServicio>();
        s.AddScoped<DespacharPedidoServicio>();
        s.AddScoped<EntregarPedidoServicio>();
        s.AddScoped<ProcesarDevolucionServicio>();
        s.AddScoped<ConsultasPedidoServicio>();
        s.AddScoped<ConsultasInventarioServicio>();
        s.AddScoped<ConsultasAuditoriaServicio>();
        s.AddScoped<ReportesServicio>();
        return s;
    }
}
