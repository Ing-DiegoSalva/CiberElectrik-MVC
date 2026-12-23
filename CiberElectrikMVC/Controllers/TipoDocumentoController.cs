using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class TipoDocumentoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public TipoDocumentoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TipoDocumento
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.TiposDocumento.OrderBy(x => x.CodTipD);
            return View(await PaginatedList<TipoDocumento>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: TipoDocumento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: TipoDocumento/Create
        public IActionResult Create()
        {
            return View(new TipoDocumento());
        }

        // POST: TipoDocumento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomTipD,EstTipD")] TipoDocumento item)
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

        // GET: TipoDocumento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.TiposDocumento.FindAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: TipoDocumento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodTipD,NomTipD,EstTipD")] TipoDocumento item)
        {
            if (id != item.CodTipD) return NotFound();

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
                    if (!await _context.TiposDocumento.AnyAsync(x => x.CodTipD == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: TipoDocumento/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: TipoDocumento/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.TiposDocumento.FindAsync(id);
            if (item != null)
            {
                item.EstTipD = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: TipoDocumento/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: TipoDocumento/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.TiposDocumento.FindAsync(id);
            if (item != null)
            {
                item.EstTipD = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<TipoDocumento?> ObtenerAsync(int id)
        {
            return await _context.TiposDocumento.FirstOrDefaultAsync(x => x.CodTipD == id);
        }
    }
}
