using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
public class CountryRequestViewModel
{
    public int? Id { get; set; }
    [Required]
    public string Name { get; set; }
    public bool Show { get; set; }
    [Required]
    public int DisplayOrder { get; set; }
    [Required]
    public int TaxFee { get; set; } = 0;


    public string? PhoneCode { get; set; }
    public string? Capital { get; set; }
    public string? Currency { get; set; }
    public string? CurrencyName { get; set; }
    public string? Region { get; set; }
    public int RegionId { get; set; }

    public int CountryId { get; set; } = 0;
    public string? CountryCode { get; set; }
    public string? StateCode { get; set; }
    public string? Type { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }


    #region Relations
    public int? ParentId { get; set; }
    #endregion
}
