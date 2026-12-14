using Hygrotherm.DTO.Entities;
using Hygrotherm.Model.Ham3d.GeoSpatial;
using Hygrotherm.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.Tests.DAL;

public class DataManagerTests
{
    [Fact]
    public async Task Seed_LoadsBuildingsWithRooms()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 0);
        await using var _ = provider;

        var buildings = await manager.ListBuildingsAsync();
        Assert.Equal(3, buildings.Count);
        Assert.Equal(15, buildings.Sum(b => b.RoomCount));
    }

    [Fact]
    public async Task Scan_StoresMeasurementsAndUpdatesLastReading()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 0);
        await using var _ = provider;

        var scans = await manager.ScanAsync(1, 4);
        var scan = Assert.Single(scans!);
        Assert.Equal(4 * 4 * 3, scan.PointCount);   // pokój 4×4 m, krok 1 m, 3 wysokości
        Assert.Equal("Sypialnia północna", scan.RoomName);

        var room = await manager.FetchRoomAsync(1, 4);
        Assert.NotNull(room!.LastTemperatureC);
        Assert.Equal(scan.PointCount, room.LatestScan!.Measurements.Count);
        Assert.Equal(scan.Measurements.Average(m => m.TemperatureC), room.LastTemperatureC!.Value, 6);
    }

    [Fact]
    public async Task AddAndRemove_BuildingAndRoom()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 0);
        await using var _ = provider;

        var building = await manager.AddBuildingAsync(new Building { Name = "Nowy", Address = "ul. Testowa 1", Location = new GeoLocation(1, 2) });
        Assert.True(building.Id > 3);

        var room = await manager.AddRoomAsync(building.Id, new Room { Name = "Pokój", Bounds = BoundingBox3D.FromSize(3, 3, 2.5) });
        Assert.NotNull(room);
        Assert.Null(await manager.AddRoomAsync(9999, new Room { Name = "X" }));

        await manager.ScanAsync(building.Id, room!.Id);
        Assert.True(await manager.RemoveRoomAsync(building.Id, room.Id));
        Assert.Empty((await manager.FetchBuildingAsync(building.Id))!.Rooms);

        Assert.True(await manager.RemoveBuildingAsync(building.Id));
        Assert.Null(await manager.FetchBuildingAsync(building.Id));
        Assert.False(await manager.RemoveBuildingAsync(building.Id));
    }
}
