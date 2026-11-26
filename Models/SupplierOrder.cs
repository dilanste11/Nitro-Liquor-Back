using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class SupplierOrder
{
    public int Id { get; set; }

    public DateTime? DateGeneration { get; set; }

    public string? OrderType { get; set; }

    public string? Observation { get; set; }

    public decimal Total { get; set; }

    public int SupplierId { get; set; }

    public int ResponsibleId { get; set; }

    public byte? Status { get; set; }

    public virtual User Responsible { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplierOrderDetail> SupplierOrderDetails { get; set; } = new List<SupplierOrderDetail>();
}
