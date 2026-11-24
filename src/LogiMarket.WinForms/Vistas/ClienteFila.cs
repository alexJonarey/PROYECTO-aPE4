// ROL: fila de presentación (proyección de solo lectura) que enlaza la grilla de clientes.
namespace LogiMarket.WinForms.Vistas;

internal sealed record ClienteFila(Guid Id, string Nombre, string Email, string Telefono, string Categoria, bool Activo);
