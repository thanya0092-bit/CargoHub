using CargoHub.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace CargoHub.Api.Data;


public static class SeedData
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Items
        var item1 = new Item
        {
            Code = "ITM-000001",
            Description = "Jumbo Summer Sprinkles IJsjes 6 Stuks",
            Barcode = "4313291212776",
            ModelNumber = "VS-10414",
            CommodityCode = 6268604,
            UnitWeight = 5,
            ItemLineId = 5,
            ItemGroupId = 3,
            ItemTypeId = 2,
            MinPurchaseQty = 24,
            CaseSize = 6,
            PackagingType = "Case",
            OrderMultiple = 1,
            SupplierId = 17,
            SupplierSku = "SKU-9642297",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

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

        // Locations
        var location1 = new Location
        {
            Warehouse = warehouse1,
            Code = "LOC-000001",
            Name = "Location 1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var location2 = new Location
        {
            Warehouse = warehouse1,
            Code = "LOC-000002",
            Name = "Location 2",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var location3 = new Location
        {
            Warehouse = warehouse1,
            Code = "LOC-000003",
            Name = "Location 3",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Inventories
        // var inventory1 = new Inventory
        //         {
        //             Item = item1,
        //             Location = location1,
        //             QuantityOnHand = 1000,
        //             QuantityExpected = 100,
        //             QuantityOrdered = 500,
        //             QuantityAllocated = 100,
        //             CreatedAt = DateTime.UtcNow,
        //             UpdatedAt = DateTime.UtcNow
        //         };
        // var inventory2 = new Inventory
        //         {
        //             Item = item1,
        //             Location = location2,
        //             QuantityOnHand = 2000,
        //             QuantityExpected = 100,
        //             QuantityOrdered = 500,
        //             QuantityAllocated = 100,
        //             CreatedAt = DateTime.UtcNow,
        //             UpdatedAt = DateTime.UtcNow
        //         };

        //Inventory
        // if (!await context.Inventories.AnyAsync())
        // {
        //     context.Inventories.AddRange(
        //         new Inventory
        //         {
        //             ItemId = 10,
        //             LocationId = 9,
        //             QuantityOnHand = 1000,
        //             QuantityExpected = 100,
        //             QuantityOrdered = 500,
        //             QuantityAllocate = 100,
        //             CreatedAt = DateTime.UtcNow,
        //             UpdatedAt = DateTime.UtcNow
        //         },
        //         new Inventory
        //         {
        //             ItemId = 99,
        //             LocationId = 9,
        //             QuantityOnHand = 2000,
        //             QuantityExpected = 100,
        //             QuantityOrdered = 500,
        //             QuantityAllocate = 100,
        //             CreatedAt = DateTime.UtcNow,
        //             UpdatedAt = DateTime.UtcNow
        //         }
        //     );

        //     await context.SaveChangesAsync();
        // }

        // Clients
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
            Shipment = shipment1,
            Item = item1,
            Amount = 20,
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

        // Insert in dependency order: parents before children

        // Warehouses
        if (!await context.Warehouses.AnyAsync())
        {
            context.Warehouses.AddRange(
                warehouse1
            );

            await context.SaveChangesAsync();
        }

        // Locations
        if (!await context.Locations.AnyAsync())
        {
            context.Locations.AddRange(
                location1,
                location2,
                location3
            );

            await context.SaveChangesAsync();
        }

        // Suppliers
        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                Supplier1,
                Supplier2,
                Supplier3
            );

            await context.SaveChangesAsync();
        }

        // Items
        if (!await context.Items.AnyAsync())
        {
            context.Items.AddRange(
                item1
            );

            await context.SaveChangesAsync();
        }

        // Inventories
        // if (!await context.Inventories.AnyAsync())
        // {
        //     context.Inventories.AddRange(
        //         inventory1,
        //         inventory2
        //     );

        //     await context.SaveChangesAsync();
        // }

        // Clients
        if (!await context.Clients.AnyAsync())
        {
            context.Clients.AddRange(
                Client1,
                Client2,
                Client3
            );

            await context.SaveChangesAsync();
        }

        // Orders
        if (!await context.Orders.AnyAsync())
        {
            context.Orders.AddRange(
                Order1,
                Order2
            );

            await context.SaveChangesAsync();
        }

        // Order Items
        if (!await context.OrderItems.AnyAsync())
        {
            context.OrderItems.AddRange(
                OrderItem1,
                OrderItem2
            );

            await context.SaveChangesAsync();
        }

        // Shipments
        if (!await context.Shipments.AnyAsync())
        {
            context.Shipments.AddRange(
                shipment1
            );

            await context.SaveChangesAsync();
        }

        // Shipment Items
        if (!await context.ShipmentItems.AnyAsync())
        {
            context.ShipmentItems.AddRange(
                ShipmentItem1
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
                    UnitWeight = 1.5m,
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