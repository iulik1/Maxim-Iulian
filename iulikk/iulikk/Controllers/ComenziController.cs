using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class ComenziController : Controller
    {
        private static List<Masa> _mese = new List<Masa>
        {
            new Masa { Id = 1, NumarMasa = 1, Capacitate = 4, Zona = "Interior", Status = "Libera", Comenzi = new List<Comanda>() },
            new Masa { Id = 2, NumarMasa = 2, Capacitate = 2, Zona = "Terasa", Status = "Libera", Comenzi = new List<Comanda>() },
            new Masa { Id = 3, NumarMasa = 3, Capacitate = 6, Zona = "VIP", Status = "Libera", Comenzi = new List<Comanda>() },
        };

        private static List<Angajat> _angajati = new List<Angajat>
        {
            new Angajat { Id = 1, Nume = "Popescu", Prenume = "Ion", CNP = "1234567890123", Functie = "Ospatar", Salariu = 3000m, Telefon = "0711111111", DataAngajarii = new DateTime(2020, 1, 15), Comenzi = new List<Comanda>() },
            new Angajat { Id = 2, Nume = "Ionescu", Prenume = "Maria", CNP = "2234567890123", Functie = "Ospatar", Salariu = 3000m, Telefon = "0722222222", DataAngajarii = new DateTime(2021, 3, 10), Comenzi = new List<Comanda>() },
        };

        private static List<Comanda> _comenzi = new List<Comanda>
        {
            new Comanda { Id = 1, NumarComanda = "CMD-2024-0001", DataComanda = DateTime.Now.AddHours(-2), Status = "Servita", ModPlata = "Cash", MasaId = 1, AngajatId = 1, DetaliiComenzi = new List<DetaliiComanda>() },
            new Comanda { Id = 2, NumarComanda = "CMD-2024-0002", DataComanda = DateTime.Now.AddMinutes(-45), Status = "InPregatire", ModPlata = "Card", MasaId = 2, AngajatId = 2, DetaliiComenzi = new List<DetaliiComanda>() },
            new Comanda { Id = 3, NumarComanda = "CMD-2024-0003", DataComanda = DateTime.Now.AddMinutes(-10), Status = "Plasata", ModPlata = "Cash", MasaId = 3, AngajatId = 1, DetaliiComenzi = new List<DetaliiComanda>() },
        };

        private void PopuleazaNavigatie(Comanda c)
        {
            c.Masa = _mese.FirstOrDefault(m => m.Id == c.MasaId);
            c.Angajat = _angajati.FirstOrDefault(a => a.Id == c.AngajatId);
        }

        // GET: Comenzi
        public IActionResult Index(string? status, DateTime? data)
        {
            var comenzi = _comenzi.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                comenzi = comenzi.Where(c => c.Status == status);

            if (data.HasValue)
                comenzi = comenzi.Where(c => c.DataComanda.Date == data.Value.Date);

            var lista = comenzi.OrderByDescending(c => c.DataComanda).ToList();
            foreach (var c in lista) PopuleazaNavigatie(c);

            ViewBag.StatusList = new SelectList(new[] { "Plasata", "InPregatire", "Servita", "Anulata" });
            ViewBag.StatusSelectat = status;
            ViewBag.DataSelectata = data?.ToString("yyyy-MM-dd");

            return View(lista);
        }

        // GET: Comenzi/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var comanda = _comenzi.FirstOrDefault(c => c.Id == id);
            if (comanda == null) return NotFound();

            PopuleazaNavigatie(comanda);
            ViewBag.Total = comanda.DetaliiComenzi.Sum(d => d.Cantitate * d.PretUnitar);

            return View(comanda);
        }

        // GET: Comenzi/Create
        public IActionResult Create()
        {
            ViewBag.MasaId = new SelectList(_mese.Where(m => m.Status == "Libera"), "Id", "NumarMasa");
            ViewBag.AngajatId = new SelectList(
                _angajati.Select(a => new { a.Id, NumeComplet = a.Nume + " " + a.Prenume }),
                "Id", "NumeComplet");
            return View();
        }

        // POST: Comenzi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Comanda comanda)
        {
            if (ModelState.IsValid)
            {
                comanda.Id = _comenzi.Count > 0 ? _comenzi.Max(c => c.Id) + 1 : 1;
                comanda.NumarComanda = $"CMD-{DateTime.Now.Year}-{comanda.Id:D4}";
                comanda.DataComanda = DateTime.Now;
                comanda.DetaliiComenzi = new List<DetaliiComanda>();

                // Schimbă statusul mesei în Ocupata
                var masa = _mese.FirstOrDefault(m => m.Id == comanda.MasaId);
                if (masa != null) masa.Status = "Ocupata";

                _comenzi.Add(comanda);
                TempData["Success"] = $"Comanda {comanda.NumarComanda} a fost plasată cu succes!";
                return RedirectToAction(nameof(Details), new { id = comanda.Id });
            }

            ViewBag.MasaId = new SelectList(_mese.Where(m => m.Status == "Libera"), "Id", "NumarMasa", comanda.MasaId);
            ViewBag.AngajatId = new SelectList(
                _angajati.Select(a => new { a.Id, NumeComplet = a.Nume + " " + a.Prenume }),
                "Id", "NumeComplet", comanda.AngajatId);
            return View(comanda);
        }

        // GET: Comenzi/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var comanda = _comenzi.FirstOrDefault(c => c.Id == id);
            if (comanda == null) return NotFound();

            ViewBag.MasaId = new SelectList(_mese, "Id", "NumarMasa", comanda.MasaId);
            ViewBag.AngajatId = new SelectList(
                _angajati.Select(a => new { a.Id, NumeComplet = a.Nume + " " + a.Prenume }),
                "Id", "NumeComplet", comanda.AngajatId);
            ViewBag.StatusList = new SelectList(new[] { "Plasata", "InPregatire", "Servita", "Anulata" }, comanda.Status);
            ViewBag.ModPlataList = new SelectList(new[] { "Cash", "Card", "Online" }, comanda.ModPlata);
            return View(comanda);
        }

        // POST: Comenzi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Comanda comanda)
        {
            if (id != comanda.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = _comenzi.FirstOrDefault(c => c.Id == id);
                if (existing == null) return NotFound();

                existing.MasaId = comanda.MasaId;
                existing.AngajatId = comanda.AngajatId;
                existing.Status = comanda.Status;
                existing.ModPlata = comanda.ModPlata;
                existing.Reducere = comanda.Reducere;
                existing.Observatii = comanda.Observatii;

                // Dacă comanda e servită sau anulată, eliberăm masa
                if (comanda.Status == "Servita" || comanda.Status == "Anulata")
                {
                    var masa = _mese.FirstOrDefault(m => m.Id == comanda.MasaId);
                    if (masa != null) masa.Status = "Libera";
                }

                TempData["Success"] = "Comanda a fost actualizată cu succes!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MasaId = new SelectList(_mese, "Id", "NumarMasa", comanda.MasaId);
            ViewBag.AngajatId = new SelectList(
                _angajati.Select(a => new { a.Id, NumeComplet = a.Nume + " " + a.Prenume }),
                "Id", "NumeComplet", comanda.AngajatId);
            ViewBag.StatusList = new SelectList(new[] { "Plasata", "InPregatire", "Servita", "Anulata" }, comanda.Status);
            ViewBag.ModPlataList = new SelectList(new[] { "Cash", "Card", "Online" }, comanda.ModPlata);
            return View(comanda);
        }

        // GET: Comenzi/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var comanda = _comenzi.FirstOrDefault(c => c.Id == id);
            if (comanda == null) return NotFound();

            PopuleazaNavigatie(comanda);
            return View(comanda);
        }

        // POST: Comenzi/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var comanda = _comenzi.FirstOrDefault(c => c.Id == id);
            if (comanda != null)
            {
                // Eliberează masa
                var masa = _mese.FirstOrDefault(m => m.Id == comanda.MasaId);
                if (masa != null) masa.Status = "Libera";

                _comenzi.Remove(comanda);
                TempData["Success"] = "Comanda a fost ștearsă cu succes!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}