using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.DAL.Model.SqlModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
public partial class Country : BaseModelSql<int>
{
    public string Name { get; set; }
    public bool Show { get; set; }
    public int DisplayOrder { get; set; }
    public int TaxFee { get; set; } = 0;


    public string? PhoneCode { get; set; }
    public string? Capital { get; set; }
    public string? Currency { get; set; }
    public string? CurrencyName { get; set; }
    public string? Region { get; set; }
    public int RegionId { get; set; }


    public int CountryId { get; set; }
    public string? CountryCode { get; set; }
    public string? StateCode { get; set; }
    public string? Type { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
                 

    #region Relations

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public int? ParentId { get; set; }
    [ForeignKey("ParentId")]
    public Country ParentCountry { get; set; } = null!;

    public virtual ICollection<Country> StateList { get; set; }

    public virtual ICollection<AppUser> UserCountryList { get; set; }
    public virtual ICollection<AppUser> UserStateList { get; set; }
    public virtual ICollection<Stage> StageList { get; set; }

    #endregion
}
