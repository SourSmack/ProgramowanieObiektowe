using Microsoft.EntityFrameworkCore;
using TravelAgency.BLL.Interfaces;
using TravelAgency.DAL;
using TravelAgency.Model;

namespace TravelAgency.BLL.Services
{
    public class TripService : ITripService
    {
        private readonly TravelDbContext _context;

        public TripService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trip>> GetAllTripsAsync()
        {
            return await _context.Trips
                .AsNoTracking()
                .Include(t => t.Office)
                .Include(t => t.TourGuide)
                .Include(t => t.Customers)
                .Include(t => t.Attractions)
                .AsSplitQuery() // dwie kolekcje w Include – osobne zapytania zamiast jednego wielkiego JOIN-a
                .ToListAsync();
        }

        public async Task<Trip?> GetTripByIdAsync(int id)
        {
            return await _context.Trips
                .AsNoTracking()
                .Include(t => t.Office)
                .Include(t => t.TourGuide)
                .Include(t => t.Customers)
                .Include(t => t.Attractions)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.TripId == id);
        }

        public async Task<int> CreateTripAsync(string name, int officeId, int tourGuideId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa wycieczki nie może być pusta.");

            if (!await _context.Offices.AnyAsync(o => o.OfficeId == officeId))
                throw new KeyNotFoundException("Wybrane biuro podróży nie istnieje.");

            if (!await _context.TourGuides.AnyAsync(g => g.TourGuideId == tourGuideId))
                throw new KeyNotFoundException("Wybrany przewodnik nie istnieje.");

            var trip = new Trip
            {
                Name = name,
                OfficeId = officeId,
                TourGuideId = tourGuideId
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();
            return trip.TripId;
        }

        public async Task<bool> AssignCustomerToTripAsync(int tripId, int customerId)
        {
            // Encja musi być śledzona (bez AsNoTracking), żeby EF zapisał nowy wiersz w TripCustomers
            var trip = await _context.Trips
                .Include(t => t.Customers)
                .FirstOrDefaultAsync(t => t.TripId == tripId)
                ?? throw new KeyNotFoundException("Nie znaleziono wycieczki.");

            var customer = await _context.Customers.FindAsync(customerId)
                ?? throw new KeyNotFoundException("Nie znaleziono klienta.");

            if (trip.Customers.Any(c => c.CustomerId == customerId))
                return false;

            trip.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignAttractionToTripAsync(int tripId, int attractionId)
        {
            var trip = await _context.Trips
                .Include(t => t.Attractions)
                .FirstOrDefaultAsync(t => t.TripId == tripId)
                ?? throw new KeyNotFoundException("Nie znaleziono wycieczki.");

            var attraction = await _context.Attractions.FindAsync(attractionId)
                ?? throw new KeyNotFoundException("Nie znaleziono atrakcji.");

            if (trip.Attractions.Any(a => a.AttractionId == attractionId))
                return false;

            trip.Attractions.Add(attraction);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteTripAsync(int id)
        {
            var trip = await _context.Trips.FindAsync(id)
                ?? throw new KeyNotFoundException("Nie znaleziono wycieczki.");

            // Powiązania w TripCustomers i TripAttractions baza usunie kaskadowo
            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();
        }
    }
}
