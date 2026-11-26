using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class PaymentForm
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Visibility { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();
}
