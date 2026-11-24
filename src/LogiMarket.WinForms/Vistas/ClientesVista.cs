// ROL: pantalla 04 "Clientes": búsqueda, alta y edición (categoría NORMAL/VIP, activo). Autoriza Application.
using LogiMarket.Application.Clientes;
using LogiMarket.Application.Mediacion;
using LogiMarket.Application.Seguridad;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms.Vistas;

public sealed class ClientesVista : VistaBase
{
    private readonly DataGridView _grilla = FabricaControles.Grilla();
    private readonly TextBox _buscar = FabricaControles.Caja(120, "Buscar"), _nombre = FabricaControles.Caja(140, "Nombre"),
        _email = FabricaControles.Caja(160, "Email"), _telefono = FabricaControles.Caja(100, "Teléfono");
    private readonly ComboBox _categoria = FabricaControles.Combo(90);
    private readonly CheckBox _activo = new() { Text = "Activo", Checked = true, AutoSize = true, Margin = new Padding(6, 8, 6, 3) };
    private readonly List<Button> _acciones = new();

    public ClientesVista(ContextoVista contexto) : base(contexto)
    {
        _categoria.Items.AddRange(new object[] { new ItemCombo("NORMAL", CategoriaCliente.Normal), new ItemCombo("VIP", CategoriaCliente.Vip) });
        _categoria.SelectedIndex = 0;
        _grilla.SelectionChanged += (_, _) =>
        {
            if (_grilla.CurrentRow?.DataBoundItem is not ClienteFila f) return;
            _nombre.Text = f.Nombre; _email.Text = f.Email; _telefono.Text = f.Telefono; _activo.Checked = f.Activo;
            _categoria.SelectedIndex = f.Categoria == "VIP" ? 1 : 0;
        };
        Button B(string t, Func<Task> a) { var b = FabricaControles.Boton(t, async (_, _) => await EjecutarSeguroAsync(a)); _acciones.Add(b); return b; }
        var buscar = FabricaControles.Boton("Buscar", async (_, _) => await EjecutarSeguroAsync(() => CargarAsync(EventoVista.ClientesCambio)));
        var fila1 = FabricaControles.Fila(FabricaControles.Etiqueta("Buscar:"), _buscar, buscar);
        var fila2 = FabricaControles.Fila(FabricaControles.Etiqueta("Nombre"), _nombre, FabricaControles.Etiqueta("Email"), _email,
            FabricaControles.Etiqueta("Teléfono"), _telefono, FabricaControles.Etiqueta("Categoría"), _categoria, _activo,
            B("Crear", CrearAsync), B("Actualizar", ActualizarAsync));
        Controls.Add(FabricaControles.Apilar((fila1, false), (_grilla, true), (fila2, false)));
    }

    public override string Nombre => "Clientes";
    public override IReadOnlyCollection<EventoVista> Escucha => new[] { EventoVista.SesionCambio, EventoVista.ClientesCambio };

    protected override async Task CargarAsync(EventoVista evento)
    {
        var filtro = _buscar.Text;
        var clientes = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ClienteServicio>().ListarAsync(filtro));
        FabricaControles.Enlazar(_grilla, clientes.Select(c => new ClienteFila(c.Id, c.Nombre, c.Email, c.Telefono, c.Categoria.ToString().ToUpperInvariant(), c.Activo)));
        foreach (var b in _acciones) b.Enabled = Puede(Permiso.GestionarClientes);
    }

    private CategoriaCliente Categoria => (CategoriaCliente)((ItemCombo)_categoria.SelectedItem!).Valor!;

    private async Task CrearAsync()
    {
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ClienteServicio>().CrearAsync(_nombre.Text, _email.Text, _telefono.Text, Categoria));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.ClientesCambio);
        await CargarAsync(EventoVista.ClientesCambio);
    }

    private async Task ActualizarAsync()
    {
        if (_grilla.CurrentRow?.DataBoundItem is not ClienteFila f) { FabricaControles.Informar("Seleccione un cliente.", true); return; }
        var r = await Ejecutor.EjecutarAsync(sp => sp.GetRequiredService<ClienteServicio>().ActualizarAsync(f.Id, _nombre.Text, _email.Text, _telefono.Text, Categoria, _activo.Checked));
        Mostrar(r);
        if (r.Exito) await NotificarAsync(EventoVista.ClientesCambio);
        await CargarAsync(EventoVista.ClientesCambio);
    }
}
