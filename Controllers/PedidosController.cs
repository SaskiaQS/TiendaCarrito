using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TiendaCarrito.Data;
using TiendaCarrito.Models;

namespace TiendaCarrito.Controllers
{
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Pago()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            List<CarritoItem> carrito = ObtenerCarrito();

            if (carrito.Count == 0)
            {
                return RedirectToAction("Index", "Carrito");
            }

            decimal subtotal = carrito.Sum(x => x.Subtotal);
            decimal impuesto = subtotal * 0.10m;
            decimal total = subtotal + impuesto;

            ViewBag.Subtotal = subtotal;
            ViewBag.Impuesto = impuesto;
            ViewBag.Total = total;

            return View(carrito);
        }

        [HttpPost]
        public IActionResult ConfirmarPago(string formaPago)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            List<CarritoItem> carrito = ObtenerCarrito();

            if (carrito.Count == 0)
            {
                return RedirectToAction("Index", "Carrito");
            }

            decimal subtotal = carrito.Sum(x => x.Subtotal);
            decimal impuesto = subtotal * 0.10m;
            decimal total = subtotal + impuesto;

            Pedido pedido = new Pedido
            {
                UsuarioId = usuarioId.Value,
                Fecha = DateTime.Now,
                Total = total,
                Estado = "Pendiente"
            };

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            foreach (var item in carrito)
            {
                PedidoDetalle detalle = new PedidoDetalle
                {
                    PedidoId = pedido.Id,
                    ProductoId = item.ProductoId,
                    NombreProducto = item.NombreProducto,
                    Precio = item.Precio,
                    Cantidad = item.Cantidad,
                    Subtotal = item.Subtotal
                };

                _context.PedidoDetalles.Add(detalle);

                var producto = _context.Productos.Find(item.ProductoId);

                if (producto != null)
                {
                    producto.Stock = producto.Stock - item.Cantidad;
                }
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("carrito");

            return RedirectToAction("Confirmado", new { id = pedido.Id });
        }

        public IActionResult Confirmado(int id)
        {
            var pedido = _context.Pedidos.FirstOrDefault(x => x.Id == id);

            if (pedido == null)
            {
                return RedirectToAction("Index", "Productos");
            }

            return View(pedido);
        }

        public IActionResult Historial()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var pedidos = _context.Pedidos
                .Where(x => x.UsuarioId == usuarioId.Value)
                .OrderByDescending(x => x.Fecha)
                .ToList();

            return View(pedidos);
        }

        public IActionResult Detalle(int id)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var pedido = _context.Pedidos.FirstOrDefault(x => x.Id == id && x.UsuarioId == usuarioId.Value);

            if (pedido == null)
            {
                return RedirectToAction("Historial");
            }

            var detalles = _context.PedidoDetalles
                .Where(x => x.PedidoId == id)
                .ToList();

            ViewBag.Pedido = pedido;

            return View(detalles);
        }

        private List<CarritoItem> ObtenerCarrito()
        {
            string? datos = HttpContext.Session.GetString("carrito");

            if (datos == null)
            {
                return new List<CarritoItem>();
            }

            return JsonSerializer.Deserialize<List<CarritoItem>>(datos) ?? new List<CarritoItem>();
        }
    }
}