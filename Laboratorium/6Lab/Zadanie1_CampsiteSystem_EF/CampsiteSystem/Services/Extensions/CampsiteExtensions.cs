using Model;

namespace Services.Extensions;

//Metoda rozszerzająca IEnumerable<Campsite> – używana w wersji z listami w pamięci.
//Po przejściu na EF Core serwisy korzystają z FirstOrDefaultAsync (zapytanie SQL z WHERE),
//bo wywołanie GetById na DbSet pobrałoby z bazy całą tabelę i filtrowało ją w pamięci.
public static class CampsiteExtensions {
    public static Campsite? GetById(this IEnumerable<Campsite> campsites,int id) =>
        campsites.FirstOrDefault(x => x.CampsiteId==id);
}
