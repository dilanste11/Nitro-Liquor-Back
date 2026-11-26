using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class MovementAddressDetail
{
    public int Id { get; set; }

    public int MovementId { get; set; }

    public string? Document { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? CompanyName { get; set; }

    public string Address1 { get; set; } = null!;

    public string? Address2 { get; set; }

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? PostalCode { get; set; }

    public string? Type { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Movement Movement { get; set; } = null!;
}
