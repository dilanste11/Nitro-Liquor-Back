using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class ProductTax
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Percentage { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
