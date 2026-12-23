using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("codemp") != null)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel());
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Solo empleados habilitados. La comparación de usuario y clave se hace
            // en memoria para que distinga mayúsculas y minúsculas.
            var empleado = await _context.Empleados
                .Include(e => e.Rol)
                .FirstOrDefaultAsync(e => e.UsuEmp == model.Usuario && e.EstEmp);

            if (empleado == null
                || empleado.UsuEmp != model.Usuario
                || empleado.ClaEmp != model.Clave)
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                return View(model);
            }

            HttpContext.Session.SetInt32("codemp", empleado.CodEmp);
            HttpContext.Session.SetString("nombre", empleado.NomEmp + " " + empleado.ApePEmp);
            HttpContext.Session.SetString("rol", empleado.Rol?.NomRol ?? "");

            return RedirectToAction("Index", "Home");
        }

        // GET: Login/Salir
        public IActionResult Salir()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Index));
        }
    }
}
