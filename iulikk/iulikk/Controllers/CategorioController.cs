using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class CategoriiController : Controller
    {
        private static List<Categorie> _categorii = new List<Categorie>
        {
            new Categorie { Id = 1, Nume = "Aperitive", Descriere = "Feluri de mancare pentru inceput", Icoana = "🥗", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 2, Nume = "Feluri Principale", Descriere = "Mancaruri principale", Icoana = "🍖", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 3, Nume = "Deserturi", Descriere = "Dulciuri si prajituri", Icoana = "🍰", EsteActiva = true, Produse = new List<Produs>() },
            new Categorie { Id = 4, Nume = "Bauturi", Descriere = "Bauturi racoritoare si alcoolice", Icoana = "🥤", EsteActiva = true, Produse = new List<Produs>() },
        };

        // GET: Categorii
        public IActionResult Index()
        {
            return View(_categorii);
        }

        // GET: Categorii/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var categorie = _categorii.FirstOrDefault(c => c.Id == id);
            if (categorie == null) return NotFound();

            return View(categorie);
        }

        // GET: Categorii/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categorii/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                categorie.Id = _categorii.Count > 0 ? _categorii.Max(c => c.Id) + 1 : 1;
                categorie.Produse = new List<Produs>();
                _categorii.Add(categorie);
                TempData["Success"] = "Categoria a fost adăugată cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(categorie);
        }

        // GET: Categorii/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var categorie = _categorii.FirstOrDefault(c => c.Id == id);
            if (categorie == null) return NotFound();

            return View(categorie);
        }

        // POST: Categorii/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categorie categorie)
        {
            if (id != categorie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = _categorii.FirstOrDefault(c => c.Id == id);
                if (existing == null) return NotFound();

                existing.Nume = categorie.Nume;
                existing.Descriere = categorie.Descriere;
                existing.Icoana = categorie.Icoana;
                existing.EsteActiva = categorie.EsteActiva;

                TempData["Success"] = "Categoria a fost actualizată cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(categorie);
        }

        // GET: Categorii/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var categorie = _categorii.FirstOrDefault(c => c.Id == id);
            if (categorie == null) return NotFound();

            return View(categorie);
        }

        // POST: Categorii/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var categorie = _categorii.FirstOrDefault(c => c.Id == id);
            if (categorie != null)
            {
                _categorii.Remove(categorie);
                TempData["Success"] = "Categoria a fost ștearsă cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}