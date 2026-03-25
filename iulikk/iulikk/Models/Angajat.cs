using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RestaurantApp.Models
{
    public class Angajat
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nume { get; set; }

        [Required]
        [StringLength(100)]
        public string Prenume { get; set; }

        [Required]
        [StringLength(13)]
        public string CNP { get; set; }  // unique

        [Required]
        [StringLength(50)]
        public string Functie { get; set; }  // ex: ospatar, bucatar, manager

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Salariu { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string Telefon { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }  // nullable

        [Required]
        public DateTime DataAngajarii { get; set; } = DateTime.Now;  // default

        // Relație 1-N cu Comanda
        public ICollection<Comanda> Comenzi { get; set; } = new List<Comanda>();
    }
}