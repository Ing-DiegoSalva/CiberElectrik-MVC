using CiberElectrikMVC.Data;
using CiberElectrikMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int TamanoPagina = 10;

        public EmpleadoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Empleado
        public async Task<IActionResult> Index(int pagina = 1)
        {
            var lista = _context.Empleados.Include(x => x.Distrito).Include(x => x.Rol).Include(x => x.TipoDocumento).Include(x => x.Sexo).Include(x => x.EstadoCivil).OrderBy(x => x.CodEmp);
            return View(await PaginatedList<Empleado>.CreateAsync(lista, pagina, TamanoPagina));
        }

        // GET: Empleado/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: Empleado/Create
        public IActionResult Create()
        {
            CargarListas();
            return View(new Empleado());
        }

        // POST: Empleado/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomEmp,ApePEmp,ApeMEmp,DocEmp,DirEmp,FecEmp,NacEmp,TelEmp,CelEmp,CorEmp,UsuEmp,ClaEmp,EstEmp,CodDis,CodRol,CodTipD,CodSex,CodEstC")] Empleado item)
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

        // GET: Empleado/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Empleados.FindAsync(id.Value);
            if (item == null) return NotFound();
            CargarListas(item);
            return View(item);
        }

        // POST: Empleado/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodEmp,NomEmp,ApePEmp,ApeMEmp,DocEmp,DirEmp,FecEmp,NacEmp,TelEmp,CelEmp,CorEmp,UsuEmp,ClaEmp,EstEmp,CodDis,CodRol,CodTipD,CodSex,CodEstC")] Empleado item)
        {
            if (id != item.CodEmp) return NotFound();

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
                    if (!await _context.Empleados.AnyAsync(x => x.CodEmp == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            CargarListas(item);
            return View(item);
        }

        // GET: Empleado/Delete/5  (confirmación de eliminación lógica)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Empleado/Delete/5  (eliminación lógica: estado = false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Empleados.FindAsync(id);
            if (item != null)
            {
                item.EstEmp = false;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro deshabilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Empleado/Enable/5  (confirmación de habilitación)
        public async Task<IActionResult> Enable(int? id)
        {
            if (id == null) return NotFound();
            var item = await ObtenerAsync(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Empleado/Enable/5  (habilitación: estado = true)
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableConfirmed(int id)
        {
            var item = await _context.Empleados.FindAsync(id);
            if (item != null)
            {
                item.EstEmp = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Registro habilitado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<Empleado?> ObtenerAsync(int id)
        {
            return await _context.Empleados.Include(x => x.Distrito).Include(x => x.Rol).Include(x => x.TipoDocumento).Include(x => x.Sexo).Include(x => x.EstadoCivil).FirstOrDefaultAsync(x => x.CodEmp == id);
        }

        private void CargarListas(Empleado? e = null)
        {
            int s0 = e?.CodDis ?? 0;
            ViewData["CodDis"] = new SelectList(
                _context.Distritos.Where(x => x.EstDis || x.CodDis == s0).OrderBy(x => x.NomDis),
                "CodDis", "NomDis", s0);
            int s1 = e?.CodRol ?? 0;
            ViewData["CodRol"] = new SelectList(
                _context.Roles.Where(x => x.EstRol || x.CodRol == s1).OrderBy(x => x.NomRol),
                "CodRol", "NomRol", s1);
            int s2 = e?.CodTipD ?? 0;
            ViewData["CodTipD"] = new SelectList(
                _context.TiposDocumento.Where(x => x.EstTipD || x.CodTipD == s2).OrderBy(x => x.NomTipD),
                "CodTipD", "NomTipD", s2);
            int s3 = e?.CodSex ?? 0;
            ViewData["CodSex"] = new SelectList(
                _context.Sexos.Where(x => x.EstSex || x.CodSex == s3).OrderBy(x => x.NomSex),
                "CodSex", "NomSex", s3);
            int s4 = e?.CodEstC ?? 0;
            ViewData["CodEstC"] = new SelectList(
                _context.EstadosCiviles.Where(x => x.EstEstC || x.CodEstC == s4).OrderBy(x => x.NomEstC),
                "CodEstC", "NomEstC", s4);
        }
    }
}
