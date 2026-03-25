using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele categoriei este obligatoriu")]
        [StringLength(100, MinimumLength = 2)]
        public string Nume { get; set; }

        [StringLength(500)]
        public string? Descriere { get; set; }  // nullable

        [Required]
        public bool EsteActiva { get; set; } = true;  // default value

        [StringLength(50)]
        public string? Icoana { get; set; }  // nullable

        // Relație 1-N cu Produs
        public ICollection<Produs> Produse { get; set; } = new List<Produs>();
    }
}