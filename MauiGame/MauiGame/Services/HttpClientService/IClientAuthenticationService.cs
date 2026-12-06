using MauiGame.Models.ViewModels.AuthViewModel;
using MauiGame.Models.ViewModels.Global;
using MauiGame.Models.ViewModels.UserViewModel;
using System.Threading.Tasks;

namespace MauiGame.Services.HttpClientService
{
    public interface IClientAuthenticationService
    {
        Task<ResultViewModel> LoginAsync(LoginViewModel userFromAuthentication);
        Task LogoutAsync();
        Task<ResultViewModel> IsLoginAsync(string username, string token);
        Task<UserResultViewModel> getUserDetail();
        Task<ResultViewModel> UpdateProfile(UserRequestViewModel input);

        Task<ResultViewModel> SendOtp(OtpViewModel data);

        Task<ResultViewModel> SignUp(SignUpViewModel data);
    }
}