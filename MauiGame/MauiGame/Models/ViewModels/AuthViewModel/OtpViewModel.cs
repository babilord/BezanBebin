using MauiGame.Models.Enums.AuthEnum;

namespace MauiGame.Models.ViewModels.AuthViewModel;
public class OtpViewModel
{
    //[PhonenumberValidation]
    public string PhoneNumber { get; set; }

    //[EmailValidation]
    public string Email { get; set; }

    public VerifyByTypeEnum verifyByType { get; set; }
}