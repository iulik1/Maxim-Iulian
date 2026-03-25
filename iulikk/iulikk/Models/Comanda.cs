using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
    public class Comanda
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string NumarComanda { get; set; }  // unique, ex: CMD-2024-001

        [Required]
        public DateTime DataComanda { get; set; } = DateTime.Now;  // default

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Plasata";  // Plasata, InPregatire, Servita, Anulata

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Reducere { get; set; }  // nullable

        [Required]
        [StringLength(30)]
        public string ModPlata { get; set; }  // Cash, Card, Online

        [StringLength(300)]
        public string? Observatii { get; set; }  // nullable

        // FK către Masa
        [Required]
        public int MasaId { get; set; }
        public Masa Masa { get; set; }

        // FK către Angajat (ospătar)
        [Required]
        public int AngajatId { get; set; }
        public Angajat Angajat { get; set; }

        // Relație 1-N cu DetaliiComanda
        public ICollection<DetaliiComanda> DetaliiComenzi { get; set; } = new List<DetaliiComanda>();
    }
}