using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppHr2.Models;

namespace WebAppHr2.Controllers
{
    public class AprendizsController : Controller
    {
        private readonly FinalContext _context;

        public AprendizsController(FinalContext context)
        {
            _context = context;
        }

        // GET: Aprendizs
        public async Task<IActionResult> Index()
        {
            var finalContext = _context.Aprendizs.Include(a => a.IdFichaNavigation).Include(a => a.IdUsuarioNavigation);
            return View(await finalContext.ToListAsync());
        }

        // GET: Aprendizs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aprendiz = await _context.Aprendizs
                .Include(a => a.IdFichaNavigation)
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAprendiz == id);
            if (aprendiz == null)
            {
                return NotFound();
            }

            return View(aprendiz);
        }

        // GET: Aprendizs/Create
        public IActionResult Create()
        {
            ViewData["IdFicha"] = new SelectList(_context.Fichas, "Id", "Id");
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario");
            return View();
        }

        // POST: Aprendizs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAprendiz,FichaFormacion,ProgramaFormacion,IdUsuario,IdFicha")] Aprendiz aprendiz)
        {
            if (ModelState.IsValid)
            {
                _context.Add(aprendiz);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdFicha"] = new SelectList(_context.Fichas, "Id", "Id", aprendiz.IdFicha);
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", aprendiz.IdUsuario);
            return View(aprendiz);
        }

        // GET: Aprendizs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aprendiz = await _context.Aprendizs.FindAsync(id);
            if (aprendiz == null)
            {
                return NotFound();
            }
            ViewData["IdFicha"] = new SelectList(_context.Fichas, "Id", "Id", aprendiz.IdFicha);
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", aprendiz.IdUsuario);
            return View(aprendiz);
        }

        // POST: Aprendizs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAprendiz,FichaFormacion,ProgramaFormacion,IdUsuario,IdFicha")] Aprendiz aprendiz)
        {
            if (id != aprendiz.IdAprendiz)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aprendiz);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AprendizExists(aprendiz.IdAprendiz))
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
            ViewData["IdFicha"] = new SelectList(_context.Fichas, "Id", "Id", aprendiz.IdFicha);
            ViewData["IdUsuario"] = new SelectList(_context.Usuarios, "IdUsuario", "IdUsuario", aprendiz.IdUsuario);
            return View(aprendiz);
        }

        // GET: Aprendizs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aprendiz = await _context.Aprendizs
                .Include(a => a.IdFichaNavigation)
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAprendiz == id);
            if (aprendiz == null)
            {
                return NotFound();
            }

            return View(aprendiz);
        }

        // POST: Aprendizs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aprendiz = await _context.Aprendizs.FindAsync(id);
            if (aprendiz != null)
            {
                _context.Aprendizs.Remove(aprendiz);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AprendizExists(int id)
        {
            return _context.Aprendizs.Any(e => e.IdAprendiz == id);
        }
    }
}
