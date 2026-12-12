using Hygrotherm.DTO.Attributes;

namespace Hygrotherm.DTO.Dto;

/// <summary>Lekki opis budynku do list. Bez pomiarów i bez obliczeń.</summary>
public record BuildingSummaryDto(
    [property: DisplayColumn("Id", Order = 0)] int Id,
    [property: DisplayColumn("Nazwa", Order = 1)] string Name,
    [property: DisplayColumn("Adres", Order = 2)] string Address,
    [property: DisplayColumn("Pokoje", Order = 3)] int RoomCount);
