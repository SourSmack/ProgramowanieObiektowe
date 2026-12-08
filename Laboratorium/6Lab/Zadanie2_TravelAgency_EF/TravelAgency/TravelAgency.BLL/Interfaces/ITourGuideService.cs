using TravelAgency.Model;

namespace TravelAgency.BLL.Interfaces
{
    public interface ITourGuideService
    {
        Task<List<TourGuide>> GetAllTourGuidesAsync();
        Task<TourGuide?> GetTourGuideByIdAsync(int id);
        Task<int> CreateTourGuideAsync(string firstName, string lastName);
        Task DeleteTourGuideAsync(int id);
    }
}
