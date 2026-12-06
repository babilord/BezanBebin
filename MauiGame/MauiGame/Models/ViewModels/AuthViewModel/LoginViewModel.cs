using MauiGame.Models.Enums.AuthEnum;
using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.ViewModels.AuthViewModel;
public class LoginViewModel
{
    [Required]
    public string UserName { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public SignInTypeEnum SignInType { get; set; }
}