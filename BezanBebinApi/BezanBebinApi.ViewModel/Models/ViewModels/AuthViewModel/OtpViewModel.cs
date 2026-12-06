using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;

namespace BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
public class OtpViewModel
{
    //[PhonenumberValidation]
    public string PhoneNumber { get; set; }

    //[EmailValidation]
    public string Email { get; set; }

    public VerifyByTypeEnum verifyByType { get; set; }
}