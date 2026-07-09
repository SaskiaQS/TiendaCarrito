using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TiendaCarrito.Data;
using TiendaCarrito.Models;

namespace TiendaCarrito.Controllers
{
    public class CarritoController : Controller
    {
        private readonly AppDbContext _context;

        public CarritoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<CarritoItem> carrito = ObtenerCarrito();

            decimal subtotal = carrito.Sum(x => x.Subtotal);
            decimal impuesto = subtotal * 0.10m;
            decimal total = subtotal + impuesto;

            ViewBag.Subtotal = subtotal;
            ViewBag.Impuesto = impuesto;
            ViewBag.Total = total;

            return View(carrito);
        }

        public IActionResult Agregar(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return RedirectToAction("Index", "Productos");
            }

            List<CarritoItem> carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.ProductoId == id);

            if (item == null)
            {
                carrito.Add(new CarritoItem
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = 1
                });
            }
            else
            {
                item.Cantidad = item.Cantidad + 1;
            }

            GuardarCarrito(carrito);

            return RedirectToAction("Index");
        }

        public IActionResult Sumar(int id)
        {
            List<CarritoItem> carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.ProductoId == id);

            if (item != null)
            {
                item.Cantidad = item.Cantidad + 1;
            }

            GuardarCarrito(carrito);

            return RedirectToAction("Index");
        }

        public IActionResult Restar(int id)
        {
            List<CarritoItem> carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.ProductoId == id);

            if (item != null)
            {
                item.Cantidad = item.Cantidad - 1;

                if (item.Cantidad <= 0)
                {
                    carrito.Remove(item);
                }
            }

            GuardarCarrito(carrito);

            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            List<CarritoItem> carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.ProductoId == id);

            if (item != null)
            {
                carrito.Remove(item);
            }

            GuardarCarrito(carrito);

            return RedirectToAction("Index");
        }

        public IActionResult Vaciar()
        {
            HttpContext.Session.Remove("carrito");

            return RedirectToAction("Index");
        }

        private List<CarritoItem> ObtenerCarrito()
        {
            string datos = HttpContext.Session.GetString("carrito");

            if (datos == null)
            {
                return new List<CarritoItem>();
            }

            return JsonSerializer.Deserialize<List<CarritoItem>>(datos);
        }

        private void GuardarCarrito(List<CarritoItem> carrito)
        {
            string datos = JsonSerializer.Serialize(carrito);

            HttpContext.Session.SetString("carrito", datos);
        }
    }
}