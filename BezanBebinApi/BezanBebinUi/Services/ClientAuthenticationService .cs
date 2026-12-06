using BezanBebinApi.ViewModel.Models;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
using BezanBebinUi.Utils;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BezanBebinUi.Services
{
    public class ClientAuthenticationService : IClientAuthenticationService
    {
        private readonly HttpClient _client;
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _navigationManager;
        private readonly AuthenticationStateProvider _authStateProvider;

        public ClientAuthenticationService(HttpClient client,
            ILocalStorageService localStorage,
            NavigationManager navigationManager,
            AuthenticationStateProvider authStateProvider)
        {
            _client = client;
            _localStorage = localStorage;
            _navigationManager = navigationManager;
            _authStateProvider = authStateProvider;
        }

        public async Task<ResultViewModel> LoginAsync(LoginViewModel input)
        {
            ResultViewModel? result = null;
            var response = await _client.PostAsJsonAsync($"api/v1/auth/SignIn", input);
            if (response.IsSuccessStatusCode)
            {
                result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                var token = JsonConvert.DeserializeObject<TokenViewModel>(result!.MessageList.ToString() ?? "");
                if (token == null || (token != null && string.IsNullOrEmpty(token.accessToken)))
                {
                    result = new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Login failed." };
                }
                else
                {
                    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token!.accessToken);
                    await _localStorage.SetItemAsync(ConstantKeys.LocalToken, token.accessToken);
                    var httpClientBaseAddress = _client.GetBaseAddressUri();
                    var uri = new UriBuilderExt(new Uri(httpClientBaseAddress,$"api/v1/user/getUserByUsername"))
                              .AddParameter("username", input.UserName)
                              .Uri;
                    response = await _client.GetAsync(uri);
                    if (response.IsSuccessStatusCode)
                    {
                        result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                        var user = JsonConvert.DeserializeObject<UserResultViewModel>(result!.MessageList.ToString() ?? "");
                        await _localStorage.SetItemAsync(ConstantKeys.LocalUserDetails, user);

                    }

                    await ((ClientAuthenticationStateProvider)_authStateProvider).NotifyUserLoggedInAsync(token.accessToken);

                    result.IsAuthSuccessful = true;
                    result.Token = token.accessToken;
                }
            }
            else
            {
                result = await response.Content.ReadFromJsonAsync<ResultViewModel>() ?? new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Login failed." };
            }

            
            return result;
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync(ConstantKeys.LocalToken);
            await _localStorage.RemoveItemAsync(ConstantKeys.LocalUserDetails);
            _client.DefaultRequestHeaders.Authorization = null;

            ((ClientAuthenticationStateProvider)_authStateProvider).NotifyUserLogout();
        }

        public async Task<ResultViewModel> IsLoginAsync(string username, string token)
        {
            ResultViewModel? result = null;

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);
            var response = await _client.GetAsync($"{_client.GetBaseAddressUri()}api/v1/user/getUserByUsername?username={username}");
            if (response.IsSuccessStatusCode)
            {
                result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                return result;

            }
            else
            {
                await LogoutAsync();

                return new ResultViewModel
                {
                    Message = "Error",
                    Status = ResultStatusEnum.Error
                };
            }
        }


        public async Task<UserResultViewModel> getUserDetail()
        {
            try
            {
                return JsonConvert.DeserializeObject<UserResultViewModel>(await _localStorage.GetItemAsStringAsync(ConstantKeys.LocalUserDetails));
            }
            catch (Exception)
            {

                return null;
            }
        }


        /*public async Task<RegisterationResponseDTO> RegisterUserAsync(UserRequestDTO userForRegisteration)
        {
            var response = await _client.PostAsJsonAsync("api/account/signup", userForRegisteration);
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RegisterationResponseDTO>(responseContent);

            if (response.IsSuccessStatusCode)
            {
                return new RegisterationResponseDTO { IsRegisterationSuccessful = true };
            }
            else
            {
                return result;
            }
        }*/

    }
}
