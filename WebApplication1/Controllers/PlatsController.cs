using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PlatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Plats.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Plat plat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(plat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(plat);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var plat = await _context.Plats.FindAsync(id);
            if (plat == null) return NotFound();
            return View(plat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Plat plat)
        {
            if (id != plat.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(plat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Plats.Any(e => e.Id == plat.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(plat);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var plat = await _context.Plats.FirstOrDefaultAsync(p => p.Id == id);
            if (plat == null) return NotFound();
            return View(plat);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var plat = await _context.Plats.FirstOrDefaultAsync(p => p.Id == id);
            if (plat == null) return NotFound();
            return View(plat);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plat = await _context.Plats.FindAsync(id);
            if (plat != null)
            {
                _context.Plats.Remove(plat);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
