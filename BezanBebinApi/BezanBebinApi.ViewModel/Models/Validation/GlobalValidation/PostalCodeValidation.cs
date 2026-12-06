using BezanBebinApi.ViewModel.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;

public class PostalCodeValidation : ValidationAttribute
{
	public string GetErrorMessage()
	{
		return "The zip code entered is wrong";
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		if (!value.ToString().IsValidPostCode()) return new ValidationResult(GetErrorMessage());

		return ValidationResult.Success;
	}
}