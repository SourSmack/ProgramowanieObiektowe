using Microsoft.EntityFrameworkCore;
using TravelAgency.Model;

namespace TravelAgency.DAL
{
    // Kontekst EF Core. Struktura bazy powstaje z klas modelu (Code First) przez migracje:
    //   Add-Migration Initial -Project TravelAgency.DAL -OutputDir Migrations
    //   Update-Database -Project TravelAgency.DAL
    public class TravelDbContext : DbContext
    {
        public DbSet<Office> Offices { get; set; } = null!;
        public DbSet<Trip> Trips { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<TourGuide> TourGuides { get; set; } = null!;
        public DbSet<Attraction> Attractions { get; set; } = null!;

        // Konstruktor bezparametrowy – używają go narzędzia migracji (Add-Migration, Update-Database)
        public TravelDbContext()
        {
        }

        // Konstruktor z opcjami – wybiera go kontener DI (AddDbContext)
        public TravelDbContext(DbContextOptions<TravelDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // UWAGA: w nazwie bazy zamień "ImieNazwisko" na własne imię i nazwisko
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=TravelAgencyDbImieNazwisko;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Office (1) – Trip (N): usunięcie biura usuwa jego wycieczki
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Office)
                .WithMany(o => o.Trips)
                .HasForeignKey(t => t.OfficeId)
                .OnDelete(DeleteBehavior.Cascade);

            // TourGuide (1) – Trip (N): nie można usunąć przewodnika, który prowadzi wycieczki
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.TourGuide)
                .WithMany()
                .HasForeignKey(t => t.TourGuideId)
                .OnDelete(DeleteBehavior.Restrict);

            // Trip (N) – Customer (M): tabela łącząca TripCustomers
            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Customers)
                .WithMany()
                .UsingEntity(j => j.ToTable("TripCustomers"));

            // Trip (N) – Attraction (M): tabela łącząca TripAttractions
            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Attractions)
                .WithMany()
                .UsingEntity(j => j.ToTable("TripAttractions"));
        }
    }
}
