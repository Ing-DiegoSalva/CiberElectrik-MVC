using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public CategoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categoria
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.Categorias.OrderBy(x => x.CodCat);
            return View(await PaginatedList<Categoria>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: Categoria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Categoria/Create
        public IActionResult Create()
        {
            return View(new Categoria());
        }

        // POST: Categoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomCat,EstCat")] Categoria item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: Categoria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Categorias.FindAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Categoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodCat,NomCat,EstCat")] Categoria item)
        {
            if (id != item.CodCat) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Registro actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Categorias.AnyAsync(x => x.CodCat == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: Categoria/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Categoria/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Categorias.FindAsync(id);
            if (item != null)
            {
                item.EstCat = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Categoria/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Categoria/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.Categorias.FindAsync(id);
            if (item != null)
            {
                item.EstCat = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<Categoria?> ObtenerAsync(int id)
        {
            return await _context.Categorias.FirstOrDefaultAsync(x => x.CodCat == id);
        }
    }
}
