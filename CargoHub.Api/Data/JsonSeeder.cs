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
        await SeedAsync<Location>(db, "location.json");
        await SeedAsync<Item>(db, "item.json");
        await SeedWithoutIdAsync<Inventory>(db, "inventory.json");
        await SeedAsync<Order>(db, "order.json");
        //await SeedAsync<Transfer>(db, "transfer.json");
        await SeedAsync<OrderItem>(db, "order_item.json");
        await SeedAsync<Shipment>(db, "shipment.json");
        //await SeedAsync<TransferItem>(db, "transfer_item.json");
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

    // imports records without ids, but only if the table is empty
    private static async Task SeedWithoutIdAsync<T>(AppDbContext db, string fileName)
        where T : class
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Json", fileName);
        if (!File.Exists(path))
        {
            SeedLogger.Log($"{fileName}: file not found ({path}), skipped.");
            return;
        }

        try
        {
            if (await db.Set<T>().AnyAsync())
            {
                SeedLogger.Log($"{fileName}: nothing to do, table already contains data (file has no ids).");
                return;
            }

            await using var stream = File.OpenRead(path);
            var records = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions) ?? new List<T>();

            db.Set<T>().AddRange(records);
            await db.SaveChangesAsync();

            SeedLogger.Log($"{fileName}: {records.Count} added (table was empty), 0 errors.");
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