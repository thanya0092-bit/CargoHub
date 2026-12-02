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
                    CreatedAt = new DateTime(2024, 12, 8, 10, 37, 19, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 12, 30, 6, 59, 18, DateTimeKind.Utc)
                },
                new Location
                {
                    WarehouseId = 1,
                    Code = "VGH-AMB-B12-R6-B8",
                    Name = "Zone B Aisle 12 Rack 6 Bin 8",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Location
                {
                    WarehouseId = 1,
                    Code = "VGH-AMB-B12-R6-B9",
                    Name = "Zone B Aisle 12 Rack 6 Bin 9",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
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

        // Item types
        if (!await context.ItemTypes.AnyAsync())
        {
            context.ItemTypes.AddRange(
                new ItemType
                {
                    Name = "Electronics",
                    Description = "Electronic devices and gadgets",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ItemType
                {
                    Name = "Furniture",
                    Description = "Home and office furniture",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ItemType
                {
                    Name = "Clothing",
                    Description = "Apparel and garments",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // Transfers
        if (!await context.Transfers.AnyAsync())
        {
            context.Transfers.AddRange(
                new Transfer
                {
                    Reference = "TRF-000001",
                    FromLocationId = 1,
                    ToLocationId = 2,
                    TransferStatus = "Scheduled",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Transfer
                {
                    Reference = "TRF-000002",
                    FromLocationId = 2,
                    ToLocationId = 3,
                    TransferStatus = "Processed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Transfer
                {
                    Reference = "TRF-000003",
                    FromLocationId = 3,
                    ToLocationId = 1,
                    TransferStatus = "Scheduled",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();
        }

        // Transfer items
        if (!await context.TransferItems.AnyAsync())
        {
            context.TransferItems.AddRange(
                new TransferItem { TransferId = 1, ItemId = 190, Amount = 67 },
                new TransferItem { TransferId = 1, ItemId = 529, Amount = 58 },
                new TransferItem { TransferId = 2, ItemId = 10, Amount = 50 },
                new TransferItem { TransferId = 3, ItemId = 20, Amount = 12 }
            );

            await context.SaveChangesAsync();
        }
    }
}
