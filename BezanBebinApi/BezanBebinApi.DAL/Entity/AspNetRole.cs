using System;
using System.Collections.Generic;

namespace rentazon.DAL.Entity;

public partial class AspNetRole
{
    public Guid Id { get; set; }

    public string FaName { get; set; } = null!;

    public DateTime CreatedDatetime { get; set; }

    public string Name { get; set; }

    public string NormalizedName { get; set; }

    public string ConcurrencyStamp { get; set; }

    public virtual ICollection<AspNetRoleClaim> AspNetRoleClaims { get; } = new List<AspNetRoleClaim>();

    public virtual ICollection<AspNetUserRole> AspNetUserRoles { get; } = new List<AspNetUserRole>();
}
