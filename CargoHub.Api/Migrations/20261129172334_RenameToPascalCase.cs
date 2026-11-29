using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoHub.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameToPascalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "Warehouses",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "Warehouses",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Contact_Phone",
                table: "Warehouses",
                newName: "ContactPhone");

            migrationBuilder.RenameColumn(
                name: "Contact_Name",
                table: "Warehouses",
                newName: "ContactName");

            migrationBuilder.RenameColumn(
                name: "Contact_Email",
                table: "Warehouses",
                newName: "ContactEmail");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "Shipments",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Shipping_Method",
                table: "Shipments",
                newName: "ShippingMethod");

            migrationBuilder.RenameColumn(
                name: "Shipment_Type",
                table: "Shipments",
                newName: "ShipmentType");

            migrationBuilder.RenameColumn(
                name: "Shipment_Status",
                table: "Shipments",
                newName: "ShipmentStatus");

            migrationBuilder.RenameColumn(
                name: "Shipment_Date",
                table: "Shipments",
                newName: "ShipmentDate");

            migrationBuilder.RenameColumn(
                name: "Payment_Type",
                table: "Shipments",
                newName: "PaymentType");

            migrationBuilder.RenameColumn(
                name: "Order_Id",
                table: "Shipments",
                newName: "OrderId");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "Shipments",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Carrier_Name",
                table: "Shipments",
                newName: "CarrierName");

            migrationBuilder.RenameColumn(
                name: "Shipment_Id",
                table: "ShipmentItems",
                newName: "ShipmentId");

            migrationBuilder.RenameColumn(
                name: "Item_Id",
                table: "ShipmentItems",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "Warehouse_Id",
                table: "Locations",
                newName: "WarehouseId");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "Locations",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "Locations",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "Items",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Unit_Weight",
                table: "Items",
                newName: "UnitWeight");

            migrationBuilder.RenameColumn(
                name: "Supplier_Sku",
                table: "Items",
                newName: "SupplierSku");

            migrationBuilder.RenameColumn(
                name: "Supplier_Id",
                table: "Items",
                newName: "SupplierId");

            migrationBuilder.RenameColumn(
                name: "Packaging_Type",
                table: "Items",
                newName: "PackagingType");

            migrationBuilder.RenameColumn(
                name: "Order_Multiple",
                table: "Items",
                newName: "OrderMultiple");

            migrationBuilder.RenameColumn(
                name: "Model_Number",
                table: "Items",
                newName: "ModelNumber");

            migrationBuilder.RenameColumn(
                name: "Min_Purchase_Qty",
                table: "Items",
                newName: "MinPurchaseQty");

            migrationBuilder.RenameColumn(
                name: "Item_Type_Id",
                table: "Items",
                newName: "ItemTypeId");

            migrationBuilder.RenameColumn(
                name: "Item_Line_Id",
                table: "Items",
                newName: "ItemLineId");

            migrationBuilder.RenameColumn(
                name: "Item_Group_Id",
                table: "Items",
                newName: "ItemGroupId");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "Items",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Commodity_Code",
                table: "Items",
                newName: "CommodityCode");

            migrationBuilder.RenameColumn(
                name: "Case_Size",
                table: "Items",
                newName: "CaseSize");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "ItemLines",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "ItemLines",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "ItemGroups",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "ItemGroups",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "Updated_At",
                table: "Inventories",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Quantity_Ordered",
                table: "Inventories",
                newName: "QuantityOrdered");

            migrationBuilder.RenameColumn(
                name: "Quantity_On_Hand",
                table: "Inventories",
                newName: "QuantityOnHand");

            migrationBuilder.RenameColumn(
                name: "Quantity_Expected",
                table: "Inventories",
                newName: "QuantityExpected");

            migrationBuilder.RenameColumn(
                name: "Quantity_Allocate",
                table: "Inventories",
                newName: "QuantityAllocate");

            migrationBuilder.RenameColumn(
                name: "Location_Id",
                table: "Inventories",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "Item_Id",
                table: "Inventories",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "Created_At",
                table: "Inventories",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Warehouses",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Warehouses",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "ContactPhone",
                table: "Warehouses",
                newName: "Contact_Phone");

            migrationBuilder.RenameColumn(
                name: "ContactName",
                table: "Warehouses",
                newName: "Contact_Name");

            migrationBuilder.RenameColumn(
                name: "ContactEmail",
                table: "Warehouses",
                newName: "Contact_Email");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Shipments",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "ShippingMethod",
                table: "Shipments",
                newName: "Shipping_Method");

            migrationBuilder.RenameColumn(
                name: "ShipmentType",
                table: "Shipments",
                newName: "Shipment_Type");

            migrationBuilder.RenameColumn(
                name: "ShipmentStatus",
                table: "Shipments",
                newName: "Shipment_Status");

            migrationBuilder.RenameColumn(
                name: "ShipmentDate",
                table: "Shipments",
                newName: "Shipment_Date");

            migrationBuilder.RenameColumn(
                name: "PaymentType",
                table: "Shipments",
                newName: "Payment_Type");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "Shipments",
                newName: "Order_Id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Shipments",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "CarrierName",
                table: "Shipments",
                newName: "Carrier_Name");

            migrationBuilder.RenameColumn(
                name: "ShipmentId",
                table: "ShipmentItems",
                newName: "Shipment_Id");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "ShipmentItems",
                newName: "Item_Id");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "Locations",
                newName: "Warehouse_Id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Locations",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Locations",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Items",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "UnitWeight",
                table: "Items",
                newName: "Unit_Weight");

            migrationBuilder.RenameColumn(
                name: "SupplierSku",
                table: "Items",
                newName: "Supplier_Sku");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "Items",
                newName: "Supplier_Id");

            migrationBuilder.RenameColumn(
                name: "PackagingType",
                table: "Items",
                newName: "Packaging_Type");

            migrationBuilder.RenameColumn(
                name: "OrderMultiple",
                table: "Items",
                newName: "Order_Multiple");

            migrationBuilder.RenameColumn(
                name: "ModelNumber",
                table: "Items",
                newName: "Model_Number");

            migrationBuilder.RenameColumn(
                name: "MinPurchaseQty",
                table: "Items",
                newName: "Min_Purchase_Qty");

            migrationBuilder.RenameColumn(
                name: "ItemTypeId",
                table: "Items",
                newName: "Item_Type_Id");

            migrationBuilder.RenameColumn(
                name: "ItemLineId",
                table: "Items",
                newName: "Item_Line_Id");

            migrationBuilder.RenameColumn(
                name: "ItemGroupId",
                table: "Items",
                newName: "Item_Group_Id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Items",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "CommodityCode",
                table: "Items",
                newName: "Commodity_Code");

            migrationBuilder.RenameColumn(
                name: "CaseSize",
                table: "Items",
                newName: "Case_Size");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "ItemLines",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ItemLines",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "ItemGroups",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ItemGroups",
                newName: "Created_At");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Inventories",
                newName: "Updated_At");

            migrationBuilder.RenameColumn(
                name: "QuantityOrdered",
                table: "Inventories",
                newName: "Quantity_Ordered");

            migrationBuilder.RenameColumn(
                name: "QuantityOnHand",
                table: "Inventories",
                newName: "Quantity_On_Hand");

            migrationBuilder.RenameColumn(
                name: "QuantityExpected",
                table: "Inventories",
                newName: "Quantity_Expected");

            migrationBuilder.RenameColumn(
                name: "QuantityAllocate",
                table: "Inventories",
                newName: "Quantity_Allocate");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Inventories",
                newName: "Location_Id");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "Inventories",
                newName: "Item_Id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Inventories",
                newName: "Created_At");
        }
    }
}
