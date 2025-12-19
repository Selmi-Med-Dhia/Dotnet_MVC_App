using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Text.Json;

namespace MyFirstApp.Models
{
    // ApplicationdbContext hérite maintenant de IdentityDbContext<ApplicationUser>
    // Cela ajoute automatiquement les tables : AspNetUsers, AspNetRoles, AspNetUserRoles, etc.
    public class ApplicationdbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationdbContext(DbContextOptions<ApplicationdbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie>? movies { get; set; }
        public DbSet<Genre> genres { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<MembershipType> membershipTypes { get; set; }
        public DbSet<AuditLog> auditLogs { get; set; }
        public DbSet<Produit> produits { get; set; }
        public DbSet<PanierParUser> paniersParUser { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Genres
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Comedy" },
                new Genre { Id = 3, Name = "Drama" },
                new Genre { Id = 4, Name = "Horror" },
                new Genre { Id = 5, Name = "Romance" },
                new Genre { Id = 6, Name = "Thriller" },
                new Genre { Id = 7, Name = "Sci-Fi" },
                new Genre { Id = 8, Name = "Fantasy" },
                new Genre { Id = 9, Name = "Adventure" },
                new Genre { Id = 10, Name = "Animation" }
            );

            // Seed Data depuis le fichier JSON
            string movJson = System.IO.File.ReadAllText("Movies.json");
            List<Movie>? movies = JsonSerializer.Deserialize<List<Movie>>(movJson);

            // Seed to Movie
            if (movies != null)
            {
                foreach (Movie c in movies)
                {
                    modelBuilder.Entity<Movie>().HasData(c);
                }
            }
        }
    }
}