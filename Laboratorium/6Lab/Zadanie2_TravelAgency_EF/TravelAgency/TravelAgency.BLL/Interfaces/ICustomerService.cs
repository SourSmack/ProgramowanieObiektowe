using TravelAgency.Model;

namespace TravelAgency.BLL.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task<int> CreateCustomerAsync(string firstName, string lastName);
        Task DeleteCustomerAsync(int id);
    }
}
