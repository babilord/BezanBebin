using System;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.StageValidation;

public class BetweenTimeCheckProductValidation : ValidationAttribute
{
	private readonly string _startDate;
	private readonly string _endDate;
	public string GetErrorMessage()
	{
		return "The Date Propertys is wrong : Error End Time > Start Time";
	}

	public BetweenTimeCheckProductValidation()
	{
		_startDate = "Start";
		_endDate = "End";
	}

	public BetweenTimeCheckProductValidation(string startDate, string endDate)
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

		var startTime = (TimeOnly)type.GetProperty(_startDate).GetValue(instance);
		var endTime = (TimeOnly)type.GetProperty(_endDate).GetValue(instance);

		var totalHour = (endTime - startTime).TotalHours;

		if (totalHour > 20.0 || totalHour < 1.0)
		{
			return new ValidationResult("The Time Properties are wrong: End Time should be <= 20:00:00 Hour and >= 1:00:00 hour after Start Time.");
		}


		if (startTime < endTime)
		{
			return ValidationResult.Success;
		}

		return new ValidationResult(GetErrorMessage());
	}
}
