using DAL;
using Microsoft.EntityFrameworkCore;
using Services.DTO.Campsite;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Services;

public class CampsiteService:ICampsiteService {
    private readonly AppDbContext _dbContext;

    public CampsiteService(AppDbContext dbContext) =>
        _dbContext=dbContext;

    //Pobranie wszystkich kempingów
    public async Task<List<CampsiteDto>> GetAllAsync() {
        //pobranie z bd
        var campsites = await _dbContext.Campsites.ToListAsync();
        //projekcja (oba kroki można połączyć)
        return campsites.Select(x => x.ToDto()).ToList();
    }

    //Pobranie kempingu po ID
    public async Task<CampsiteDto?> GetByIdAsync(int id) {
        var campsite = await _dbContext.Campsites
            .FirstOrDefaultAsync(x => x.CampsiteId==id);
        return campsite?.ToDto();
    }

    //Dodanie nowego kempingu
    public async Task<int> CreateAsync(CreateCampsiteDto dto) {
        var campsite = dto.ToEntity();
        _dbContext.Campsites.Add(campsite);
        await _dbContext.SaveChangesAsync();
        //po zapisie EF Core uzupełnia CampsiteId wartością nadaną przez bazę
        return campsite.CampsiteId;
    }

    //Aktualizacja kempingu
    public async Task<bool> UpdateAsync(int id,UpdateCampsiteDto dto) {
        var campsite = await _dbContext.Campsites
            .FirstOrDefaultAsync(x => x.CampsiteId==id);
        if(campsite==null) return false;

        dto.UpdateEntity(campsite);
        //Update() nie jest potrzebne – encja jest śledzona (Change Tracking)
        await _dbContext.SaveChangesAsync();
        return true;
    }

    //Usunięcie kempingu
    public async Task<bool> DeleteAsync(int id) {
        var campsite = await _dbContext.Campsites
            .FirstOrDefaultAsync(x => x.CampsiteId==id);
        if(campsite==null) return false;

        //Nie usuwamy kempingu, jeśli ma przypisane domki
        //(w bazie relacja ma DeleteBehavior.Cascade, więc SQL Server usunąłby je razem z kempingiem)
        var hasCabins = await _dbContext.Cabins
            .AnyAsync(x => x.CampsiteId==id);
        if(hasCabins) return false;

        _dbContext.Campsites.Remove(campsite);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
