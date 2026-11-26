using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class Movement
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string Type { get; set; } = null!;

    public string? Note { get; set; }

    public decimal Total { get; set; }

    public int? BuyerId { get; set; }

    public int ResponsibleId { get; set; }

    public int PaymentFormId { get; set; }

    public int? ShippingMethodId { get; set; }

    public byte? Status { get; set; }

    public virtual User? Buyer { get; set; }

    public virtual MovementAddressDetail? MovementAddressDetail { get; set; }

    public virtual ICollection<MovementDetail> MovementDetails { get; set; } = new List<MovementDetail>();

    public virtual PaymentForm PaymentForm { get; set; } = null!;

    public virtual User Responsible { get; set; } = null!;

    public virtual ShippingMethod? ShippingMethod { get; set; }
}
