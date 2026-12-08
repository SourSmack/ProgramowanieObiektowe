using Microsoft.EntityFrameworkCore;
using TravelAgency.BLL.Interfaces;
using TravelAgency.DAL;
using TravelAgency.Model;

namespace TravelAgency.BLL.Services
{
    public class OfficeService : IOfficeService
    {
        private readonly TravelDbContext _context;

        public OfficeService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<List<Office>> GetAllOfficesAsync()
        {
            // AsNoTracking – dane tylko do odczytu, EF nie musi śledzić zmian
            return await _context.Offices
                .AsNoTracking()
                .Include(o => o.Trips)
                .ToListAsync();
        }

        public async Task<Office?> GetOfficeByIdAsync(int id)
        {
            return await _context.Offices
                .AsNoTracking()
                .Include(o => o.Trips)
                .FirstOrDefaultAsync(o => o.OfficeId == id);
        }

        public async Task<int> CreateOfficeAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa biura nie może być pusta.");

            var office = new Office { Name = name };
            _context.Offices.Add(office);
            await _context.SaveChangesAsync();

            // Po zapisie EF Core uzupełnia OfficeId wartością nadaną przez bazę
            return office.OfficeId;
        }

        public async Task UpdateOfficeAsync(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa biura nie może być pusta.");

            var office = await _context.Offices.FirstOrDefaultAsync(o => o.OfficeId == id)
                ?? throw new KeyNotFoundException("Nie znaleziono biura.");

            office.Name = name;
            // Update() nie jest potrzebne – encja jest śledzona (Change Tracking),
            // SaveChangesAsync() sam wygeneruje UPDATE tylko dla zmienionej kolumny
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOfficeAsync(int id)
        {
            var office = await _context.Offices.FirstOrDefaultAsync(o => o.OfficeId == id)
                ?? throw new KeyNotFoundException("Nie znaleziono biura.");

            // Relacja Office -> Trip ma DeleteBehavior.Cascade: baza usunie też wycieczki biura
            _context.Offices.Remove(office);
            await _context.SaveChangesAsync();
        }
    }
}
