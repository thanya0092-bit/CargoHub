using System.Text.Json;
using CargoHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoHub.Api.Data;

// Serialize: convert a C# object to JSON
// Deserialize: convert JSON to a C# object
public static class JsonSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        // map snake_case JSON names to C# properties
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static async Task SeedAllAsync(AppDbContext db)
    {
        SeedLogger.Log("=== Start JSON import ===");

        await SeedAsync<Client>(db, "client.json");
        await SeedAsync<Supplier>(db, "supplier.json");
        await SeedAsync<Warehouse>(db, "warehouse.json");
        await SeedAsync<ItemLine>(db, "item_line.json");
        await SeedAsync<ItemGroup>(db, "item_group.json");
        //await SeedAsync<ItemType>(db, "item_type.json");
        var locationReplacements = await SeedLocationsAsync(db, "location.json");
        await SeedAsync<Item>(db, "item.json");
        await SeedInventoryAsync(db, "inventory.json", locationReplacements);
        await SeedAsync<Order>(db, "order.json");
        //await SeedAsync<Transfer>(db, "transfer.json");
        await SeedAsync<OrderItem>(db, "order_item.json");
        await SeedAsync<Shipment>(db, "shipment.json");
        //await SeedAsync<TransferItem>(db, "transfer_item.json");y
        await SeedAsync<ShipmentItem>(db, "shipment_item.json");


        SeedLogger.Log("=== End JSON import ===");
    }

    // imports records with ids and skips ids that already exist
    private static async Task SeedAsync<T>(AppDbContext db, string fileName)
        where T : class, IEntity
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "Data", "Json", fileName
        );

        if (!File.Exists(path))
        {
            SeedLogger.Log($"{fileName}: file not found ({path}), skipped.");
            return;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            // deserialize
            // all data in JSON
            var records = await JsonSerializer.DeserializeAsync<List<T>>(
                stream, JsonOptions
            ) ?? new List<T>();
            
            // remove duplicate ids
            records = records.DistinctBy(r => r.Id).ToList();

            var existingIds = (await db.Set<T>()
                .Select(e => e.Id)
                .ToListAsync())
                .ToHashSet();

            var newRecords = records
                .Where(r => !existingIds.Contains(r.Id))
                .ToList();

            var alreadyPresentInDb = records.Count - newRecords.Count;

            if (newRecords.Count == 0)
            {
                SeedLogger.Log($"{fileName}: nothing to do, all {records.Count} rows already exist.");
                return;
            }

            db.Set<T>().AddRange(newRecords); // readying for insert

            await db.SaveChangesAsync();
            await ResetSequenceAsync<T>(db);

            SeedLogger.Log($"{fileName}: {newRecords.Count} added, {alreadyPresentInDb} already present, 0 errors.");
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();

            SeedLogger.Log($"{fileName}: ERROR - {ex.GetBaseException().Message}");
        }
    }

    private static async Task<Dictionary<int, int>> SeedLocationsAsync(AppDbContext db, string fileName)
    {
        var replacedBy = new Dictionary<int, int>();

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Json", fileName);
        if (!File.Exists(path))
        {
            SeedLogger.Log($"{fileName}: file not found ({path}), skipped.");
            return replacedBy;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            var records = await JsonSerializer.DeserializeAsync<List<Location>>(stream, JsonOptions)
                        ?? new List<Location>();

            records = records.DistinctBy(r => r.Id).ToList();

            var kept = new List<Location>();
            foreach (var group in records.GroupBy(l => l.Code))
            {
                var ordered = group.OrderBy(l => l.Id).ToList();
                var keep = ordered.First();
                kept.Add(keep);

                foreach (var dropped in ordered.Skip(1))
                {
                    replacedBy[dropped.Id] = keep.Id;
                }
            }
            records = kept;

            if (replacedBy.Count > 0)
            {
                var pairs = string.Join(", ", replacedBy.Select(p => $"{p.Key} to {p.Value}"));
                SeedLogger.Log($"{fileName}: {replacedBy.Count} duplicate codes merged ({pairs}).");
            }

            var existingIds = (await db.Locations.Select(e => e.Id).ToListAsync()).ToHashSet();
            var newRecords = records.Where(r => !existingIds.Contains(r.Id)).ToList();
            var alreadyPresentInDb = records.Count - newRecords.Count;

            if (newRecords.Count == 0)
            {
                SeedLogger.Log($"{fileName}: nothing to do, all {records.Count} rows already exist.");
                return replacedBy;
            }

            db.Locations.AddRange(newRecords);
            await db.SaveChangesAsync();
            await ResetSequenceAsync<Location>(db);

            SeedLogger.Log($"{fileName}: {newRecords.Count} added, {alreadyPresentInDb} already present, 0 errors.");
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();
            SeedLogger.Log($"{fileName}: ERROR - {ex.GetBaseException().Message}");
        }

        return replacedBy;
    }







    // imports records without ids, but only if the table is empty
    private static async Task SeedInventoryAsync(AppDbContext db, string fileName, Dictionary<int, int> replacedLocationIds)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Json", fileName);
        if (!File.Exists(path))
        {
            SeedLogger.Log($"{fileName}: file not found ({path}), skipped.");
            return;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            var records = await JsonSerializer.DeserializeAsync<List<Inventory>>(stream, JsonOptions) ?? new List<Inventory>();
            var changed = 0;
            foreach (var row in records)
            {
                if (replacedLocationIds.TryGetValue(row.LocationId, out var newId))
                {
                    row.LocationId = newId;
                    changed++;
                }
            }
            SeedLogger.Log($"{fileName}: {changed} rows moved to merged locations.");
            var existing = (await db.Inventories
                .Select(i => new { i.ItemId, i.LocationId })
                .ToListAsync())
                .ToHashSet();
            var newRecords = records
                .Where(r => !existing.Contains(new { r.ItemId, r.LocationId }))
                .ToList();
            if (newRecords.Count == 0) { SeedLogger.Log($"{fileName}: nothing to do, all {records.Count} rows already exist."); return; }
            db.Set<Inventory>().AddRange(newRecords);
            await db.SaveChangesAsync();
            SeedLogger.Log($"{fileName}: {newRecords.Count} added, {records.Count - newRecords.Count} already present, 0 errors.");
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();
            SeedLogger.Log($"{fileName}: ERROR - {ex.GetBaseException().Message}");
        }
    }

    // new records via the API get the highest id in the table + 1
    private static async Task ResetSequenceAsync<T>(AppDbContext db)
        where T : class
    {
        var table = db.Model.FindEntityType(typeof(T))!.GetTableName();

        var sql = $"SELECT setval(pg_get_serial_sequence('\"{table}\"', 'Id'), (SELECT COALESCE(MAX(\"Id\"), 1) FROM \"{table}\"));";

        await db.Database.ExecuteSqlRawAsync(sql);
    }
}