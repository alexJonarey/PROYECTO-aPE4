// ROL: entorno de INTEGRACIÓN: contenedor DI real + SQLite en un archivo temporal ÚNICO por prueba
// (aislamiento total). Aplica la inicialización real (esquema + semilla idempotente) y expone ayudantes.
using LogiMarket.Application.Clientes;
using LogiMarket.Application.Comandos;
using LogiMarket.Application.Common;
using LogiMarket.Application.Configuracion;
using LogiMarket.Application.Consultas;
using LogiMarket.Application.Pedidos;
using LogiMarket.Application.Puertos;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Borrador;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using LogiMarket.Infrastructure;
using LogiMarket.Infrastructure.DependencyInjection;
using LogiMarket.Infrastructure.Persistencia;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.Tests.Soporte;

public sealed class EntornoPruebas : IDisposable
{
    private readonly string _ruta;
    private readonly string _salidas;

    private EntornoPruebas(ServiceProvider proveedor, RelojFalso reloj, string ruta, string salidas)
    {
        Proveedor = proveedor; Reloj = reloj; _ruta = ruta; _salidas = salidas;
    }

    public ServiceProvider Proveedor { get; }
    public RelojFalso Reloj { get; }
    public ConfiguracionDemostracion Config => Proveedor.GetRequiredService<ConfiguracionDemostracion>();
    public string Salidas => _salidas;

    public static async Task<EntornoPruebas> CrearAsync(RolUsuario rol = RolUsuario.Admin)
    {
        var id = Guid.NewGuid().ToString("N");
        var ruta = Path.Combine(Path.GetTempPath(), $"lm_{id}.db");
        var salidas = Path.Combine(Path.GetTempPath(), $"lm_out_{id}");
        var servicios = new ServiceCollection();
        servicios.AgregarLogiMarket(new OpcionesInfraestructura(ruta, salidas));
        var reloj = new RelojFalso(ConstructorDatos.T0);
        servicios.AddSingleton<IReloj>(reloj);   // el último registro gana: reemplaza al reloj real
        var proveedor = servicios.BuildServiceProvider();
        await InicializadorBaseDatos.InicializarAsync(proveedor);
        var e = new EntornoPruebas(proveedor, reloj, ruta, salidas);
        e.IniciarSesion(rol);
        return e;
    }

    public void IniciarSesion(RolUsuario rol) =>
        Proveedor.GetRequiredService<ISesionUsuario>().Iniciar(new UsuarioSesion(Guid.NewGuid(), rol.ToString().ToLowerInvariant(), rol));

    public async Task<T> EnScope<T>(Func<IServiceProvider, Task<T>> operacion)
    {
        using var scope = Proveedor.CreateScope();
        return await operacion(scope.ServiceProvider);
    }

    public Task<Guid> CrearPedidoAsync(string cliente, TipoEntrega entrega, params (string Sku, int Cantidad)[] lineas) =>
        EnScope(async sp =>
        {
            var cli = (await sp.GetRequiredService<ClienteServicio>().ListarAsync()).First(c => c.Nombre == cliente);
            var servicio = sp.GetRequiredService<PedidoServicio>();
            var borrador = new PedidoBorrador();
            borrador.SeleccionarCliente(cli.Id);
            borrador.DefinirEntrega(entrega);
            foreach (var (sku, cant) in lineas) borrador.AgregarLinea(await servicio.CrearLineaAsync(sku, cant));
            var r = await servicio.GuardarBorradorAsync(borrador);
            if (!r.Exito) throw new InvalidOperationException(r.Mensaje);
            return r.Valor;
        });

    public Task<Resultado<ConfirmacionPedidoDto>> ConfirmarAsync(Guid pedidoId, string? clave = null) =>
        EnScope(sp => sp.GetRequiredService<ConfirmacionPedidoFacade>().ConfirmarAsync(pedidoId, clave ?? Guid.NewGuid().ToString("N")));

    public Task<Resultado<string>> DespacharAsync(Guid id) =>
        EnScope(sp => sp.GetRequiredService<DespacharPedidoServicio>().DespacharAsync(id));

    public Task<Resultado> EntregarAsync(Guid id) =>
        EnScope(sp => sp.GetRequiredService<EntregarPedidoServicio>().EntregarAsync(id));

    public async Task<Guid> EntregadoAsync(string cliente, TipoEntrega entrega, params (string Sku, int Cantidad)[] lineas)
    {
        var id = await CrearPedidoAsync(cliente, entrega, lineas);
        Assert.True((await ConfirmarAsync(id)).Exito);
        Assert.True((await DespacharAsync(id)).Exito);
        Assert.True((await EntregarAsync(id)).Exito);
        return id;
    }

    public async Task<int> StockAsync(string sku) =>
        (await EnScope(sp => sp.GetRequiredService<ConsultasInventarioServicio>().ExistenciasAsync())).First(p => p.Sku == sku).Stock;

    public Task<Pedido> PedidoAsync(Guid id) =>
        EnScope(async sp => (await sp.GetRequiredService<ConsultasPedidoServicio>().ObtenerAsync(id))!);

    public async Task<int> ContarPagosAsync() => (await EnScope(sp => sp.GetRequiredService<IPagoRepositorio>().ListarAsync())).Count;

    public async Task<int> ContarAuditoriaAsync(string accion) =>
        (await EnScope(sp => sp.GetRequiredService<IAuditoriaRepositorio>().ListarAsync(5000))).Count(a => a.Accion == accion);

    public void Dispose()
    {
        Proveedor.Dispose();
        SqliteConnection.ClearAllPools();
        try { File.Delete(_ruta); if (Directory.Exists(_salidas)) Directory.Delete(_salidas, true); } catch { /* limpieza best-effort */ }
    }
}
