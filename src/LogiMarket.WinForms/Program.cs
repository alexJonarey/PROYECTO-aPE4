// ROL: COMPOSITION ROOT. Único punto que ensambla el contenedor DI (Microsoft.Extensions.DependencyInjection),
// inicializa la base (migraciones + semilla), procesa eventos Outbox pendientes (recuperación tras reinicio)
// y abre Acceso -> ventana principal. No contiene lógica de negocio.
using LogiMarket.Application.Eventos;
using LogiMarket.Infrastructure;
using LogiMarket.Infrastructure.DependencyInjection;
using LogiMarket.Infrastructure.Persistencia;
using LogiMarket.WinForms.Infraestructura;
using LogiMarket.WinForms.Vistas;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LogiMarket360");
        Directory.CreateDirectory(carpeta);
        var opciones = new OpcionesInfraestructura(Path.Combine(carpeta, "logimarket.db"), Path.Combine(carpeta, "comprobantes"));

        var servicios = new ServiceCollection();
        servicios.AgregarLogiMarket(opciones);
        servicios.AddSingleton<EjecutorOperaciones>();
        servicios.AddSingleton<ContextoVista>();
        servicios.AddTransient<LoginForm>();
        servicios.AddTransient<MainForm>();
        servicios.AddTransient<PanelGeneralVista>();
        servicios.AddTransient<CatalogoVista>();
        servicios.AddTransient<ClientesVista>();
        servicios.AddTransient<CarritoVista>();
        servicios.AddTransient<PedidosVista>();
        servicios.AddTransient<CobroVista>();
        servicios.AddTransient<DespachoVista>();
        servicios.AddTransient<DevolucionesVista>();
        servicios.AddTransient<InventarioVista>();
        servicios.AddTransient<ReportesVista>();
        servicios.AddTransient<AuditoriaVista>();
        servicios.AddTransient<DemostracionVista>();

        using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        try
        {
            InicializadorBaseDatos.InicializarAsync(proveedor).GetAwaiter().GetResult();
            using (var scope = proveedor.CreateScope())
                scope.ServiceProvider.GetRequiredService<ProcesadorOutbox>().ProcesarSinFallarAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo inicializar la base de datos:\n{ex.Message}", "LogiMarket 360", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        while (true)
        {
            using var login = proveedor.GetRequiredService<LoginForm>();
            if (login.ShowDialog() != DialogResult.OK) break;
            using var principal = proveedor.GetRequiredService<MainForm>();
            System.Windows.Forms.Application.Run(principal);
            if (!principal.CerroSesion) break;
        }
    }
}
