using System;
using System.Collections.Generic;

namespace NitroLiquor.API.Models;

public partial class Rol
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
