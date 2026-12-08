using Microsoft.EntityFrameworkCore;
using TravelAgency.BLL.Interfaces;
using TravelAgency.DAL;
using TravelAgency.Model;

namespace TravelAgency.BLL.Services
{
    public class AttractionService : IAttractionService
    {
        private readonly TravelDbContext _context;

        public AttractionService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<List<Attraction>> GetAllAttractionsAsync()
        {
            return await _context.Attractions.AsNoTracking().ToListAsync();
        }

        public async Task<Attraction?> GetAttractionByIdAsync(int id)
        {
            return await _context.Attractions.FindAsync(id);
        }

        public async Task<int> CreateAttractionAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa atrakcji nie może być pusta.");

            var attraction = new Attraction { Name = name };
            _context.Attractions.Add(attraction);
            await _context.SaveChangesAsync();
            return attraction.AttractionId;
        }

        public async Task DeleteAttractionAsync(int id)
        {
            var attraction = await _context.Attractions.FindAsync(id)
                ?? throw new KeyNotFoundException("Nie znaleziono atrakcji.");

            // Wiersze w tabeli łączącej TripAttractions baza usunie kaskadowo
            _context.Attractions.Remove(attraction);
            await _context.SaveChangesAsync();
        }
    }
}
