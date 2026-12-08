using Microsoft.EntityFrameworkCore;
using TravelAgency.BLL.Interfaces;
using TravelAgency.DAL;
using TravelAgency.Model;

namespace TravelAgency.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly TravelDbContext _context;

        public CustomerService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.AsNoTracking().ToListAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<int> CreateCustomerAsync(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Imię i nazwisko klienta są wymagane.");

            var customer = new Customer { FirstName = firstName, LastName = lastName };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer.CustomerId;
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id)
                ?? throw new KeyNotFoundException("Nie znaleziono klienta.");

            // Wiersze w tabeli łączącej TripCustomers baza usunie kaskadowo
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
