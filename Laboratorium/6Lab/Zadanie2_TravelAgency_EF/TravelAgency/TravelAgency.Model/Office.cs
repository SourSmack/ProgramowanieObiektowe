namespace TravelAgency.Model
{
    // Biuro podróży – tabela Offices. Jedno biuro organizuje wiele wycieczek (1:N).
    public class Office
    {
        public int OfficeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
