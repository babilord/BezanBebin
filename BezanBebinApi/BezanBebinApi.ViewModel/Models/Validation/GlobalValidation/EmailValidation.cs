using BezanBebinApi.ViewModel.Models.Validation;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;

public class EmailValidation : ValidationAttribute
{
	public string GetErrorMessage()
	{
		return "The mobile number entered is wrong";
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		if (value == null)
            return ValidationResult.Success;
        if (!value.ToString().IsValidEmail()) return new ValidationResult(GetErrorMessage());

		return ValidationResult.Success;
	}
}