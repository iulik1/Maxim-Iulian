using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class FurnizoriController : Controller
    {
        private static List<Furnizor> _furnizori = new List<Furnizor>
        {
            new Furnizor { Id = 1, NumeFirma = "Furnizor Alpha SRL", CodFiscal = "RO11111111", Telefon = "0711111111", Email = "alpha@test.ro", Adresa = "Str. A, Nr. 1", EsteActiv = true, Produse = new List<Produs>() },
            new Furnizor { Id = 2, NumeFirma = "Furnizor Beta SRL", CodFiscal = "RO22222222", Telefon = "0722222222", Email = "beta@test.ro", Adresa = "Str. B, Nr. 2", EsteActiv = true, Produse = new List<Produs>() },
            new Furnizor { Id = 3, NumeFirma = "Furnizor Gamma SRL", CodFiscal = "RO33333333", Telefon = "0733333333", Email = "gamma@test.ro", Adresa = "Str. C, Nr. 3", EsteActiv = false, Produse = new List<Produs>() },
        };

        // GET: Furnizori
        public IActionResult Index()
        {
            return View(_furnizori);
        }

        // GET: Furnizori/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var furnizor = _furnizori.FirstOrDefault(f => f.Id == id);
            if (furnizor == null) return NotFound();

            return View(furnizor);
        }

        // GET: Furnizori/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Furnizori/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Furnizor furnizor)
        {
            if (ModelState.IsValid)
            {
                // Verificare unicitate CodFiscal
                if (_furnizori.Any(f => f.CodFiscal == furnizor.CodFiscal))
                {
                    ModelState.AddModelError("CodFiscal", "Acest cod fiscal există deja!");
                    return View(furnizor);
                }
                // Verificare unicitate Email
                if (_furnizori.Any(f => f.Email == furnizor.Email))
                {
                    ModelState.AddModelError("Email", "Acest email există deja!");
                    return View(furnizor);
                }

                furnizor.Id = _furnizori.Count > 0 ? _furnizori.Max(f => f.Id) + 1 : 1;
                furnizor.Produse = new List<Produs>();
                _furnizori.Add(furnizor);
                TempData["Success"] = "Furnizorul a fost adăugat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(furnizor);
        }

        // GET: Furnizori/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var furnizor = _furnizori.FirstOrDefault(f => f.Id == id);
            if (furnizor == null) return NotFound();

            return View(furnizor);
        }

        // POST: Furnizori/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Furnizor furnizor)
        {
            if (id != furnizor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Verificare unicitate CodFiscal (exclude current)
                if (_furnizori.Any(f => f.CodFiscal == furnizor.CodFiscal && f.Id != id))
                {
                    ModelState.AddModelError("CodFiscal", "Acest cod fiscal există deja!");
                    return View(furnizor);
                }
                if (_furnizori.Any(f => f.Email == furnizor.Email && f.Id != id))
                {
                    ModelState.AddModelError("Email", "Acest email există deja!");
                    return View(furnizor);
                }

                var existing = _furnizori.FirstOrDefault(f => f.Id == id);
                if (existing == null) return NotFound();

                existing.NumeFirma = furnizor.NumeFirma;
                existing.CodFiscal = furnizor.CodFiscal;
                existing.Telefon = furnizor.Telefon;
                existing.Email = furnizor.Email;
                existing.Adresa = furnizor.Adresa;
                existing.EsteActiv = furnizor.EsteActiv;

                TempData["Success"] = "Furnizorul a fost actualizat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(furnizor);
        }

        // GET: Furnizori/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var furnizor = _furnizori.FirstOrDefault(f => f.Id == id);
            if (furnizor == null) return NotFound();

            return View(furnizor);
        }

        // POST: Furnizori/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var furnizor = _furnizori.FirstOrDefault(f => f.Id == id);
            if (furnizor != null)
            {
                _furnizori.Remove(furnizor);
                TempData["Success"] = "Furnizorul a fost șters cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}