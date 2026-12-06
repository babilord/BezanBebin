using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class BetweenDateCheckProductValidation : ValidationAttribute
{
	private readonly string _startDate;
	private readonly string _endDate;
	public string GetErrorMessage()
	{
		return "The Date Propertys is wrong : Error End Date > Start Date";
	}

	public BetweenDateCheckProductValidation()
	{
		_startDate = "StartDate";
		_endDate = "EndDate";
	}

	public BetweenDateCheckProductValidation(string startDate, string endDate)
	{
		_startDate = startDate;
		_endDate = endDate;
	}

	protected override ValidationResult IsValid(object value,
		ValidationContext validationContext)
	{
		var instance = validationContext.ObjectInstance;
		var type = instance.GetType();

		if (type.GetProperty(_startDate) == null || type.GetProperty(_endDate) == null)
		{
			return new ValidationResult("your property is not valid");
		}

		var startDate = (DateTime)type.GetProperty(_startDate).GetValue(instance);
		var endDate = (DateTime)type.GetProperty(_endDate).GetValue(instance);

		if (startDate.ToLocalTime() <= DateTime.Now.ToLocalTime())
		{
			return new ValidationResult("The Start Date is incorrect: It must be greater than the current date.");
		}

		var totalDay = (endDate - startDate).TotalDays;

		if (totalDay > 365 || totalDay < 5)
		{
			return new ValidationResult("The Date Properties are wrong: End Date should be <= 1 year and >= 5 days after Start Date.");
		}


		if (startDate < endDate)
		{
			return ValidationResult.Success;
		}

		return new ValidationResult(GetErrorMessage());
	}
}
