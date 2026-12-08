namespace Services.DTO.Cabin;

//Dane wejściowe do utworzenia domku
public class CreateCabinDto {
    public int Number { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public int CampsiteId { get; set; }
}
