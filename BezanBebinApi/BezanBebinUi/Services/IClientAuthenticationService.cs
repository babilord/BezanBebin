using BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
using System.Threading.Tasks;

namespace BezanBebinUi.Services
{
    public interface IClientAuthenticationService
    {
        Task<ResultViewModel> LoginAsync(LoginViewModel userFromAuthentication);
        Task LogoutAsync();
        Task<ResultViewModel> IsLoginAsync(string username, string token);
        Task<UserResultViewModel> getUserDetail();
        //Task<RegisterationResponseDTO> RegisterUserAsync(UserRequestDTO userForRegisteration);
    }
}