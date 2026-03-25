using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantApp.Models
{
    public class Produs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele produsului este obligatoriu")]
        [StringLength(150)]
        public string Nume { get; set; }

        [StringLength(500)]
        public string? Descriere { get; set; }  // nullable

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 10000)]
        public decimal Pret { get; set; }

        [Required]
        [StringLength(20)]
        public string UnitateMasura { get; set; }  // ex: portie, gram, litru

        [Required]
        public bool EsteDisponibil { get; set; } = true;  // default

        [StringLength(200)]
        public string? CalePoza { get; set; }  // nullable

        [Column(TypeName = "decimal(10,3)")]
        public decimal? Gramaj { get; set; }

        // FK către Categorie
        [Required]
        public int CategorieId { get; set; }
        public Categorie Categorie { get; set; }

        // FK către Furnizor
        [Required]
        public int FurnizorId { get; set; }
        public Furnizor Furnizor { get; set; }

        // Relație 1-N cu DetaliiComanda
        public ICollection<DetaliiComanda> DetaliiComenzi { get; set; } = new List<DetaliiComanda>();
    }
}