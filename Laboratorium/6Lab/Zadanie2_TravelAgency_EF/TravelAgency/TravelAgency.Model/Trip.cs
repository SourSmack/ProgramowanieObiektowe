namespace TravelAgency.Model
{
    // Wycieczka – tabela Trips.
    public class Trip
    {
        public int TripId { get; set; }
        public string Name { get; set; } = string.Empty;

        // N:1 – biuro organizujące wycieczkę (klucz obcy + nawigacja)
        public int OfficeId { get; set; }
        public Office Office { get; set; } = null!;

        // N:1 – przewodnik prowadzący wycieczkę
        public int TourGuideId { get; set; }
        public TourGuide TourGuide { get; set; } = null!;

        // N:M – uczestnicy i atrakcje (tabele łączące tworzy EF Core)
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
    }
}
