using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VacunacionCOVID.Models;

namespace VacunacionCOVID.Controllers
{
    public class TipoVacunasController : Controller
    {
        private readonly AppDbContext _context;

        public TipoVacunasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TipoVacunas
        public async Task<IActionResult> Index()
        {
            return View(await _context.TipoVacunas.ToListAsync());
        }

        // GET: TipoVacunas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVacuna = await _context.TipoVacunas
                .FirstOrDefaultAsync(m => m.TipoVacunaID == id);
            if (tipoVacuna == null)
            {
                return NotFound();
            }

            return View(tipoVacuna);
        }

        // GET: TipoVacunas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoVacunas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoVacunaID,Descripcion,CantidadDosis,IntervaloAplicacionVacuna,DiasEntreDosis,DiasEntre23,DiasEntre34,DiasEntre45")] TipoVacuna tipoVacuna)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoVacuna);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoVacuna);
        }

        // GET: TipoVacunas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVacuna = await _context.TipoVacunas.FindAsync(id);
            if (tipoVacuna == null)
            {
                return NotFound();
            }
            return View(tipoVacuna);
        }

        // POST: TipoVacunas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoVacunaID,Descripcion,CantidadDosis,IntervaloAplicacionVacuna,DiasEntreDosis,DiasEntre23,DiasEntre34,DiasEntre45")] TipoVacuna tipoVacuna)
        {
            if (id != tipoVacuna.TipoVacunaID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoVacuna);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoVacunaExists(tipoVacuna.TipoVacunaID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tipoVacuna);
        }

        // GET: TipoVacunas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVacuna = await _context.TipoVacunas
                .FirstOrDefaultAsync(m => m.TipoVacunaID == id);
            if (tipoVacuna == null)
            {
                return NotFound();
            }

            return View(tipoVacuna);
        }

        // POST: TipoVacunas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoVacuna = await _context.TipoVacunas.FindAsync(id);
            if (tipoVacuna != null)
            {
                _context.TipoVacunas.Remove(tipoVacuna);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoVacunaExists(int id)
        {
            return _context.TipoVacunas.Any(e => e.TipoVacunaID == id);
        }
    }
}
