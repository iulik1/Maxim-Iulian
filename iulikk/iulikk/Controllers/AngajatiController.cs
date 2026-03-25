using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class AngajatiController : Controller
    {
        private static List<Angajat> _angajati = new List<Angajat>
        {
            new Angajat { Id = 1, Nume = "Popescu", Prenume = "Ion", CNP = "1234567890123", Functie = "Manager", Salariu = 5000m, Telefon = "0711111111", Email = "ion.popescu@restaurant.ro", DataAngajarii = new DateTime(2020, 1, 15), Comenzi = new List<Comanda>() },
            new Angajat { Id = 2, Nume = "Ionescu", Prenume = "Maria", CNP = "2234567890123", Functie = "Ospatar", Salariu = 3000m, Telefon = "0722222222", Email = "maria.ionescu@restaurant.ro", DataAngajarii = new DateTime(2021, 3, 10), Comenzi = new List<Comanda>() },
            new Angajat { Id = 3, Nume = "Gheorghe", Prenume = "Andrei", CNP = "1334567890123", Functie = "Bucatar", Salariu = 4000m, Telefon = "0733333333", Email = null, DataAngajarii = new DateTime(2019, 6, 20), Comenzi = new List<Comanda>() },
            new Angajat { Id = 4, Nume = "Stan", Prenume = "Elena", CNP = "2434567890123", Functie = "Ospatar", Salariu = 3000m, Telefon = "0744444444", Email = "elena.stan@restaurant.ro", DataAngajarii = new DateTime(2022, 9, 5), Comenzi = new List<Comanda>() },
        };

        // GET: Angajati
        public IActionResult Index(string? functie)
        {
            var angajati = _angajati.AsQueryable();

            if (!string.IsNullOrEmpty(functie))
                angajati = angajati.Where(a => a.Functie == functie);

            ViewBag.Functii = _angajati.Select(a => a.Functie).Distinct().ToList();
            ViewBag.FunctieSelectata = functie;

            return View(angajati.ToList());
        }

        // GET: Angajati/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var angajat = _angajati.FirstOrDefault(a => a.Id == id);
            if (angajat == null) return NotFound();

            return View(angajat);
        }

        // GET: Angajati/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Angajati/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Angajat angajat)
        {
            if (ModelState.IsValid)
            {
                if (_angajati.Any(a => a.CNP == angajat.CNP))
                {
                    ModelState.AddModelError("CNP", "Acest CNP există deja în sistem!");
                    return View(angajat);
                }

                angajat.Id = _angajati.Count > 0 ? _angajati.Max(a => a.Id) + 1 : 1;
                angajat.Comenzi = new List<Comanda>();
                _angajati.Add(angajat);
                TempData["Success"] = "Angajatul a fost adăugat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(angajat);
        }

        // GET: Angajati/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var angajat = _angajati.FirstOrDefault(a => a.Id == id);
            if (angajat == null) return NotFound();

            return View(angajat);
        }

        // POST: Angajati/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Angajat angajat)
        {
            if (id != angajat.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (_angajati.Any(a => a.CNP == angajat.CNP && a.Id != id))
                {
                    ModelState.AddModelError("CNP", "Acest CNP există deja în sistem!");
                    return View(angajat);
                }

                var existing = _angajati.FirstOrDefault(a => a.Id == id);
                if (existing == null) return NotFound();

                existing.Nume = angajat.Nume;
                existing.Prenume = angajat.Prenume;
                existing.CNP = angajat.CNP;
                existing.Functie = angajat.Functie;
                existing.Salariu = angajat.Salariu;
                existing.Telefon = angajat.Telefon;
                existing.Email = angajat.Email;
                existing.DataAngajarii = angajat.DataAngajarii;

                TempData["Success"] = "Angajatul a fost actualizat cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(angajat);
        }

        // GET: Angajati/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var angajat = _angajati.FirstOrDefault(a => a.Id == id);
            if (angajat == null) return NotFound();

            return View(angajat);
        }

        // POST: Angajati/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var angajat = _angajati.FirstOrDefault(a => a.Id == id);
            if (angajat != null)
            {
                _angajati.Remove(angajat);
                TempData["Success"] = "Angajatul a fost șters cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}