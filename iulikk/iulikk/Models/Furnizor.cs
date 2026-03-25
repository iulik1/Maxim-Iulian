using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Models
{
    public class Furnizor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele firmei este obligatoriu")]
        [StringLength(150)]
        public string NumeFirma { get; set; }

        [Required]
        [StringLength(13)]
        public string CodFiscal { get; set; }  // unique

        [Required]
        [Phone]
        [StringLength(20)]
        public string Telefon { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }  // unique

        [Required]
        [StringLength(200)]
        public string Adresa { get; set; }

        public bool EsteActiv { get; set; } = true;  // default

        // Relație 1-N cu Produs
        public ICollection<Produs> Produse { get; set; } = new List<Produs>();
    }
}