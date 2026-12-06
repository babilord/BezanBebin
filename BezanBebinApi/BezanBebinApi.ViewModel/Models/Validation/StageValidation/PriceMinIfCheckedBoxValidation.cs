using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class PriceMinIfCheckedBoxValidation : ValidationAttribute
{
	private readonly double _minPrice;
	private readonly string _isCheckString;

	private bool? _isCheck;

	public PriceMinIfCheckedBoxValidation(double minPrice, string isCheckString)
	{
		_minPrice = minPrice;
		_isCheckString = isCheckString;
	}
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		var instance = validationContext.ObjectInstance;
		var type = instance.GetType();
		_isCheck = (bool?)type.GetProperty(_isCheckString).GetValue(instance) ?? false;

		if (value is decimal price)
		{
			if (!_isCheck.HasValue)
			{
				return new ValidationResult($"Please Select Property {_isCheckString}.");
			}
			if (_isCheck.Value)
			{
				if (price < Convert.ToDecimal(_minPrice))
				{
					return new ValidationResult($"The price must be at least {_minPrice}.");
				}
			}
			return ValidationResult.Success;
		}
		return new ValidationResult("Invalid price format.");
	}
}
