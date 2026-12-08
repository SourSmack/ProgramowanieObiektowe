using Model;
using Services.DTO.Campsite;

namespace Services.Mapping;

//Mapowanie encja Campsite <-> DTO (metody rozszerzające)
public static class CampsiteMapping {
    //encja -> DTO zwracane do UI
    public static CampsiteDto ToDto(this Campsite campsite) => new() {
        CampsiteId=campsite.CampsiteId,
        Name=campsite.Name
    };

    //DTO -> nowa encja (ID nada baza danych)
    public static Campsite ToEntity(this CreateCampsiteDto dto) => new() {
        Name=dto.Name
    };

    //aktualizacja istniejącej (śledzonej) encji danymi z DTO
    public static void UpdateEntity(this UpdateCampsiteDto dto,Campsite campsite) {
        campsite.Name=dto.Name;
    }
}
