using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class PriceRangeValidation : ValidationAttribute
{
	private readonly double _minPrice;
	private readonly double _maxPrice;
	public PriceRangeValidation(double minPrice, double maxPrice)
	{
		_minPrice = minPrice;
		_maxPrice = maxPrice;
	}
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		if (value is decimal price)
		{
			if (price < Convert.ToDecimal(_minPrice) || price > Convert.ToDecimal(_maxPrice))
			{
				return new ValidationResult($"The price must be between {_minPrice} " + $"and {_maxPrice}.");
			}
			return ValidationResult.Success;
		}
		return new ValidationResult("Invalid price format.");
	}
}
