namespace Model;

//Kemping – po przejściu na EF Core klasa odpowiada tabeli Campsites
public class Campsite {
    public int CampsiteId { get; set; }                  //klucz główny (konwencja: <Nazwa>Id)
    public string Name { get; set; } = string.Empty;
    public ICollection<Cabin> Cabins { get; set; } = []; //strona "1" relacji 1:N
}
