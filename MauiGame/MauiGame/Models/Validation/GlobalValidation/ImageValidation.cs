using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.Validation.GlobalValidation;

public class ImageValidation : ValidationAttribute
{
    public string GetErrorMessage()
    {
        return "The mobile number entered is wrong";
    }

    protected override ValidationResult IsValid(object value,
        ValidationContext validationContext)
    {

        var image = value as IFileImageSource;

        var instance = validationContext.ObjectInstance;
        var type = instance.GetType();
        var id = (long?)type.GetProperty("Id").GetValue(instance);
        var ImageFileNotCheckApi = (bool)type.GetProperty("ImageFileNotCheckApi").GetValue(instance);

        if (!ImageFileNotCheckApi)
        {
            if (string.IsNullOrEmpty(id.ToString()) && image == null)
            {
                return new ValidationResult("Please upload image");
            }
        }

        return ValidationResult.Success;
    }
}