using TravelAgency.Model;

namespace TravelAgency.BLL.Interfaces
{
    public interface IOfficeService
    {
        Task<List<Office>> GetAllOfficesAsync();
        Task<Office?> GetOfficeByIdAsync(int id);
        Task<int> CreateOfficeAsync(string name);
        Task UpdateOfficeAsync(int id, string name);
        Task DeleteOfficeAsync(int id);
    }
}
