namespace TravelAgency.Model
{
    // Atrakcja turystyczna – tabela Attractions. Z wycieczkami łączy ją relacja N:M (tabela TripAttractions).
    public class Attraction
    {
        public int AttractionId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
