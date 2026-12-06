using BezanBebinApi.DAL.Model.SqlModels;
using System;

namespace rentazon.DAL.Entity;

public partial class AspNetUserRole
{
    public Guid UserId { get; set; }

    public Guid RoleId { get; set; }

    public int OrderNo { get; set; }

    public virtual AspNetRole Role { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
