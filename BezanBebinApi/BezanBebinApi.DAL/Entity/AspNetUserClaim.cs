using BezanBebinApi.DAL.Model.SqlModels;
using System;

namespace rentazon.DAL.Entity;

public partial class AspNetUserClaim
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public string ClaimType { get; set; }

    public string ClaimValue { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
