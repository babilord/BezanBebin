using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Threading;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class ProductHoursListValidation : ValidationAttribute
{
	private readonly string _isCheckString;

	private bool? _isCheck;

	public ProductHoursListValidation(string isCheckString)
	{
		_isCheckString = isCheckString;
	}
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		var instance = validationContext.ObjectInstance;
		var type = instance.GetType();
		_isCheck = (bool?)type.GetProperty(_isCheckString).GetValue(instance) ?? false;

		if (!_isCheck.HasValue)
		{
			return new ValidationResult($"Please Select Property {_isCheckString}.");
		}
		if (_isCheck.Value)
		{

			if (value == null || string.IsNullOrEmpty(value.ToString())) return new ValidationResult("Please Enter Product Hours");
			
		}
		return ValidationResult.Success;
	}
}





