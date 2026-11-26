using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class ShippingMethod
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();
}
