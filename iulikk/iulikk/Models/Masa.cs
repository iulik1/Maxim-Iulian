using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RestaurantApp.Models
{
    public class Masa
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 999)]
        public int NumarMasa { get; set; }  // unique

        [Required]
        [Range(1, 20)]
        public int Capacitate { get; set; }

        [Required]
        [StringLength(50)]
        public string Zona { get; set; }  // ex: terasa, interior, vip

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Libera";  // default: Libera, Ocupata, Rezervata

        [StringLength(200)]
        public string? Observatii { get; set; }  // nullable

        // Relație 1-N cu Comanda
        public ICollection<Comanda> Comenzi { get; set; } = new List<Comanda>();
    }
}