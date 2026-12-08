using Microsoft.EntityFrameworkCore;
using TravelAgency.BLL.Interfaces;
using TravelAgency.DAL;
using TravelAgency.Model;

namespace TravelAgency.BLL.Services
{
    public class TourGuideService : ITourGuideService
    {
        private readonly TravelDbContext _context;

        public TourGuideService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<List<TourGuide>> GetAllTourGuidesAsync()
        {
            return await _context.TourGuides.AsNoTracking().ToListAsync();
        }

        public async Task<TourGuide?> GetTourGuideByIdAsync(int id)
        {
            return await _context.TourGuides.FindAsync(id);
        }

        public async Task<int> CreateTourGuideAsync(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Imię i nazwisko przewodnika są wymagane.");

            var guide = new TourGuide { FirstName = firstName, LastName = lastName };
            _context.TourGuides.Add(guide);
            await _context.SaveChangesAsync();
            return guide.TourGuideId;
        }

        public async Task DeleteTourGuideAsync(int id)
        {
            var guide = await _context.TourGuides.FindAsync(id)
                ?? throw new KeyNotFoundException("Nie znaleziono przewodnika.");

            // Relacja TourGuide -> Trip ma DeleteBehavior.Restrict – baza i tak odrzuciłaby
            // takie usunięcie, ale sprawdzamy wcześniej, żeby zwrócić czytelny komunikat
            bool hasTrips = await _context.Trips.AnyAsync(t => t.TourGuideId == id);
            if (hasTrips)
                throw new InvalidOperationException("Nie można usunąć przewodnika przypisanego do wycieczek.");

            _context.TourGuides.Remove(guide);
            await _context.SaveChangesAsync();
        }
    }
}
