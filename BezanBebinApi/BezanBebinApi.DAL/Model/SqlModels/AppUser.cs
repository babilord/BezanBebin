using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.DAL.Model.BaseModels;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using rentazon.DAL.Entity;
using System.Collections.Generic;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;

namespace BezanBebinApi.DAL.Model.SqlModels;

public partial class AppUser : IdentityUser
{
	[JsonProperty(PropertyName = "FirstName")]
	public string? FirstName { get; set; }
	[JsonProperty(PropertyName = "LastName")]
	public string? LastName { get; set; }
	public string Email { get; set; }
	public string NormalizedEmail { get; set; }
	public string? CompanyName { get; set; }
	public string? RoutingNumber { get; set; }
	public int PasswordRetryCount { get; set; }
	public string? Address1 { get; set; }
	public string? Address2 { get; set; }
	public string? ZipCode { get; set; }
	public decimal? Lat { get; set; }
	public decimal? Long { get; set; }
	public string CreatedBy { get; set; }
	public string? ModifiedBy { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime? ModifiedOn { get; set; }

	[DefaultValue(0)]
	public VerificationTypeEnum VerificationStatus { get; set; }
	public UserTypeEnum AccountType { get; set; }

	public bool? IsPaymentMethodAdded { get; set; }
	public bool IsDeleted { get; set; }
	public bool IsAdmin { get; set; }
	public bool IsActive { get; set; } = true;
	public bool IsSuperSeller { get; set; }
	public bool? ForceChangePassword { get; set; }
	public bool IsBankAccountLinked { get; set; }
	public string ImageUrl { get; set; }


	#region Relations
	public int? CountryId { get; set; }
	/*[ForeignKey("CountryId")]*/
	[NotMapped]
	public Country? Country { get; set; }

	public int? StateId { get; set; }
	/*[ForeignKey("StateId")]*/
	[NotMapped]
	public Country? State { get; set; }

	public int? FileId { get; set; }
	/*[ForeignKey("FileId")]*/
	[NotMapped]
	public FileExplorer Image { get; set; }
	#endregion
}