using Microsoft.AspNetCore.Mvc;
using TiendaCarrito.Data;
using TiendaCarrito.Models;

namespace TiendaCarrito.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool EsAdmin()
        {
            string? rol = HttpContext.Session.GetString("UsuarioRol");

            if (rol == "Admin")
            {
                return true;
            }

            return false;
        }

        public IActionResult Index()
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            return View();
        }

        public IActionResult Productos()
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var productos = _context.Productos.ToList();

            return View(productos);
        }

        public IActionResult CrearProducto()
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            return View();
        }

        [HttpPost]
        public IActionResult CrearProducto(Producto producto)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            _context.Productos.Add(producto);
            _context.SaveChanges();

            return RedirectToAction("Productos");
        }

        public IActionResult EditarProducto(int id)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var producto = _context.Productos.Find(id);

            if (producto == null)
            {
                return RedirectToAction("Productos");
            }

            return View(producto);
        }

        [HttpPost]
        public IActionResult EditarProducto(Producto producto)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            _context.Productos.Update(producto);
            _context.SaveChanges();

            return RedirectToAction("Productos");
        }

        public IActionResult EliminarProducto(int id)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var producto = _context.Productos.Find(id);

            if (producto != null)
            {
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }

            return RedirectToAction("Productos");
        }

        public IActionResult Pedidos()
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var pedidos = _context.Pedidos
                .OrderByDescending(x => x.Fecha)
                .ToList();

            return View(pedidos);
        }

        public IActionResult CambiarEstado(int id, string estado)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var pedido = _context.Pedidos.Find(id);

            if (pedido != null)
            {
                pedido.Estado = estado;
                _context.SaveChanges();
            }

            return RedirectToAction("Pedidos");
        }

        public IActionResult DetallePedido(int id)
        {
            if (!EsAdmin())
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var pedido = _context.Pedidos.FirstOrDefault(x => x.Id == id);

            if (pedido == null)
            {
                return RedirectToAction("Pedidos");
            }

            var detalles = _context.PedidoDetalles
                .Where(x => x.PedidoId == id)
                .ToList();

            ViewBag.Pedido = pedido;

            return View(detalles);
        }
    }
}