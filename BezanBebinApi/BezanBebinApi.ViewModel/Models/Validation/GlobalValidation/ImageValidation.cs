using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;

public class ImageValidation : ValidationAttribute
{
    public string GetErrorMessage()
    {
        return "Please upload image";
    }

    protected override ValidationResult IsValid(object value,
        ValidationContext validationContext)
    {

        var image = value as IBrowserFile;

        var instance = validationContext.ObjectInstance;
        var type = instance.GetType();
        var id = (long?)type.GetProperty("Id").GetValue(instance);
        var ImageFileNotCheckApi = (bool)type.GetProperty("ImageFileNotCheckApi").GetValue(instance);

        if (!ImageFileNotCheckApi)
        {
            if (string.IsNullOrEmpty(id.ToString()) && image == null)
            {
                return new ValidationResult(GetErrorMessage());
            }
        }

        return ValidationResult.Success;
    }
}