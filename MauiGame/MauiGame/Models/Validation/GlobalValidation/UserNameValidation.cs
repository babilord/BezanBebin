using MauiGame.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.Validation.GlobalValidation;

public class UserNameValidation : ValidationAttribute
{
	public string GetErrorMessage()
	{
		return "The UserName entered is wrong, Enter Just Number and Charecter";
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		if (!value.ToString().IsValidUserName()) return new ValidationResult(GetErrorMessage());

		return ValidationResult.Success;
	}
}