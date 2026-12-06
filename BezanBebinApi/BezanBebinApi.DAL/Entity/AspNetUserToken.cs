using BezanBebinApi.DAL.Model.SqlModels;
using System;

namespace rentazon.DAL.Entity;

public partial class AspNetUserToken
{
    public Guid UserId { get; set; }

    public string LoginProvider { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Value { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
