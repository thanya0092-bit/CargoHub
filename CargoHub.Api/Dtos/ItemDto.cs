using System.ComponentModel.DataAnnotations;

namespace CargoHub.Api.Dtos;

public record ItemDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string ModelNumber { get; set; } = string.Empty;
    public int CommodityCode { get; set; }
    public decimal UnitWeight { get; set; }
    public int MinPurchaseQty { get; set; }
    public int CaseSize { get; set; }
    public string PackagingType { get; set; } = string.Empty;
    public int OrderMultiple { get; set; }
    public string SupplierSku { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int ItemLineId { get; set; }
    public int ItemGroupId { get; set; }
    public int ItemTypeId { get; set; }
    public int SupplierId { get; set; }
}

public record CreateItemDto
{
    [Required]
    [StringLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Barcode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ModelNumber { get; set; } = string.Empty;
    
    [Range(0, int.MaxValue)]
    public int CommodityCode { get; set; }

    [Range(0.01, int.MaxValue)]
    public decimal UnitWeight { get; set; }

    [Range(1, int.MaxValue)]
    public int MinPurchaseQty { get; set; }

    [Range(1, int.MaxValue)]
    public int CaseSize { get; set; }

    [Required]
    [AllowedValues("Case", "Carton", "Pallet", "None")]
    public string PackagingType { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int OrderMultiple { get; set; }

    [Required]
    [StringLength(100)]    
    public string SupplierSku { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ItemLineId { get; set; }

    [Range(1, int.MaxValue)]
    public int ItemGroupId { get; set; }

    [Range(1, int.MaxValue)]
    public int ItemTypeId { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}

public record UpdateItemDto
{
    [Required]
    [StringLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Barcode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ModelNumber { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int CommodityCode { get; set; }

    [Range(0, int.MaxValue)]
    public decimal UnitWeight { get; set; }

    [Range(1, int.MaxValue)]
    public int MinPurchaseQty { get; set; }

    [Range(1, int.MaxValue)]
    public int CaseSize { get; set; }

    [Required]
    [AllowedValues("Case", "Carton", "Pallet", "None")]
    public string PackagingType { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int OrderMultiple { get; set; }

    [Required]
    [StringLength(100)]
    public string SupplierSku { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ItemLineId { get; set; }

    [Range(1, int.MaxValue)]
    public int ItemGroupId { get; set; }

    [Range(1, int.MaxValue)]
    public int ItemTypeId { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}
