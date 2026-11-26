using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string Nit { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Phone1 { get; set; }

    public string? Phone2 { get; set; }

    public string? Observation { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<SupplierOrder> SupplierOrders { get; set; } = new List<SupplierOrder>();
}
