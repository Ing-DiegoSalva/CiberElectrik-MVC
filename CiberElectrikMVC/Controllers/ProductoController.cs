using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public ProductoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Producto
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.Productos.Include(x => x.Categoria).Include(x => x.Marca).OrderBy(x => x.CodPro);
            return View(await PaginatedList<Producto>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: Producto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Producto/Create
        public IActionResult Create()
        {
            CargarListas();
            return View(new Producto());
        }

        // POST: Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomPro,DesPro,PrePro,CanPro,FecIng,EstPro,CodCat,CodMar")] Producto item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            CargarListas(item);
            return View(item);
        }

        // GET: Producto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Productos.FindAsync(id.Value);
            if (item == null) return NotFound();
            CargarListas(item);
            return View(item);
        }

        // POST: Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodPro,NomPro,DesPro,PrePro,CanPro,FecIng,EstPro,CodCat,CodMar")] Producto item)
        {
            if (id != item.CodPro) return NotFound();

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
                    if (!await _context.Productos.AnyAsync(x => x.CodPro == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            CargarListas(item);
            return View(item);
        }

        // GET: Producto/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Producto/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Productos.FindAsync(id);
            if (item != null)
            {
                item.EstPro = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Producto/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Producto/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.Productos.FindAsync(id);
            if (item != null)
            {
                item.EstPro = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<Producto?> ObtenerAsync(int id)
        {
            return await _context.Productos.Include(x => x.Categoria).Include(x => x.Marca).FirstOrDefaultAsync(x => x.CodPro == id);
        }

        private void CargarListas(Producto? e = null)
        {
            int s0 = e?.CodCat ?? 0;
            ViewData["CodCat"] = new SelectList(
                _context.Categorias.Where(x => x.EstCat || x.CodCat == s0).OrderBy(x => x.NomCat),
                "CodCat", "NomCat", s0);
            int s1 = e?.CodMar ?? 0;
            ViewData["CodMar"] = new SelectList(
                _context.Marcas.Where(x => x.EstMar || x.CodMar == s1).OrderBy(x => x.NomMar),
                "CodMar", "NomMar", s1);
        }
    }
}
