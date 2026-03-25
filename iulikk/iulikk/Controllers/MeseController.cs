using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class MeseController : Controller
    {
        private static List<Masa> _mese = new List<Masa>
        {
            new Masa { Id = 1, NumarMasa = 1, Capacitate = 4, Zona = "Interior", Status = "Libera", Observatii = null, Comenzi = new List<Comanda>() },
            new Masa { Id = 2, NumarMasa = 2, Capacitate = 2, Zona = "Terasa", Status = "Ocupata", Observatii = null, Comenzi = new List<Comanda>() },
            new Masa { Id = 3, NumarMasa = 3, Capacitate = 6, Zona = "VIP", Status = "Rezervata", Observatii = "Rezervare pe numele Popescu", Comenzi = new List<Comanda>() },
            new Masa { Id = 4, NumarMasa = 4, Capacitate = 4, Zona = "Interior", Status = "Libera", Observatii = null, Comenzi = new List<Comanda>() },
            new Masa { Id = 5, NumarMasa = 5, Capacitate = 8, Zona = "Gradina", Status = "Libera", Observatii = null, Comenzi = new List<Comanda>() },
        };

        // GET: Mese
        public IActionResult Index()
        {
            return View(_mese);
        }

        // GET: Mese/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var masa = _mese.FirstOrDefault(m => m.Id == id);
            if (masa == null) return NotFound();

            return View(masa);
        }

        // GET: Mese/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mese/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Masa masa)
        {
            if (ModelState.IsValid)
            {
                if (_mese.Any(m => m.NumarMasa == masa.NumarMasa))
                {
                    ModelState.AddModelError("NumarMasa", "Numărul de masă există deja!");
                    return View(masa);
                }

                masa.Id = _mese.Count > 0 ? _mese.Max(m => m.Id) + 1 : 1;
                masa.Comenzi = new List<Comanda>();
                _mese.Add(masa);
                TempData["Success"] = "Masa a fost adăugată cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(masa);
        }

        // GET: Mese/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var masa = _mese.FirstOrDefault(m => m.Id == id);
            if (masa == null) return NotFound();

            return View(masa);
        }

        // POST: Mese/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Masa masa)
        {
            if (id != masa.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (_mese.Any(m => m.NumarMasa == masa.NumarMasa && m.Id != id))
                {
                    ModelState.AddModelError("NumarMasa", "Numărul de masă există deja!");
                    return View(masa);
                }

                var existing = _mese.FirstOrDefault(m => m.Id == id);
                if (existing == null) return NotFound();

                existing.NumarMasa = masa.NumarMasa;
                existing.Capacitate = masa.Capacitate;
                existing.Zona = masa.Zona;
                existing.Status = masa.Status;
                existing.Observatii = masa.Observatii;

                TempData["Success"] = "Masa a fost actualizată cu succes!";
                return RedirectToAction(nameof(Index));
            }
            return View(masa);
        }

        // GET: Mese/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var masa = _mese.FirstOrDefault(m => m.Id == id);
            if (masa == null) return NotFound();

            return View(masa);
        }

        // POST: Mese/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var masa = _mese.FirstOrDefault(m => m.Id == id);
            if (masa != null)
            {
                _mese.Remove(masa);
                TempData["Success"] = "Masa a fost ștearsă cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Mese/SchimbaStatus/5
        [HttpPost]
        public IActionResult SchimbaStatus(int id, string status)
        {
            var masa = _mese.FirstOrDefault(m => m.Id == id);
            if (masa != null)
            {
                masa.Status = status;
                TempData["Success"] = $"Statusul mesei a fost schimbat în '{status}'!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}