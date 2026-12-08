using TravelAgency.Model;

namespace TravelAgency.BLL.Interfaces
{
    public interface IAttractionService
    {
        Task<List<Attraction>> GetAllAttractionsAsync();
        Task<Attraction?> GetAttractionByIdAsync(int id);
        Task<int> CreateAttractionAsync(string name);
        Task DeleteAttractionAsync(int id);
    }
}
