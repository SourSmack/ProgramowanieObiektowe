using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO.Cabin;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Services;

public class CabinService:ICabinService {
    private readonly AppDbContext _dbContext;

    public CabinService(AppDbContext dbContext) =>
        _dbContext=dbContext;

    //Pobranie wszystkich domków
    public async Task<List<CabinDto>> GetAllAsync() {
        var cabins = await _dbContext.Cabins
            .Include(x => x.Campsite) //pobranie także info o kempingu
            .ToListAsync();
        return cabins.Select(x => x.ToDto()).ToList();
    }

    //Pobranie domku po ID
    public async Task<CabinDto?> GetByIdAsync(int id) {
        var cabin = await _dbContext.Cabins
            .Include(x => x.Campsite)
            .FirstOrDefaultAsync(x => x.CabinId==id);
        return cabin?.ToDto();
    }

    //Dodanie nowego domku
    public async Task<int> CreateAsync(CreateCabinDto dto) {
        var campsite = await _dbContext.Campsites
            .FirstOrDefaultAsync(x => x.CampsiteId==dto.CampsiteId);
        if(campsite==null) return 0;

        var cabin = dto.ToEntity(campsite);
        _dbContext.Cabins.Add(cabin);
        await _dbContext.SaveChangesAsync();
        //ID nadaje baza – ręczne Max()+1 nie jest już potrzebne
        return cabin.CabinId;
    }

    //Aktualizacja domku
    public async Task<bool> UpdateAsync(int id,UpdateCabinDto dto) {
        var cabin = await _dbContext.Cabins
            .FirstOrDefaultAsync(x => x.CabinId==id);
        if(cabin==null) return false;

        var campsite = await _dbContext.Campsites
            .FirstOrDefaultAsync(x => x.CampsiteId==dto.CampsiteId);
        if(campsite==null) return false;

        dto.UpdateEntity(cabin,campsite);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    //Usunięcie domku
    public async Task<bool> DeleteAsync(int id) {
        var cabin = await _dbContext.Cabins
            .FirstOrDefaultAsync(x => x.CabinId==id);
        if(cabin==null) return false;

        _dbContext.Cabins.Remove(cabin);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
