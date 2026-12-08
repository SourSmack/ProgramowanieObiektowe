namespace TravelAgency.Model
{
    // Przewodnik – tabela TourGuides. Jeden przewodnik może prowadzić wiele wycieczek (1:N).
    public class TourGuide
    {
        public int TourGuideId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
