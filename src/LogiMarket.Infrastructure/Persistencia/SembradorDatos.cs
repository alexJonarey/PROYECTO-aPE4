// ROL: datos semilla IDEMPOTENTES: cada elemento se crea solo si no existe, por lo que relanzar la
// semilla no duplica nada. Productos/stock oficiales de la guía, kits anidados, usuarios y clientes de
// prueba (FICTICIOS; las contraseñas de demostración se documentan en el README).
using LogiMarket.Application.Puertos;
using LogiMarket.Domain.Entities;
using LogiMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LogiMarket.Infrastructure.Persistencia;

public static class SembradorDatos
{
    public static async Task SembrarAsync(LogiMarketDbContext ctx, IHasheadorContrasena hasheador)
    {
        var productos = new (string Sku, string Nombre, string Cat, string Desc, decimal Precio, decimal Peso, int Stock)[]
        {
            ("P01", "Mouse USB", "Periféricos", "Mouse óptico USB", 20.00m, 0.20m, 8),
            ("P02", "Teclado", "Periféricos", "Teclado estándar USB", 30.00m, 0.70m, 5),
            ("P03", "Memoria USB", "Almacenamiento", "Memoria USB 32 GB", 10.00m, 0.10m, 20),
            ("P04", "Webcam", "Video", "Webcam HD", 40.00m, 0.35m, 4),
            ("P05", "Alfombrilla", "Accesorios", "Alfombrilla para mouse", 5.00m, 0.10m, 30)
        };
        foreach (var p in productos)
            if (!await ctx.Productos.AnyAsync(x => x.Sku == p.Sku))
                ctx.Productos.Add(new Producto(p.Sku, p.Nombre, p.Cat, p.Desc, p.Precio, p.Peso, p.Stock));
        await ctx.SaveChangesAsync();

        var p01 = await ctx.Productos.FirstAsync(x => x.Sku == "P01");
        var p02 = await ctx.Productos.FirstAsync(x => x.Sku == "P02");
        var p03 = await ctx.Productos.FirstAsync(x => x.Sku == "P03");

        if (!await ctx.Kits.AnyAsync(k => k.Sku == "KIT_OFICINA"))
        {
            var oficina = new Kit("KIT_OFICINA", "Kit Oficina", "Mouse + Teclado");
            oficina.AgregarProducto(p01.Id, 1);
            oficina.AgregarProducto(p02.Id, 1);
            ctx.Kits.Add(oficina);
            await ctx.SaveChangesAsync();
        }
        if (!await ctx.Kits.AnyAsync(k => k.Sku == "KIT_TELETRABAJO"))
        {
            var oficina = await ctx.Kits.FirstAsync(k => k.Sku == "KIT_OFICINA");
            var tele = new Kit("KIT_TELETRABAJO", "Kit Teletrabajo", "Kit Oficina + Memoria USB");
            tele.AgregarKit(oficina.Id, 1);
            tele.AgregarProducto(p03.Id, 1);
            ctx.Kits.Add(tele);
            await ctx.SaveChangesAsync();
        }

        var usuarios = new (string Nombre, string Clave, RolUsuario Rol)[]
        {
            ("admin", "Admin123*", RolUsuario.Admin),
            ("ventas", "Ventas123*", RolUsuario.Ventas),
            ("bodega", "Bodega123*", RolUsuario.Bodega),
            ("consulta", "Consulta123*", RolUsuario.Consulta)
        };
        foreach (var u in usuarios)
            if (!await ctx.Usuarios.AnyAsync(x => x.NombreUsuario == u.Nombre))
                ctx.Usuarios.Add(new Usuario(u.Nombre, hasheador.Hashear(u.Clave), u.Rol));

        var clientes = new (string Nombre, string Email, string Tel, CategoriaCliente Cat)[]
        {
            ("Ana", "ana@ejemplo.test", "0990000001", CategoriaCliente.Vip),
            ("Luis", "luis@ejemplo.test", "0990000002", CategoriaCliente.Normal),
            ("Carmen", "carmen@ejemplo.test", "0990000003", CategoriaCliente.Normal)
        };
        foreach (var c in clientes)
            if (!await ctx.Clientes.AnyAsync(x => x.Nombre == c.Nombre))
                ctx.Clientes.Add(new Cliente(c.Nombre, c.Email, c.Tel, c.Cat));
        await ctx.SaveChangesAsync();
    }
}
