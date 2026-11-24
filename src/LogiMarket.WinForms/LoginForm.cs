// ROL: pantalla 01 "Acceso". Identificación local con usuario/contraseña (hash verificado en Application).
// No contiene reglas: solo captura datos y muestra el resultado del caso de uso AutenticacionServicio.
using LogiMarket.Application.Seguridad;
using LogiMarket.WinForms.Controles;
using LogiMarket.WinForms.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace LogiMarket.WinForms;

public sealed class LoginForm : Form
{
    private readonly EjecutorOperaciones _ejecutor;
    private readonly TextBox _usuario = FabricaControles.Caja(180, "Usuario");
    private readonly TextBox _clave = FabricaControles.Caja(180, "Contraseña");
    private readonly Label _error = new() { AutoSize = true, ForeColor = Color.Firebrick };

    public LoginForm(EjecutorOperaciones ejecutor)
    {
        _ejecutor = ejecutor;
        Text = "LogiMarket 360 - Acceso";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);
        _clave.UseSystemPasswordChar = true;
        var ingresar = FabricaControles.Boton("Ingresar", async (_, _) => await IngresarAsync());
        AcceptButton = ingresar;
        var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true };
        panel.Controls.AddRange(new Control[]
        {
            FabricaControles.Etiqueta("Usuario:"), _usuario,
            FabricaControles.Etiqueta("Contraseña:"), _clave, _error, ingresar,
            new Label { AutoSize = true, ForeColor = Color.DimGray, Text = "Demo: admin / ventas / bodega / consulta (ver README)" }
        });
        Controls.Add(panel);
    }

    private async Task IngresarAsync()
    {
        _error.Text = "";
        var r = await _ejecutor.EjecutarAsync(sp => sp.GetRequiredService<AutenticacionServicio>().IniciarSesionAsync(_usuario.Text, _clave.Text));
        if (r.Exito) { DialogResult = DialogResult.OK; Close(); }
        else { _error.Text = r.Mensaje; _clave.Clear(); _clave.Focus(); }
    }
}
