using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Reference { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public decimal PricePurchase { get; set; }

    public decimal PriceSale { get; set; }

    public int? Quantity { get; set; }

    public int? StockMinimum { get; set; }

    public int? StockMaximum { get; set; }

    public int ProductCategoryId { get; set; }

    public int SupplierId { get; set; }

    public int ProductTaxId { get; set; }

    public byte? Status { get; set; }

    public DateTime? CreateAt { get; set; }

    public virtual ICollection<MovementDetail> MovementDetails { get; set; } = new List<MovementDetail>();

    public virtual ProductCategory ProductCategory { get; set; } = null!;

    public virtual ProductTax ProductTax { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplierOrderDetail> SupplierOrderDetails { get; set; } = new List<SupplierOrderDetail>();
}
