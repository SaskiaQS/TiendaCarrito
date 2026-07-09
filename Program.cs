using Microsoft.EntityFrameworkCore;
using TiendaCarrito.Data;
using TiendaCarrito.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlite(builder.Configuration.GetConnectionString("Conexion")));

builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (!db.Usuarios.Any())
    {
        db.Usuarios.Add(new Usuario
        {
            Nombre = "Administrador",
            Correo = "admin@tienda.com",
            Contrasena = "123456",
            Rol = "Admin"
        });

        db.SaveChanges();
    }

    if (!db.Productos.Any())
    {
        db.Productos.Add(new Producto
        {
            Nombre = "Notebook",
            Descripcion = "Notebook basica para estudiar",
            Precio = 3500000,
            Stock = 5,
            Imagen = "notebook.jpg"
        });

        db.Productos.Add(new Producto
        {
            Nombre = "Mouse",
            Descripcion = "Mouse simple USB",
            Precio = 50000,
            Stock = 20,
            Imagen = "mouse.jpg"
        });

        db.Productos.Add(new Producto
        {
            Nombre = "Teclado",
            Descripcion = "Teclado comun para computadora",
            Precio = 90000,
            Stock = 15,
            Imagen = "teclado.jpg"
        });

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();