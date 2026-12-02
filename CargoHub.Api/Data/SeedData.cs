using CargoHub.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace CargoHub.Api.Data;


public static class SeedData
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        //Warehouses
        if (!await context.Warehouses.AnyAsync())
        {
            context.Warehouses.AddRange(
                new Warehouse
                {
                    Code = "VGH-AMB",
                    Name = "Jumbo DC Veghel Ambient",
                    Address = "De Amert 409",
                    City = "Veghel",
                    Zip_Code = "5462 GH",
                    Province = "Noord-Brabant",
                    Country = "Netherlands",
                    ContactName = "Ali Schellekens",
                    ContactPhone = "(032) 1819600",
                    ContactEmail = "vgh-amb@jumbo-logistiek.nl",
                    CreatedAt = new DateTime(2024, 6, 21, 22, 43, 23, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 6, 23, 4, 51, 45, DateTimeKind.Utc)
                }
            );

            await context.SaveChangesAsync();
        }

        //Inventory
        if (!await context.Inventories.AnyAsync())
        {
            context.Inventories.AddRange(
                new Inventory
                {
                    ItemId = 10,
                    LocationId = 9,
                    QuantityOnHand = 1000,
                    QuantityExpected = 100,
                    QuantityOrdered = 500,
                    QuantityAllocate = 100,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Inventory
                {
                    ItemId = 99,
                    LocationId = 9,
                    QuantityOnHand = 2000,
                    QuantityExpected = 100,
                    QuantityOrdered = 500,
                    QuantityAllocate = 100,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // Shipment
        if (!await context.Shipments.AnyAsync())
        {
            context.Shipments.AddRange(
                new Shipment
                {
                    
                    Reference = "SHP-000001",
                    OrderId = 1,
                    ShipmentDate = new DateTime(2025, 3, 5, 18, 51, 53, DateTimeKind.Utc),
                    ShipmentType = "Outgoing",
                    ShipmentStatus = "Transit",
                    CarrierName = "GLS",
                    ShippingMethod = "Standard",
                    PaymentType = "Automated",
                    CreatedAt = new DateTime(2025, 3, 5, 18, 51, 53, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 3, 6, 21, 12, 23, DateTimeKind.Utc)
                }
            );
    
            await context.SaveChangesAsync();
        }

        //Location
        if (!await context.Locations.AnyAsync())
        {
            context.Locations.AddRange(
                new Location
                {
                    WarehouseId = 1,
                    Code = "VGH-AMB-B12-R6-B7",
                    Name = "Zone B Aisle 12 Rack 6 Bin 7",
                    CreatedAt =  new DateTime(2024, 12, 8, 10, 37, 19, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 12, 30, 6, 59, 18, DateTimeKind.Utc)
                }
            );
    
            await context.SaveChangesAsync();
        }

        //Shipment_Item
        if (!await context.ShipmentItems.AnyAsync())
        {
            context.ShipmentItems.AddRange(
                new ShipmentItem
                {
                    ShipmentId = 1,
                    ItemId = 99,
                    Amount = 100
                }
            );
    
            await context.SaveChangesAsync();
        }

        // Client
        if (!await context.Clients.AnyAsync())
        {
            context.Clients.AddRange(
                new Client
                {
                    Name = "AH Barendrecht",
                    Address = "Kruispunt 1",
                    City = "Barendrecht",
                    ZipCode = "2991KK",
                    Province = "Zuid-Holland",
                    Country = "Netherlands",
                    ContactName = "Jan Pieter",
                    ContactPhone = "1111111112",
                    ContactEmail = "JanPieter@gmail.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Client
                {
                    Name = "Dirk Barendrecht",
                    Address = "Kruispunt 1",
                    City = "Barendrecht",
                    ZipCode = "2991KK",
                    Province = "Zuid-Holland",
                    Country = "Netherlands",
                    ContactName = "Jan Pieter",
                    ContactPhone = "1111111113",
                    ContactEmail = "JanPieter@gmail.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Client
                {
                    Name = "Jumbo Barendrecht",
                    Address = "Kruispunt 1",
                    City = "Barendrecht",
                    ZipCode = "2991KK",
                    Province = "Zuid-Holland",
                    Country = "Netherlands",
                    ContactName = "Jan Pieter",
                    ContactPhone = "1111111114",
                    ContactEmail = "JanPieter@gmail.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // Order
        if (!await context.Orders.AnyAsync())
        {
            context.Orders.AddRange(
                new Order
                {
                    ClientId = 1,
                    OrderDate = new DateTime(2025, 2, 19, 22, 56, 43, DateTimeKind.Utc),
                    RequestDate = new DateTime(2025, 2, 22, 11, 31, 51, DateTimeKind.Utc),
                    Reference = "ORD-000001",
                    CustomerPoNumber = "PO-984166",
                    OrderStatus = "Pending",
                    ShippingNotes = null,
                    WarehouseId = 1,
                    ShipToClientId = 2,
                    BillToClientId = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Order
                {
                    ClientId = 2,
                    OrderDate = new DateTime(2025, 2, 19, 22, 56, 43, DateTimeKind.Utc),
                    RequestDate = new DateTime(2025, 2, 22, 11, 31, 51, DateTimeKind.Utc),
                    Reference = "ORD-000002",
                    CustomerPoNumber = "PO-984166",
                    OrderStatus = "Pending",
                    ShippingNotes = null,
                    WarehouseId = 1,
                    ShipToClientId = 2,
                    BillToClientId = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // OrderItem
        if (!await context.OrderItems.AnyAsync())
        {
            context.OrderItems.AddRange(
                new OrderItem
                {
                    OrderId = 1,
                    ItemId = 82,
                    Amount = 24,
                    UnitPrice = 21.34m
                },
                new OrderItem
                {
                    OrderId = 2,
                    ItemId = 478,
                    Amount = 69,
                    UnitPrice = 10.4m
                }
            );

            await context.SaveChangesAsync();
        }

        // Supplier
        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                new Supplier
                {
                    Code = "SUP-000001",
                    Name = "FrieslandCampina Nederland B.V.",
                    Address = "Dinaweg 1",
                    City = "Amsterdam",
                    ZipCode = "3662LP",
                    Province = "Limburg",
                    Country = "Netherlands",
                    ContactName = "Gerda de Heer",
                    PhoneNumber = "1111111111",
                    Reference = "Campina",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Supplier
                {
                    Code = "SUP-000002",
                    Name = "FrieslandCampina Nederland B.V.",
                    Address = "Dinaweg 1",
                    City = "Amsterdam",
                    ZipCode = "3662LP",
                    Province = "Limburg",
                    Country = "Netherlands",
                    ContactName = "Gerda de Heer",
                    PhoneNumber = "1111111111",
                    Reference = "Campina",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Supplier
                {
                    Code = "SUP-000003",
                    Name = "FrieslandCampina Nederland B.V.",
                    Address = "Dinaweg 1",
                    City = "Amsterdam",
                    ZipCode = "3662LP",
                    Province = "Limburg",
                    Country = "Netherlands",
                    ContactName = "Gerda de Heer",
                    PhoneNumber = "1111111111",
                    Reference = "Campina",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // Item
        if (!await context.Items.AnyAsync())
        {
            context.Items.AddRange(
                new Item
                {
                    Id = 585,
                    Code = "ITM-000585",
                    Description = "Jumbo Klassiek Gehakt 1500 g",
                    Barcode = "6815724500002",
                    ModelNumber = "OH-14086",
                    CommodityCode = 1406129,
                    UnitWeight = 1.5,
                    ItemLineId = 12,
                    ItemGroupId = 1,
                    ItemTypeId = 1,
                    MinPurchaseQty = 1,
                    CaseSize = 6,
                    PackagingType = "Case",
                    OrderMultiple = 1,
                    SupplierId = 17,
                    SupplierSku = "SKU-2509522",
                    CreatedAt = new DateTime(2024, 4, 20, 23, 17, 54, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 5, 19, 10, 51, 7, DateTimeKind.Utc)
                }
            );

            await context.SaveChangesAsync();
        }

        // ItemLine
        if (!await context.ItemLines.AnyAsync())
        {
            context.ItemLines.AddRange(
                new ItemLine
                {
                    Id = 999,
                    Name = "Aardappelen, groente en fruit",
                    Description = "Jumbo assortment line: Aardappelen, groente en fruit",
                    CreatedAt = new DateTime(2025, 8, 1, 15, 30, 26, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 8, 23, 22, 38, 58, DateTimeKind.Utc)
                }
            );

            await context.SaveChangesAsync();
        }

        // ItemGroup
        if (!await context.ItemGroups.AnyAsync())
        {
            context.ItemGroups.AddRange(
                new ItemGroup
                {
                    Id = 999,
                    Name = "Vers",
                    Description = "Temperature/handling regime: Vers",
                    CreatedAt = new DateTime(2025, 8, 1, 15, 30, 26, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 8, 15, 20, 20, 03, DateTimeKind.Utc)
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
