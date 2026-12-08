namespace TravelAgency.Model
{
    // Klient – tabela Customers. Z wycieczkami łączy go relacja N:M (tabela TripCustomers).
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
