using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class SupplierOrderDetail
{
    public int Id { get; set; }

    public int SupplierOrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual SupplierOrder SupplierOrder { get; set; } = null!;
}
