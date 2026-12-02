using CargoHub.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace CargoHub.Api.Data;


public static class SeedData
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // warehouses
        var warehouse1 = new Warehouse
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
                };
        // Inventories
        var inventory1 = new Inventory
                {
                    ItemId = 10,
                    LocationId = 9,
                    QuantityOnHand = 1000,
                    QuantityExpected = 100,
                    QuantityOrdered = 500,
                    QuantityAllocate = 100,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
        var inventory2 = new Inventory
                {
                    ItemId = 99,
                    LocationId = 9,
                    QuantityOnHand = 2000,
                    QuantityExpected = 100,
                    QuantityOrdered = 500,
                    QuantityAllocate = 100,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
        // Locations
        var Location1 = new Location
                {
                    Warehouse = warehouse1,
                    Code = "LOC-000001",
                    Name = "Location 1",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

        //Clients
        var Client1 = new Client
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
                };
        var Client2 = new Client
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
                };
        var Client3 = new Client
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
                };
        // Orders
        var Order1 = new Order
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
                };
        var Order2 = new Order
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
                };
        // Shipments
        var shipment1 = new Shipment
                {
                    Reference = "SHIP-000001",
                    Order = Order1,
                    ShipmentDate = DateTime.UtcNow,
                    ShipmentType = "Standard",
                    ShipmentStatus = "Pending",
                    CarrierName = "DHL",
                    ShippingMethod = "Ground",
                    PaymentType = "Prepaid",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
        // Shipment Items
        var ShipmentItem1 = new ShipmentItem
                {
                    ShipmentId = 1,
                    ItemId = 99,
                    Amount = 100
                };
        // Order Items
        var OrderItem1 = new OrderItem
                {
                    OrderId = 1,
                    ItemId = 82,
                    Amount = 24,
                    UnitPrice = 21.34m
                };
        var OrderItem2 = new OrderItem
                {
                    OrderId = 2,
                    ItemId = 478,
                    Amount = 69,
                    UnitPrice = 10.4m
                };
        // Suppliers
        var Supplier1 = new Supplier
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
                };
        var Supplier2 = new Supplier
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
                };
        var Supplier3 = new Supplier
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
                };

        //Warehouses
        if (!await context.Warehouses.AnyAsync())
        {
            context.Warehouses.AddRange(
                warehouse1
            );

            await context.SaveChangesAsync();
        }

        //Inventory
        if (!await context.Inventories.AnyAsync())
        {
            context.Inventories.AddRange(
                inventory1,
                inventory2
            );

            await context.SaveChangesAsync();
        }

        // Shipment
        if (!await context.Shipments.AnyAsync())
        {
            context.Shipments.AddRange(
                shipment1
            );
    
            await context.SaveChangesAsync();
        }

        //Location
        if (!await context.Locations.AnyAsync())
        {
            context.Locations.AddRange(
                Location1
            );
    
            await context.SaveChangesAsync();
        }

        //Shipment_Item
        if (!await context.ShipmentItems.AnyAsync())
        {
            context.ShipmentItems.AddRange(
                ShipmentItem1
            );
    
            await context.SaveChangesAsync();
        }

        // Client
        if (!await context.Clients.AnyAsync())
        {
            context.Clients.AddRange(
                Client1,
                Client2,
                Client3
            );

            await context.SaveChangesAsync();
        }

        // Order
        if (!await context.Orders.AnyAsync())
        {
            context.Orders.AddRange(
                Order1,
                Order2
            );

            await context.SaveChangesAsync();
        }

        // OrderItem
        if (!await context.OrderItems.AnyAsync())
        {
            context.OrderItems.AddRange(
                OrderItem1,
                OrderItem2
            );

            await context.SaveChangesAsync();
        }

        // Supplier
        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                Supplier1,
                Supplier2,
                Supplier3
            );

            await context.SaveChangesAsync();
        }
    }
}
