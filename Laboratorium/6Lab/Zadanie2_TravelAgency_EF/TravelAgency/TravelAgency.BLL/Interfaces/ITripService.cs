using TravelAgency.Model;

namespace TravelAgency.BLL.Interfaces
{
    public interface ITripService
    {
        Task<List<Trip>> GetAllTripsAsync();
        Task<Trip?> GetTripByIdAsync(int id);
        Task<int> CreateTripAsync(string name, int officeId, int tourGuideId);

        // true – przypisano; false – klient/atrakcja była już przypisana do tej wycieczki
        Task<bool> AssignCustomerToTripAsync(int tripId, int customerId);
        Task<bool> AssignAttractionToTripAsync(int tripId, int attractionId);

        Task DeleteTripAsync(int id);
    }
}
