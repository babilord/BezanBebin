using MauiGame.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.Validation.GlobalValidation;

public class PhonenumberValidation : ValidationAttribute
{
	public string GetErrorMessage()
	{
		return "The mobile number entered is wrong";
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		if (!value.ToString().IsValidPhoneNumber()) return new ValidationResult(GetErrorMessage());

		return ValidationResult.Success;
	}
}