using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.Models.ViewModels.CountryViewModel;
public class CountryResultViewModel
{
    [SQLite.PrimaryKey]
    public int Id { get; set; }
    public string Name { get; set; }
    public bool Show { get; set; }
    public int DisplayOrder { get; set; }
    public int TaxFee { get; set; } = 0;


    public string PhoneCode { get; set; }
    public string Capital { get; set; }
    public string Currency { get; set; }
    public string CurrencyName { get; set; }
    public string Region { get; set; }
    public int? RegionId { get; set; }


    public int CountryId { get; set; }
    public string CountryCode { get; set; }
    public string StateCode { get; set; }
    public string Type { get; set; }
    public string Latitude { get; set; }
    public string Longitude { get; set; }


    #region Relations
    public int? ParentId { get; set; }
    #endregion
    public List<CountryResultViewModel> CountryStateList { get; set; }

}