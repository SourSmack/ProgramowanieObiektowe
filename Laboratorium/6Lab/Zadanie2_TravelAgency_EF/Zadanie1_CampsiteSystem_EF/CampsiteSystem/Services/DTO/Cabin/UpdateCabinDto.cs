namespace Services.DTO.Cabin;

//Dane wejściowe do aktualizacji domku
public class UpdateCabinDto {
    public int Number { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public int CampsiteId { get; set; }
}
