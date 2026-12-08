namespace Model;

//Domek – po przejściu na EF Core klasa odpowiada tabeli Cabins
public class Cabin {
    public int CabinId { get; set; }                  //klucz główny
    public int Number { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public int CampsiteId { get; set; }               //klucz obcy -> Campsites.CampsiteId
    public Campsite Campsite { get; set; } = null!;   //właściwość nawigacyjna (strona "N")
}
