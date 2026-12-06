using BezanBebinApi.DAL.Model.SqlModels;
using System;

namespace rentazon.DAL.Entity;

public partial class AspNetUserLogin
{
    public string LoginProvider { get; set; } = null!;

    public string ProviderKey { get; set; } = null!;

    public string ProviderDisplayName { get; set; }

    public Guid UserId { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
