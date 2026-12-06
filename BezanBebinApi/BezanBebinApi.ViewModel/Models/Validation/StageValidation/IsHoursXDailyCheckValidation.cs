using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class IsHoursXDailyCheckValidation : ValidationAttribute
{
	public string GetErrorMessage()
	{
		return "The IsDailyRent and IsHoursRent Propertys are wrong";
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		var instance = validationContext.ObjectInstance;
		var type = instance.GetType();
		var IsDailyRent = (bool)type.GetProperty("IsDailyRent").GetValue(instance);
		var IsHoursRent = (bool)type.GetProperty("IsHoursRent").GetValue(instance);

		if (!IsDailyRent && !IsHoursRent)
		{
			return new ValidationResult("Both IsDailyRent and IsHoursRent properties are set to false. Please set at least one of them to true.");
		}

		return ValidationResult.Success;
	}
}
