// ROL: componentes visuales REUTILIZABLES (DRY): etiquetas, cajas, botones, grillas con formato decimal
// consistente, conservación de la fila seleccionada, mensajes y confirmaciones. Accesibilidad básica:
// orden de TAB natural, etiquetas asociadas y foco visible (comportamiento estándar de WinForms).
using System.Globalization;

namespace LogiMarket.WinForms.Controles;

public static class FabricaControles
{
    public static Label Etiqueta(string texto) =>
        new() { Text = texto, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6, 9, 2, 3), AccessibleName = texto };

    public static TextBox Caja(int ancho = 120, string? nombreAccesible = null) =>
        new() { Width = ancho, Margin = new Padding(2, 5, 6, 3), AccessibleName = nombreAccesible ?? "campo" };

    public static Button Boton(string texto, EventHandler manejador)
    {
        var b = new Button { Text = texto, AutoSize = true, Margin = new Padding(4, 3, 4, 3), AccessibleName = texto };
        b.Click += manejador;
        return b;
    }

    public static ComboBox Combo(int ancho = 170) =>
        new() { Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(2, 5, 6, 3) };

    public static NumericUpDown Cantidad(int min = 1, int max = 1000, int valor = 1) =>
        new() { Minimum = min, Maximum = max, Value = valor, Width = 70, Margin = new Padding(2, 5, 6, 3) };

    public static FlowLayoutPanel Fila(params Control[] controles)
    {
        var f = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
        f.Controls.AddRange(controles);
        return f;
    }

    public static DataGridView Grilla() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        BackgroundColor = SystemColors.Window
    };

    public static TableLayoutPanel Apilar(params (Control Control, bool Relleno)[] filas)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = filas.Length };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var rellenos = Math.Max(1, filas.Count(f => f.Relleno));
        foreach (var (control, relleno) in filas)
        {
            t.RowStyles.Add(relleno ? new RowStyle(SizeType.Percent, 100f / rellenos) : new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;
            t.Controls.Add(control);
        }
        return t;
    }

    /// <summary>Enlaza datos conservando la fila seleccionada y aplicando formato decimal 0.00.</summary>
    public static void Enlazar<T>(DataGridView grilla, IEnumerable<T> datos)
    {
        var indice = grilla.CurrentRow?.Index ?? -1;
        grilla.DataSource = datos.ToList();
        foreach (DataGridViewColumn c in grilla.Columns)
        {
            if (c.ValueType == typeof(decimal) || c.ValueType == typeof(decimal?))
            {
                c.DefaultCellStyle.Format = "0.00";
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (c.Name is "Id" or "Metadatos") c.Visible = false;
        }
        if (indice >= 0 && indice < grilla.Rows.Count)
        {
            grilla.CurrentCell = grilla.Rows[indice].Cells.Cast<DataGridViewCell>().First(x => x.Visible);
            grilla.Rows[indice].Selected = true;
        }
    }

    public static decimal LeerDecimal(TextBox caja)
    {
        var t = caja.Text.Trim();
        if (decimal.TryParse(t, NumberStyles.Number, CultureInfo.CurrentCulture, out var v)) return v;
        if (decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out v)) return v;
        throw new FormatException($"Valor numérico inválido: '{t}'.");
    }

    public static int LeerEntero(TextBox caja) =>
        int.TryParse(caja.Text.Trim(), out var v) ? v : throw new FormatException($"Entero inválido: '{caja.Text}'.");

    public static void Informar(string texto, bool advertencia = false) =>
        MessageBox.Show(texto, "LogiMarket 360", MessageBoxButtons.OK, advertencia ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

    public static bool Confirmar(string texto) =>
        MessageBox.Show(texto, "Confirmar acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
