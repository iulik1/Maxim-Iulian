using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class ProduseController : Controller
    {
        private static List<Categorie> _categorii = new List<Categorie>
        {
            new Categorie { Id = 1, Nume = "Aperitive", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 2, Nume = "Feluri Principale", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 3, Nume = "Deserturi", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 4, Nume = "Bauturi", EsteActiva = true, Produse = new List<Produs>() },
        };

        private static List<Furnizor> _furnizori = new List<Furnizor>
        {
            new Furnizor { Id = 1, NumeFirma = "Furnizor Alpha SRL", CodFiscal = "RO11111111", Telefon = "0711111111", Email = "alpha@test.ro", Adresa = "Str. A, Nr. 1", EsteActiv = true },
            new Furnizor { Id = 2, NumeFirma = "Furnizor Beta SRL", CodFiscal = "RO22222222", Telefon = "0722222222", Email = "beta@test.ro", Adresa = "Str. B, Nr. 2", EsteActiv = true },
        };

        private static List<Produs> _produse = new List<Produs>
        {
            new Produs { Id = 1, Nume = "Salata de vinete", Pret = 18.00m, UnitateMasura = "portie", EsteDisponibil = true, CategorieId = 1, FurnizorId = 1, Categorie = _categorii[0], Furnizor = null },
            new Produs { Id = 2, Nume = "Ciorba de burta", Pret = 22.00m, UnitateMasura = "portie", EsteDisponibil = true, CategorieId = 2, FurnizorId = 1, Categorie = _categorii[1], Furnizor = null },
            new Produs { Id = 3, Nume = "Tiramisu", Pret = 25.00m, UnitateMasura = "portie", EsteDisponibil = true, CategorieId = 3, FurnizorId = 2, Categorie = _categorii[2], Furnizor = null },
        };

        // GET: Produse
        public IActionResult Index()
        {
            // Populam navigatia manual
            foreach (var p in _produse)
            {
                p.Categorie = _categorii.FirstOrDefault(c => c.Id == p.CategorieId);
                p.Furnizor = _furnizori.FirstOrDefault(f => f.Id == p.FurnizorId);
            }
            return View(_produse);
        }

        // GET: Produse/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var produs = _produse.FirstOrDefault(p => p.Id == id);
            if (produs == null) return NotFound();

            produs.Categorie = _categorii.FirstOrDefault(c => c.Id == produs.CategorieId);
            produs.Furnizor = _furnizori.FirstOrDefault(f => f.Id == produs.FurnizorId);

            return View(produs);
        }

        // GET: Produse/Create
        public IActionResult Create()
        {
            ViewBag.CategorieId = new SelectList(_categorii, "Id", "Nume");
            ViewBag.FurnizorId = new SelectList(_furnizori, "Id", "NumeFirma");
            return View();
        }

        // POST: Produse/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produs produs)
        {
            if (ModelState.IsValid)
            {
                produs.Id = _produse.Count > 0 ? _produse.Max(p => p.Id) + 1 : 1;
                produs.Categorie = _categorii.FirstOrDefault(c => c.Id == produs.CategorieId);
                produs.Furnizor = _furnizori.FirstOrDefault(f => f.Id == produs.FurnizorId);
                produs.DetaliiComenzi = new List<DetaliiComanda>();
                _produse.Add(produs);
                TempData["Success"] = "Produsul a fost adăugat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategorieId = new SelectList(_categorii, "Id", "Nume", produs.CategorieId);
            ViewBag.FurnizorId = new SelectList(_furnizori, "Id", "NumeFirma", produs.FurnizorId);
            return View(produs);
        }

        // GET: Produse/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var produs = _produse.FirstOrDefault(p => p.Id == id);
            if (produs == null) return NotFound();

            ViewBag.CategorieId = new SelectList(_categorii, "Id", "Nume", produs.CategorieId);
            ViewBag.FurnizorId = new SelectList(_furnizori, "Id", "NumeFirma", produs.FurnizorId);
            return View(produs);
        }

        // POST: Produse/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Produs produs)
        {
            if (id != produs.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = _produse.FirstOrDefault(p => p.Id == id);
                if (existing == null) return NotFound();

                existing.Nume = produs.Nume;
                existing.Descriere = produs.Descriere;
                existing.Pret = produs.Pret;
                existing.UnitateMasura = produs.UnitateMasura;
                existing.Gramaj = produs.Gramaj;
                existing.CalePoza = produs.CalePoza;
                existing.EsteDisponibil = produs.EsteDisponibil;
                existing.CategorieId = produs.CategorieId;
                existing.FurnizorId = produs.FurnizorId;
                existing.Categorie = _categorii.FirstOrDefault(c => c.Id == produs.CategorieId);
                existing.Furnizor = _furnizori.FirstOrDefault(f => f.Id == produs.FurnizorId);

                TempData["Success"] = "Produsul a fost actualizat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategorieId = new SelectList(_categorii, "Id", "Nume", produs.CategorieId);
            ViewBag.FurnizorId = new SelectList(_furnizori, "Id", "NumeFirma", produs.FurnizorId);
            return View(produs);
        }

        // GET: Produse/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var produs = _produse.FirstOrDefault(p => p.Id == id);
            if (produs == null) return NotFound();

            produs.Categorie = _categorii.FirstOrDefault(c => c.Id == produs.CategorieId);
            produs.Furnizor = _furnizori.FirstOrDefault(f => f.Id == produs.FurnizorId);

            return View(produs);
        }

        // POST: Produse/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var produs = _produse.FirstOrDefault(p => p.Id == id);
            if (produs != null)
            {
                _produse.Remove(produs);
                TempData["Success"] = "Produsul a fost sters cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}