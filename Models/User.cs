using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class User
{
    public int Id { get; set; }

    public string Document { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public DateTime? BirthDate { get; set; }

    public int RolId { get; set; }

    public byte? Status { get; set; }

    public virtual ICollection<Movement> MovementBuyers { get; set; } = new List<Movement>();

    public virtual ICollection<Movement> MovementResponsibles { get; set; } = new List<Movement>();

    public virtual Rol Rol { get; set; } = null!;

    public virtual ICollection<SupplierOrder> SupplierOrders { get; set; } = new List<SupplierOrder>();

    public virtual ICollection<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();
}
