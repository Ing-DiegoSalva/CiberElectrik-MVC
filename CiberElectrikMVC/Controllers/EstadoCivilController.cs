using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class EstadoCivilController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public EstadoCivilController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EstadoCivil
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.EstadosCiviles.OrderBy(x => x.CodEstC);
            return View(await PaginatedList<EstadoCivil>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: EstadoCivil/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: EstadoCivil/Create
        public IActionResult Create()
        {
            return View(new EstadoCivil());
        }

        // POST: EstadoCivil/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomEstC,EstEstC")] EstadoCivil item)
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

        // GET: EstadoCivil/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.EstadosCiviles.FindAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: EstadoCivil/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodEstC,NomEstC,EstEstC")] EstadoCivil item)
        {
            if (id != item.CodEstC) return NotFound();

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
                    if (!await _context.EstadosCiviles.AnyAsync(x => x.CodEstC == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: EstadoCivil/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: EstadoCivil/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.EstadosCiviles.FindAsync(id);
            if (item != null)
            {
                item.EstEstC = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: EstadoCivil/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: EstadoCivil/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.EstadosCiviles.FindAsync(id);
            if (item != null)
            {
                item.EstEstC = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<EstadoCivil?> ObtenerAsync(int id)
        {
            return await _context.EstadosCiviles.FirstOrDefaultAsync(x => x.CodEstC == id);
        }
    }
}
