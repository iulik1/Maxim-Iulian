using Microsoft.EntityFrameworkCore;
using RestaurantApp.Models;

namespace RestaurantApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Categorie> Categorii { get; set; }
        public DbSet<Furnizor> Furnizori { get; set; }
        public DbSet<Produs> Produse { get; set; }
        public DbSet<Masa> Mese { get; set; }
        public DbSet<Angajat> Angajati { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<DetaliiComanda> DetaliiComenzi { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== UNIQUE CONSTRAINTS =====
            modelBuilder.Entity<Furnizor>()
                .HasIndex(f => f.CodFiscal).IsUnique();

            modelBuilder.Entity<Furnizor>()
                .HasIndex(f => f.Email).IsUnique();

            modelBuilder.Entity<Angajat>()
                .HasIndex(a => a.CNP).IsUnique();

            modelBuilder.Entity<Masa>()
                .HasIndex(m => m.NumarMasa).IsUnique();

            modelBuilder.Entity<Comanda>()
                .HasIndex(c => c.NumarComanda).IsUnique();

            // ===== COMPOSITE UNIQUE CONSTRAINTS =====
            // Un produs nu poate apărea de două ori în aceeași comandă
            modelBuilder.Entity<DetaliiComanda>()
                .HasIndex(d => new { d.ComandaId, d.ProdusId }).IsUnique();

            // Un angajat nu poate fi din aceeași funcție și zonă (exemplu compus)
            modelBuilder.Entity<Masa>()
                .HasIndex(m => new { m.NumarMasa, m.Zona }).IsUnique();

            // ===== INDEXES =====
            modelBuilder.Entity<Comanda>()
                .HasIndex(c => c.Status);  // index pe status

            modelBuilder.Entity<Comanda>()
                .HasIndex(c => c.DataComanda);  // index pe data

            // ===== RELAȚII 1-N =====
            // Categorie → Produse
            modelBuilder.Entity<Produs>()
                .HasOne(p => p.Categorie)
                .WithMany(c => c.Produse)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);

            // Furnizor → Produse
            modelBuilder.Entity<Produs>()
                .HasOne(p => p.Furnizor)
                .WithMany(f => f.Produse)
                .HasForeignKey(p => p.FurnizorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Masa → Comenzi
            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.Masa)
                .WithMany(m => m.Comenzi)
                .HasForeignKey(c => c.MasaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Angajat → Comenzi
            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.Angajat)
                .WithMany(a => a.Comenzi)
                .HasForeignKey(c => c.AngajatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comanda → DetaliiComanda
            modelBuilder.Entity<DetaliiComanda>()
                .HasOne(d => d.Comanda)
                .WithMany(c => c.DetaliiComenzi)
                .HasForeignKey(d => d.ComandaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Produs → DetaliiComanda
            modelBuilder.Entity<DetaliiComanda>()
                .HasOne(d => d.Produs)
                .WithMany(p => p.DetaliiComenzi)
                .HasForeignKey(d => d.ProdusId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}