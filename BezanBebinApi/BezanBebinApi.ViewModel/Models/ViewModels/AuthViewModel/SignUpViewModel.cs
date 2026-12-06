using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
public class SignUpViewModel
{
    //[Required]
    [EmailValidation]
    public string? Email { get; set; }

    //[Required]
    public string? FirstName { get; set; }

    //[Required]
    public string? LastName { get; set; }

    //[Required]
    [UserNameValidation]
    public string? UserName { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public string PasswordComfirm { get; set; }

    [Required]
    [PhonenumberValidation]
    public string PhoneNumber { get; set; }

    [Required]
    public string OtpCode { get; set; }

    [Required]
    public VerifyByTypeEnum verifyByType { get; set; }
}