using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;

public class NumberIntMinValidation : ValidationAttribute
{
	private readonly int _minNum;
	public NumberIntMinValidation(int miNum)
	{
		_minNum = miNum;
	}
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		if (value is int price)
		{
			if (price < _minNum)
			{
				return new ValidationResult($"The Number must be at least {_minNum}.");
			}
			return ValidationResult.Success;
		}
		return new ValidationResult("Invalid Number format.");
	}
}
