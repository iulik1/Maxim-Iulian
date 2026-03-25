using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.ComenziAzi = 5;
            ViewBag.MeseLibere = 8;
            ViewBag.ProduseActive = 24;
            ViewBag.TotalAngajati = 12;

            ViewBag.ComenziRecente = new List<Comanda>
            {
                new Comanda { NumarComanda = "CMD-2024-0001", Status = "Servita", DataComanda = DateTime.Now.AddMinutes(-30), MasaId = 1, AngajatId = 1 },
                new Comanda { NumarComanda = "CMD-2024-0002", Status = "InPregatire", DataComanda = DateTime.Now.AddMinutes(-15), MasaId = 2, AngajatId = 2 },
                new Comanda { NumarComanda = "CMD-2024-0003", Status = "Plasata", DataComanda = DateTime.Now.AddMinutes(-5), MasaId = 3, AngajatId = 1 },
            };

            ViewBag.Mese = new List<Masa>
            {
                new Masa { NumarMasa = 1, Zona = "Interior", Capacitate = 4, Status = "Libera" },
                new Masa { NumarMasa = 2, Zona = "Terasa", Capacitate = 2, Status = "Ocupata" },
                new Masa { NumarMasa = 3, Zona = "VIP", Capacitate = 6, Status = "Rezervata" },
                new Masa { NumarMasa = 4, Zona = "Interior", Capacitate = 4, Status = "Libera" },
            };

            return View();
        }
    }
}