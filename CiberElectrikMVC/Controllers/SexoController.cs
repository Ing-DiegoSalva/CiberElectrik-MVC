using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class SexoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public SexoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sexo
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.Sexos.OrderBy(x => x.CodSex);
            return View(await PaginatedList<Sexo>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: Sexo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Sexo/Create
        public IActionResult Create()
        {
            return View(new Sexo());
        }

        // POST: Sexo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomSex,EstSex")] Sexo item)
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

        // GET: Sexo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Sexos.FindAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Sexo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodSex,NomSex,EstSex")] Sexo item)
        {
            if (id != item.CodSex) return NotFound();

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
                    if (!await _context.Sexos.AnyAsync(x => x.CodSex == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: Sexo/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Sexo/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Sexos.FindAsync(id);
            if (item != null)
            {
                item.EstSex = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Sexo/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Sexo/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.Sexos.FindAsync(id);
            if (item != null)
            {
                item.EstSex = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<Sexo?> ObtenerAsync(int id)
        {
            return await _context.Sexos.FirstOrDefaultAsync(x => x.CodSex == id);
        }
    }
}
