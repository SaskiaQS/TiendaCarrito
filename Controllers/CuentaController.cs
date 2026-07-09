using Microsoft.AspNetCore.Mvc;
using TiendaCarrito.Data;
using TiendaCarrito.Models;

namespace TiendaCarrito.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;

        public CuentaController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(Usuario usuario)
        {
            if (usuario.Nombre == null || usuario.Correo == null || usuario.Contrasena == null)
            {
                ViewBag.Mensaje = "Complete todos los campos";
                return View();
            }

            var existe = _context.Usuarios.FirstOrDefault(x => x.Correo == usuario.Correo);

            if (existe != null)
            {
                ViewBag.Mensaje = "El correo ya esta registrado";
                return View();
            }

            usuario.Rol = "Cliente";

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string contrasena)
        {
            var usuario = _context.Usuarios.FirstOrDefault(x => x.Correo == correo && x.Contrasena == contrasena);

            if (usuario == null)
            {
                ViewBag.Mensaje = "Correo o contrasena incorrectos";
                return View();
            }

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol);

            return RedirectToAction("Index", "Productos");
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Productos");
        }

        public IActionResult Recuperar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Recuperar(string correo)
        {
            var usuario = _context.Usuarios.FirstOrDefault(x => x.Correo == correo);

            if (usuario == null)
            {
                ViewBag.Mensaje = "No existe un usuario con ese correo";
                return View();
            }

            ViewBag.Mensaje = "Recuperacion simulada. Su contrasena es: " + usuario.Contrasena;

            return View();
        }
    }
}