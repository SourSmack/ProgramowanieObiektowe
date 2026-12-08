using Model;

namespace Services.Extensions;

//Metoda rozszerzająca IEnumerable<Cabin> – używana w wersji z listami w pamięci.
//Po przejściu na EF Core serwisy korzystają z FirstOrDefaultAsync (zapytanie SQL z WHERE).
public static class CabinExtensions {
    public static Cabin? GetById(this IEnumerable<Cabin> cabins,int id) =>
        cabins.FirstOrDefault(x => x.CabinId==id);
}
