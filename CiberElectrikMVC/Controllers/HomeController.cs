using System.Diagnostics;
using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Menú principal
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProductos = await _context.Productos.CountAsync(x => x.EstPro);
            ViewBag.TotalClientes = await _context.Clientes.CountAsync(x => x.EstCli);
            ViewBag.TotalEmpleados = await _context.Empleados.CountAsync(x => x.EstEmp);
            ViewBag.TotalCategorias = await _context.Categorias.CountAsync(x => x.EstCat);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
