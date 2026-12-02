using System.Text.Json;
using CargoHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoHub.Api.Data;

// Serializer: C#-object omzetten naar JSON
// Deserialize: JSON omzetten naar C#-object
public static class JsonSeeder
{
    private static readonly JsonSerializerOptions JsonOpties = new()
    {
        // JSON koppelen aan C#
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static async Task SeedAllAsync(AppDbContext db)
    {
        SeedLogger.Log("=== Start JSON-import ===");

        await SeedAsync<Client>(db, "client.json");
        await SeedAsync<Supplier>(db, "supplier.json");
        await SeedAsync<Warehouse>(db, "warehouse.json");
        await SeedAsync<ItemLine>(db, "item_line.json");
        await SeedAsync<ItemGroup>(db, "item_group.json");
        //await SeedAsync<ItemType>(db, "item_type.json");
        await SeedAsync<Location>(db, "location.json");
        await SeedAsync<Item>(db, "item.json");
        await SeedZonderIdAsync<Inventory>(db, "inventory.json");
        await SeedAsync<Order>(db, "order.json");
        //await SeedAsync<Transfer>(db, "transfer.json");
        await SeedAsync<OrderItem>(db, "order_item.json");
        await SeedAsync<Shipment>(db, "shipment.json");
        //await SeedAsync<TransferItem>(db, "transfer_item.json");
        await SeedAsync<ShipmentItem>(db, "shipment_item.json");


        SeedLogger.Log("=== Einde JSON-import ===");
    }

    private static async Task SeedAsync<T>(AppDbContext db, string bestandsnaam)
        where T : class, IEntity
    {
        var pad = Path.Combine(
            AppContext.BaseDirectory, "Data", "Json", bestandsnaam
        );

        if (!File.Exists(pad))
        {
            SeedLogger.Log($"{bestandsnaam}: bestand niet gevonden ({pad}), overgeslagen.");
            return;
        }

        try
        {
            await using var stream = File.OpenRead(pad);
            // omzetten
            var records = await JsonSerializer.DeserializeAsync<List<T>>(
                stream, JsonOpties
            ) ?? new List<T>();
            
            // dubbele id's vw
            records = records.DistinctBy(r => r.Id).ToList();

            var bestaandeIds = (await db.Set<T>()
                .Select(e => e.Id)
                .ToListAsync())
                .ToHashSet();

            var nieuw = records
                .Where(r => !bestaandeIds.Contains(r.Id))
                .ToList();

            var alAanwezig = records.Count - nieuw.Count;

            if (nieuw.Count == 0)
            {
                SeedLogger.Log($"{bestandsnaam}: niets gedaan, alle {records.Count} rijen staan er al.");
                return;
            }

            db.Set<T>().AddRange(nieuw);

            await db.SaveChangesAsync();
            await ZetSequenceGoedAsync<T>(db);

            SeedLogger.Log($"{bestandsnaam}: {nieuw.Count} toegevoegd, {alAanwezig} al aanwezig, 0 fouten.");
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();

            SeedLogger.Log($"{bestandsnaam}: FOUT - {ex.GetBaseException().Message}");
        }
    }

    private static async Task SeedZonderIdAsync<T>(AppDbContext db, string bestandsnaam)
        where T : class
    {
        var pad = Path.Combine(AppContext.BaseDirectory, "Data", "Json", bestandsnaam);
        if (!File.Exists(pad))
        {
            SeedLogger.Log($"{bestandsnaam}: bestand niet gevonden ({pad}), overgeslagen.");
            return;
        }

        try
        {
            if (await db.Set<T>().AnyAsync())
            {
                SeedLogger.Log($"{bestandsnaam}: niets gedaan, tabel bevat al data (bestand heeft geen id's).");
                return;
            }

            await using var stream = File.OpenRead(pad);
            var records = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOpties) ?? new List<T>();

            db.Set<T>().AddRange(records);
            await db.SaveChangesAsync();

            SeedLogger.Log($"{bestandsnaam}: {records.Count} toegevoegd (tabel was leeg), 0 fouten.");
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();
            SeedLogger.Log($"{bestandsnaam}: FOUT - {ex.GetBaseException().Message}");
        }
    }

    private static async Task ZetSequenceGoedAsync<T>(AppDbContext db)
        where T : class
    {
        var tabel = db.Model.FindEntityType(typeof(T))!.GetTableName();

        var sql = $"SELECT setval(pg_get_serial_sequence('\"{tabel}\"', 'Id'), (SELECT COALESCE(MAX(\"Id\"), 1) FROM \"{tabel}\"));";

        await db.Database.ExecuteSqlRawAsync(sql);
    }
}