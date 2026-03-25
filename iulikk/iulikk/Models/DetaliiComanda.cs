using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
    public class DetaliiComanda
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100)]
        public int Cantitate { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PretUnitar { get; set; }  // prețul la momentul comenzii

        [StringLength(200)]
        public string? MentiuniSpeciale { get; set; }  // nullable, ex: fara ceapa

        // FK către Comanda
        [Required]
        public int ComandaId { get; set; }
        public Comanda Comanda { get; set; }

        // FK către Produs
        [Required]
        public int ProdusId { get; set; }
        public Produs Produs { get; set; }
    }
}