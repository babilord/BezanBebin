using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class PriceMinValidation : ValidationAttribute
{
	private readonly double _minPrice;
	public PriceMinValidation(double minPrice)
	{
		_minPrice = minPrice;
	}
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		if (value is decimal price)
		{
			if (price < Convert.ToDecimal(_minPrice))
			{
				return new ValidationResult($"The price must be at least {_minPrice}.");
			}
			return ValidationResult.Success;
		}
		return new ValidationResult("Invalid price format.");
	}
}
