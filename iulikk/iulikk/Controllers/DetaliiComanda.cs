using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class DetaliiComandaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DetaliiComandaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DetaliiComanda
        public async Task<IActionResult> Index(int? comandaId)
        {
            var detalii = _context.DetaliiComenzi
                .Include(d => d.Comanda)
                .Include(d => d.Produs)
                .AsQueryable();

            if (comandaId.HasValue)
                detalii = detalii.Where(d => d.ComandaId == comandaId);

            ViewBag.ComandaId = comandaId;
            return View(await detalii.ToListAsync());
        }

        // GET: DetaliiComanda/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var detaliu = await _context.DetaliiComenzi
                .Include(d => d.Comanda)
                    .ThenInclude(c => c.Masa)
                .Include(d => d.Produs)
                    .ThenInclude(p => p.Categorie)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (detaliu == null) return NotFound();
            return View(detaliu);
        }

        // GET: DetaliiComanda/Create?comandaId=5
        public IActionResult Create(int? comandaId)
        {
            ViewBag.ComandaId = new SelectList(_context.Comenzi, "Id", "NumarComanda", comandaId);
            ViewBag.ProdusId = new SelectList(
                _context.Produse.Where(p => p.EsteDisponibil)
                    .Select(p => new { p.Id, NumePret = p.Nume + " (" + p.Pret + " lei)" }),
                "Id", "NumePret");

            // Trimite prețurile produselor ca JSON pentru auto-completare
            ViewBag.PreturiProduse = System.Text.Json.JsonSerializer.Serialize(
                _context.Produse.ToDictionary(p => p.Id, p => p.Pret));

            return View(new DetaliiComanda { ComandaId = comandaId ?? 0 });
        }

        // POST: DetaliiComanda/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DetaliiComanda detaliu)
        {
            if (ModelState.IsValid)
            {
                // Verificare dacă produsul există deja în comandă
                if (_context.DetaliiComenzi.Any(d => d.ComandaId == detaliu.ComandaId && d.ProdusId == detaliu.ProdusId))
                {
                    ModelState.AddModelError("ProdusId", "Acest produs există deja în comandă! Editați cantitatea.");
                    goto ReturnView;
                }

                // Setează prețul unitar automat din produse
                var produs = await _context.Produse.FindAsync(detaliu.ProdusId);
                if (produs != null) detaliu.PretUnitar = produs.Pret;

                _context.Add(detaliu);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produsul a fost adăugat în comandă!";
                return RedirectToAction("Details", "Comenzi", new { id = detaliu.ComandaId });
            }

        ReturnView:
            ViewBag.ComandaId = new SelectList(_context.Comenzi, "Id", "NumarComanda", detaliu.ComandaId);
            ViewBag.ProdusId = new SelectList(
                _context.Produse.Where(p => p.EsteDisponibil)
                    .Select(p => new { p.Id, NumePret = p.Nume + " (" + p.Pret + " lei)" }),
                "Id", "NumePret", detaliu.ProdusId);
            ViewBag.PreturiProduse = System.Text.Json.JsonSerializer.Serialize(
                _context.Produse.ToDictionary(p => p.Id, p => p.Pret));
            return View(detaliu);
        }

        // GET: DetaliiComanda/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var detaliu = await _context.DetaliiComenzi.FindAsync(id);
            if (detaliu == null) return NotFound();

            ViewBag.ComandaId = new SelectList(_context.Comenzi, "Id", "NumarComanda", detaliu.ComandaId);
            ViewBag.ProdusId = new SelectList(
                _context.Produse.Select(p => new { p.Id, NumePret = p.Nume + " (" + p.Pret + " lei)" }),
                "Id", "NumePret", detaliu.ProdusId);
            return View(detaliu);
        }

        // POST: DetaliiComanda/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DetaliiComanda detaliu)
        {
            if (id != detaliu.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detaliu);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Detaliul comenzii a fost actualizat!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DetaliiComenzi.Any(e => e.Id == detaliu.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction("Details", "Comenzi", new { id = detaliu.ComandaId });
            }

            ViewBag.ComandaId = new SelectList(_context.Comenzi, "Id", "NumarComanda", detaliu.ComandaId);
            ViewBag.ProdusId = new SelectList(
                _context.Produse.Select(p => new { p.Id, NumePret = p.Nume + " (" + p.Pret + " lei)" }),
                "Id", "NumePret", detaliu.ProdusId);
            return View(detaliu);
        }

        // GET: DetaliiComanda/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var detaliu = await _context.DetaliiComenzi
                .Include(d => d.Comanda)
                .Include(d => d.Produs)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (detaliu == null) return NotFound();
            return View(detaliu);
        }

        // POST: DetaliiComanda/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detaliu = await _context.DetaliiComenzi.FindAsync(id);
            int? comandaId = detaliu?.ComandaId;

            if (detaliu != null)
            {
                _context.DetaliiComenzi.Remove(detaliu);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produsul a fost eliminat din comandă!";
            }
            return RedirectToAction("Details", "Comenzi", new { id = comandaId });
        }
    }
}