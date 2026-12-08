using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL;

//Kontekst EF Core – zastępuje dotychczasowe listy w pamięci (List<Campsite>, List<Cabin>)
public class AppDbContext:DbContext {
    public DbSet<Campsite> Campsites { get; set; } = null!; //tabela Campsites
    public DbSet<Cabin> Cabins { get; set; } = null!;       //tabela Cabins

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        //UWAGA: w nazwie bazy zamień "ImieNazwisko" na własne imię i nazwisko (np. CampsiteSystemDbJanKowalski)
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=CampsiteSystemDbImieNazwisko;Trusted_Connection=True;TrustServerCertificate=True");
    }

    //Relacja Campsite (1) – Cabin (N) jest rozpoznawana przez EF Core z konwencji:
    //Campsite.Cabins + Cabin.Campsite + klucz obcy Cabin.CampsiteId (int, więc relacja wymagana,
    //domyślnie DeleteBehavior.Cascade). Dlatego OnModelCreating nie jest tu potrzebne.
}
