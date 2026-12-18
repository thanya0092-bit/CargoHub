
using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class ItemServiceTests
{
    // heppy :) flow

    [Fact]
    public async Task GetAll_ReturnsAllItems()
    {
        var repository = new TestRepository<Item>();
        repository.Items.Add(new Item { Id = 1, Code = "ITEM001" });
        repository.Items.Add(new Item { Id = 2, Code = "ITEM002" });

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("ITEM001", result[0].Code);
        Assert.Equal("ITEM002", result[1].Code);
    }

    [Fact]
    public async Task GetAll_NoItems_ReturnsEmptyList()
    {
        var repository = new TestRepository<Item>();

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetById_IdExists_ReturnsItem()
    {
        var repository = new TestRepository<Item>();
        repository.Items.Add(new Item
        {
            Id = 1,
            Code = "ITEM001",
            Description = "Test item"
        });

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("ITEM001", result.Code);
        Assert.Equal("Test item", result.Description);
    }

    [Fact]
    public async Task Create_ValidData_AddsItem()
    {
        var repository = new TestRepository<Item>();

        var repositoryIL = new TestRepository<ItemLine>();
        repositoryIL.Items.Add(new ItemLine { Id = 1 });

        var repositoryIG = new TestRepository<ItemGroup>();
        repositoryIG.Items.Add(new ItemGroup { Id = 1 });

        var repositoryS = new TestRepository<Supplier>();
        repositoryS.Items.Add(new Supplier { Id = 1 });

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var createDto = new CreateItemDto
        {
            Code = "ITEM001",
            Description = "Test item",
            Barcode = "123456789",
            ModelNumber = "MODEL001",
            CommodityCode = 1234,
            UnitWeight = 2.5m,
            MinPurchaseQty = 1,
            CaseSize = 10,
            PackagingType = "Carton",
            OrderMultiple = 5,
            SupplierSku = "SUP001",
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };

        var before = DateTime.UtcNow;
        var result = await service.CreateAsync(createDto);
        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Single(repository.Items);

        Assert.Equal("ITEM001", result.Code);
        Assert.Equal("Test item", result.Description);
        Assert.Equal("123456789", result.Barcode);
        Assert.Equal("MODEL001", result.ModelNumber);
        Assert.Equal(1234, result.CommodityCode);
        Assert.Equal(2.5m, result.UnitWeight);
        Assert.Equal(1, result.MinPurchaseQty);
        Assert.Equal(10, result.CaseSize);
        Assert.Equal("Carton", result.PackagingType);
        Assert.Equal(5, result.OrderMultiple);
        Assert.Equal("SUP001", result.SupplierSku);

        Assert.Equal(1, result.ItemLineId);
        Assert.Equal(1, result.ItemGroupId);
        Assert.Equal(1, result.ItemTypeId);
        Assert.Equal(1, result.SupplierId);

        Assert.InRange(result.CreatedAt, before, after);
        Assert.InRange(result.UpdatedAt, before, after);
    }

    [Fact]
    public async Task Update_IdExists_UpdatesItem()
    {
        var repository = new TestRepository<Item>();
        repository.Items.Add(new Item
        {
            Id = 1,
            Code = "OLD001",
            Description = "Old description",
            Barcode = "111111",
            ModelNumber = "OLDMODEL",
            CommodityCode = 100,
            UnitWeight = 1.0m,
            MinPurchaseQty = 1,
            CaseSize = 5,
            PackagingType = "Case",
            OrderMultiple = 1,
            SupplierSku = "OLD-SKU",
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-5)
        });

        var repositoryIL = new TestRepository<ItemLine>();
        repositoryIL.Items.Add(new ItemLine { Id = 1 });

        var repositoryIG = new TestRepository<ItemGroup>();
        repositoryIG.Items.Add(new ItemGroup { Id = 1 });

        var repositoryS = new TestRepository<Supplier>();
        repositoryS.Items.Add(new Supplier { Id = 1 });

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var updateDto = new UpdateItemDto
        {
            Code = "ITEM002",
            Description = "Updated test item",
            Barcode = "987654321",
            ModelNumber = "MODEL002",
            CommodityCode = 5678,
            UnitWeight = 3.5m,
            MinPurchaseQty = 2,
            CaseSize = 20,
            PackagingType = "Case",
            OrderMultiple = 10,
            SupplierSku = "SUP002",
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };

        var originalCreatedAt = repository.Items[0].CreatedAt;
        var before = DateTime.UtcNow;

        var result = await service.UpdateAsync(1, updateDto);

        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);

        Assert.Equal("ITEM002", result.Code);
        Assert.Equal("Updated test item", result.Description);
        Assert.Equal("987654321", result.Barcode);
        Assert.Equal("MODEL002", result.ModelNumber);
        Assert.Equal(5678, result.CommodityCode);
        Assert.Equal(3.5m, result.UnitWeight);
        Assert.Equal(2, result.MinPurchaseQty);
        Assert.Equal(20, result.CaseSize);
        Assert.Equal("Case", result.PackagingType);
        Assert.Equal(10, result.OrderMultiple);
        Assert.Equal("SUP002", result.SupplierSku);

        Assert.Equal(1, result.ItemLineId);
        Assert.Equal(1, result.ItemGroupId);
        Assert.Equal(1, result.ItemTypeId);
        Assert.Equal(1, result.SupplierId);

        Assert.Equal(originalCreatedAt, result.CreatedAt);
        Assert.InRange(result.UpdatedAt, before, after);
    }

    [Fact]
    public async Task Delete_IdExists_DeletesItem()
    {
        var repository = new TestRepository<Item>();
        repository.Items.Add(new Item { Id = 1, Code = "ITEM001" });

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    // Sad :( flows

    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Item>();

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Create_ItemLineDoesNotExist_ThrowsBadRequestException()
    {
        var repository = new TestRepository<Item>();
        var repositoryIL = new TestRepository<ItemLine>();

        var repositoryIG = new TestRepository<ItemGroup>();
        repositoryIG.Items.Add(new ItemGroup { Id = 1 });

        var repositoryS = new TestRepository<Supplier>();
        repositoryS.Items.Add(new Supplier { Id = 1 });

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var createDto = new CreateItemDto
        {
            Code = "ITEM001",
            Description = "Test item",
            Barcode = "123456789",
            ModelNumber = "MODEL001",
            CommodityCode = 1234,
            UnitWeight = 2.5m,
            MinPurchaseQty = 1,
            CaseSize = 10,
            PackagingType = "Carton",
            OrderMultiple = 5,
            SupplierSku = "SUP001",
            ItemLineId = 999,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };

        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => service.CreateAsync(createDto)
        );

        Assert.Contains("item line", exception.Message);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Create_ItemGroupDoesNotExist_ThrowsBadRequestException()
    {
        var repository = new TestRepository<Item>();

        var repositoryIL = new TestRepository<ItemLine>();
        repositoryIL.Items.Add(new ItemLine { Id = 1 });

        var repositoryIG = new TestRepository<ItemGroup>();

        var repositoryS = new TestRepository<Supplier>();
        repositoryS.Items.Add(new Supplier { Id = 1 });

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var createDto = new CreateItemDto
        {
            Code = "ITEM001",
            Description = "Test item",
            Barcode = "123456789",
            ModelNumber = "MODEL001",
            CommodityCode = 1234,
            UnitWeight = 2.5m,
            MinPurchaseQty = 1,
            CaseSize = 10,
            PackagingType = "Carton",
            OrderMultiple = 5,
            SupplierSku = "SUP001",
            ItemLineId = 1,
            ItemGroupId = 999,
            ItemTypeId = 1,
            SupplierId = 1
        };

        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => service.CreateAsync(createDto)
        );

        Assert.Contains("item group", exception.Message);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Create_SupplierDoesNotExist_ThrowsBadRequestException()
    {
        var repository = new TestRepository<Item>();

        var repositoryIL = new TestRepository<ItemLine>();
        repositoryIL.Items.Add(new ItemLine { Id = 1 });

        var repositoryIG = new TestRepository<ItemGroup>();
        repositoryIG.Items.Add(new ItemGroup { Id = 1 });

        var repositoryS = new TestRepository<Supplier>();

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var createDto = new CreateItemDto
        {
            Code = "ITEM001",
            Description = "Test item",
            Barcode = "123456789",
            ModelNumber = "MODEL001",
            CommodityCode = 1234,
            UnitWeight = 2.5m,
            MinPurchaseQty = 1,
            CaseSize = 10,
            PackagingType = "Carton",
            OrderMultiple = 5,
            SupplierSku = "SUP001",
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 999
        };

        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => service.CreateAsync(createDto)
        );

        Assert.Contains("supplier", exception.Message);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Update_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Item>();

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var updateDto = new UpdateItemDto
        {
            Code = "ITEM002",
            Description = "Updated item",
            Barcode = "987654321",
            ModelNumber = "MODEL002",
            CommodityCode = 5678,
            UnitWeight = 3.5m,
            MinPurchaseQty = 2,
            CaseSize = 20,
            PackagingType = "Case",
            OrderMultiple = 10,
            SupplierSku = "SUP002",
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };
        var result = await service.UpdateAsync(999, updateDto);

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_ItemLineDoesNotExist_ThrowsBadRequestException()
    {
        var repository = new TestRepository<Item>();
        repository.Items.Add(new Item { Id = 1, Code = "ITEM001" });

        var repositoryIL = new TestRepository<ItemLine>();

        var repositoryIG = new TestRepository<ItemGroup>();
        repositoryIG.Items.Add(new ItemGroup { Id = 1 });

        var repositoryS = new TestRepository<Supplier>();
        repositoryS.Items.Add(new Supplier { Id = 1 });

        var repositoryIT = new TestRepository<ItemType>();
        repositoryIT.Items.Add(new ItemType { Id = 1 });

        var service = new ItemService(
            repository,
            repositoryIL,
            repositoryIG,
            repositoryS,
            repositoryIT
        );

        var updateDto = new UpdateItemDto
        {
            Code = "ITEM002",
            Description = "Updated item",
            Barcode = "987654321",
            ModelNumber = "MODEL002",
            CommodityCode = 5678,
            UnitWeight = 3.5m,
            MinPurchaseQty = 2,
            CaseSize = 20,
            PackagingType = "Case",
            OrderMultiple = 10,
            SupplierSku = "SUP002",
            ItemLineId = 999,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };

        await Assert.ThrowsAsync<BadRequestException>(
            () => service.UpdateAsync(1, updateDto)
        );

        Assert.Equal("ITEM001", repository.Items[0].Code);
    }

    [Fact]
    public async Task Delete_IdDoesNotExist_ReturnsFalse()
    {
        var repository = new TestRepository<Item>();

        var service = new ItemService(
            repository,
            new TestRepository<ItemLine>(),
            new TestRepository<ItemGroup>(),
            new TestRepository<Supplier>(),
            new TestRepository<ItemType>()
        );

        var result = await service.DeleteAsync(999);

        Assert.False(result);
        Assert.Empty(repository.Items);
    }
}