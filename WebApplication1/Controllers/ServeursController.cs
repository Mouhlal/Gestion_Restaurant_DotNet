using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ServeursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServeursController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Serveurs.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Serveur serveur)
        {
            if (ModelState.IsValid)
            {
                _context.Add(serveur);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(serveur);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var serveur = await _context.Serveurs.FindAsync(id);
            if (serveur == null) return NotFound();
            return View(serveur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Serveur serveur)
        {
            if (id != serveur.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serveur);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Serveurs.Any(e => e.Id == serveur.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(serveur);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var serveur = await _context.Serveurs.FirstOrDefaultAsync(s => s.Id == id);
            if (serveur == null) return NotFound();
            return View(serveur);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var serveur = await _context.Serveurs.FirstOrDefaultAsync(s => s.Id == id);
            if (serveur == null) return NotFound();
            return View(serveur);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serveur = await _context.Serveurs.FindAsync(id);
            if (serveur != null)
            {
                _context.Serveurs.Remove(serveur);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
