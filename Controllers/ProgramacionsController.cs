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
    public class ProgramacionsController : Controller
    {
        private readonly FinalContext _context;

        public ProgramacionsController(FinalContext context)
        {
            _context = context;
        }

        // GET: Programacions
        public async Task<IActionResult> Index()
        {
            var finalContext = _context.Programacions.Include(p => p.Instructor);
            return View(await finalContext.ToListAsync());
        }

        // GET: Programacions/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programacion = await _context.Programacions
                .Include(p => p.Instructor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programacion == null)
            {
                return NotFound();
            }

            return View(programacion);
        }

        // GET: Programacions/Create
        public IActionResult Create()
        {
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Id");
            return View();
        }

        // POST: Programacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Aula,Curso,Dia,HoraInicio,HoraFin,NombreFicha,Trimestre,InstructorId")] Programacion programacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(programacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Id", programacion.InstructorId);
            return View(programacion);
        }

        // GET: Programacions/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programacion = await _context.Programacions.FindAsync(id);
            if (programacion == null)
            {
                return NotFound();
            }
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Id", programacion.InstructorId);
            return View(programacion);
        }

        // POST: Programacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Aula,Curso,Dia,HoraInicio,HoraFin,NombreFicha,Trimestre,InstructorId")] Programacion programacion)
        {
            if (id != programacion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(programacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProgramacionExists(programacion.Id))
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
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Id", programacion.InstructorId);
            return View(programacion);
        }

        // GET: Programacions/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programacion = await _context.Programacions
                .Include(p => p.Instructor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programacion == null)
            {
                return NotFound();
            }

            return View(programacion);
        }

        // POST: Programacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var programacion = await _context.Programacions.FindAsync(id);
            if (programacion != null)
            {
                _context.Programacions.Remove(programacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProgramacionExists(long id)
        {
            return _context.Programacions.Any(e => e.Id == id);
        }
    }
}
