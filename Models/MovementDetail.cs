using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class MovementDetail
{
    public int Id { get; set; }

    public int MovementId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Movement Movement { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
