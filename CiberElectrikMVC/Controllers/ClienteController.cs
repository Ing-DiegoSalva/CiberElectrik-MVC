using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public ClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cliente
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.Clientes.Include(x => x.Distrito).Include(x => x.TipoDocumento).Include(x => x.Sexo).OrderBy(x => x.CodCli);
            return View(await PaginatedList<Cliente>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: Cliente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Cliente/Create
        public IActionResult Create()
        {
            CargarListas();
            return View(new Cliente());
        }

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomCli,ApePCli,ApeMCli,DocCli,FecCli,NacCli,DirCli,TelCli,CelCli,CorCli,EstCli,CodDis,CodTipD,CodSex")] Cliente item)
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

        // GET: Cliente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Clientes.FindAsync(id.Value);
            if (item == null) return NotFound();
            CargarListas(item);
            return View(item);
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodCli,NomCli,ApePCli,ApeMCli,DocCli,FecCli,NacCli,DirCli,TelCli,CelCli,CorCli,EstCli,CodDis,CodTipD,CodSex")] Cliente item)
        {
            if (id != item.CodCli) return NotFound();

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
                    if (!await _context.Clientes.AnyAsync(x => x.CodCli == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            CargarListas(item);
            return View(item);
        }

        // GET: Cliente/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Cliente/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Clientes.FindAsync(id);
            if (item != null)
            {
                item.EstCli = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Cliente/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Cliente/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.Clientes.FindAsync(id);
            if (item != null)
            {
                item.EstCli = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<Cliente?> ObtenerAsync(int id)
        {
            return await _context.Clientes.Include(x => x.Distrito).Include(x => x.TipoDocumento).Include(x => x.Sexo).FirstOrDefaultAsync(x => x.CodCli == id);
        }

        private void CargarListas(Cliente? e = null)
        {
            int s0 = e?.CodDis ?? 0;
            ViewData["CodDis"] = new SelectList(
                _context.Distritos.Where(x => x.EstDis || x.CodDis == s0).OrderBy(x => x.NomDis),
                "CodDis", "NomDis", s0);
            int s1 = e?.CodTipD ?? 0;
            ViewData["CodTipD"] = new SelectList(
                _context.TiposDocumento.Where(x => x.EstTipD || x.CodTipD == s1).OrderBy(x => x.NomTipD),
                "CodTipD", "NomTipD", s1);
            int s2 = e?.CodSex ?? 0;
            ViewData["CodSex"] = new SelectList(
                _context.Sexos.Where(x => x.EstSex || x.CodSex == s2).OrderBy(x => x.NomSex),
                "CodSex", "NomSex", s2);
        }
    }
}
