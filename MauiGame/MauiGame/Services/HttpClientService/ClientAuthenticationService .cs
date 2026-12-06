using BezanBebinUi.Utils;
using MauiGame.Models;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.AuthViewModel;
using MauiGame.Models.ViewModels.Global;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MauiGame.Services.HttpClientService;

public class ClientAuthenticationService : IClientAuthenticationService
{
    private readonly ILocalStorageService _localStorage;
    private readonly IAuthenticationStateManager _authManager;
    private readonly HttpClient _client;
    readonly GameingApiService _gameingApiService;
    readonly BaseSqliteService<UserResultViewModel> _sqliteServiceUser;
    readonly BaseSqliteService<GameProfileResultViewModel> _sqliteServiceGameProfile;

    public ClientAuthenticationService(
        ILocalStorageService localStorage,
        IAuthenticationStateManager authManager,
        HttpClient client,
        GameingApiService gameingApiService,
        BaseSqliteService<UserResultViewModel> sqliteServiceUser,
        BaseSqliteService<GameProfileResultViewModel> sqliteServiceGameProfile)
    {
        _localStorage = localStorage;
        _authManager = authManager;
        _client = client;
        if (_client.BaseAddress == null)
        {
            _client.BaseAddress = new Uri(AppSettings.BaseAPIUrl);
            _client.DefaultRequestHeaders.Add("User-Agent", "MauiApp.Client 1.0");
            /*if (OperatingSystem.IsWindows())
            {
                _client.DefaultRequestHeaders.Add("platform", "windows");
            }
            else if (OperatingSystem.IsAndroid())
            {
                _client.DefaultRequestHeaders.Add("platform", "android");
            }*/
        }
        _gameingApiService = gameingApiService;
        _sqliteServiceUser = sqliteServiceUser;
        _sqliteServiceGameProfile = sqliteServiceGameProfile;
    }

    public async Task<ResultViewModel> LoginAsync(LoginViewModel input)
    {
        ResultViewModel? result = null;
        var response = await _client.PostAsJsonAsync($"api/v1/auth/SignIn", input);
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
            var token = JsonConvert.DeserializeObject<TokenViewModel>(result!.MessageList.ToString() ?? "");
            if (token == null || string.IsNullOrEmpty(token.accessToken))
            {
                result = new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Login failed." };
            }
            else
            {
                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.accessToken);
                await _localStorage.SetItemAsync(ConstantKeys.LocalToken, token.accessToken);

                var uri = new UriBuilderExt(new Uri(_client.BaseAddress, "api/v1/user/getUserByUsername")).AddParameter("username", input.UserName).Uri;

                response = await _client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                    var user = JsonConvert.DeserializeObject<UserResultViewModel>(result!.MessageList.ToString() ?? "");
                    await _localStorage.SetItemAsync(ConstantKeys.LocalUserDetails, user);
                }
                else
                {
                    uri = new UriBuilderExt(new Uri(_client.BaseAddress, "api/v1/user/GetUserByPhoneNumber")).AddParameter("phone", input.UserName).Uri;

                    response = await _client.GetAsync(uri);
                    if (response.IsSuccessStatusCode)
                    {
                        result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                        var user = JsonConvert.DeserializeObject<UserResultViewModel>(result!.MessageList.ToString() ?? "");
                        await _localStorage.SetItemAsync(ConstantKeys.LocalUserDetails, user);
                    }
                }

                await _authManager.NotifyUserLoggedInAsync(token.accessToken);

                result.IsAuthSuccessful = true;
                result.Token = token.accessToken;
            }
        }
        else
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>()
                     ?? new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Login failed." };
        }

        return result;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync(ConstantKeys.LocalToken);
        await _localStorage.RemoveItemAsync(ConstantKeys.LocalUserDetails);
        _client.DefaultRequestHeaders.Authorization = null;

        _authManager.NotifyUserLogout();
    }

    public async Task<ResultViewModel> IsLoginAsync(string username, string token)
    {
        try
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = _client.GetAsync($"api/v1/user/getUserByUsername?username={username}").GetAwaiter().GetResult();

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    //var data = await response.Content.ReadFromJsonAsync<ResultViewModel>();
                    var responseString = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<ResultViewModel>(responseString);

                    return data ?? new ResultViewModel
                    {
                        Message = "پاسخ نامعتبر از سرور دریافت شد.",
                        Status = ResultStatusEnum.Error
                    };
                }
                catch (Exception jsonEx)
                {
                    Debug.WriteLine("JSON ERROR: " + jsonEx.Message);
                    return new ResultViewModel
                    {
                        Message = "مشکل در پردازش اطلاعات دریافتی از سرور",
                        Status = ResultStatusEnum.Error
                    };
                }
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                Debug.WriteLine("401 Unauthorized");
                await LogoutAsync();
                return new ResultViewModel
                {
                    Message = "دسترسی غیرمجاز. لطفاً دوباره وارد شوید.",
                    Status = ResultStatusEnum.Error
                };
            }
            else
            {
                Debug.WriteLine($"HTTP ERROR: {(int)response.StatusCode} {response.ReasonPhrase}");
                return new ResultViewModel
                {
                    Message = $"خطا از سمت سرور: {(int)response.StatusCode} {response.ReasonPhrase}",
                    Status = ResultStatusEnum.Error
                };
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine("GENERAL ERROR: " + ex.Message);
            return new ResultViewModel
            {
                Message = "خطای غیرمنتظره هنگام بررسی ورود",
                Status = ResultStatusEnum.Error
            };
        }
    }

    public async Task<UserResultViewModel> getUserDetail()
    {
        try
        {
            var json = await _localStorage.GetItemAsync<string>(ConstantKeys.LocalUserDetails);
            return JsonConvert.DeserializeObject<UserResultViewModel>(json);
        }
        catch
        {
            return null;
        }
    }

    public async Task<ResultViewModel> UpdateProfile(UserRequestViewModel input)
    {
        ResultViewModel? result = null;
        var token = _localStorage.GetItemAsync<string>(ConstantKeys.LocalToken).GetAwaiter().GetResult();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.PostAsJsonAsync($"api/v1/user/Update", input);
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
            var user = JsonConvert.DeserializeObject<UserResultViewModel>(result!.MessageList.ToString() ?? "");

            if (user != null)
            {
                await _localStorage.SetItemAsync(ConstantKeys.LocalUserDetails, user);
                await _sqliteServiceUser.ClearAsync();
                await _sqliteServiceUser.AddAsync(user);

                var profile = await _gameingApiService.GetProfile();
                if (profile != null)
                {
                    await _sqliteServiceGameProfile.ClearAsync();
                    await _sqliteServiceGameProfile.AddAsync(profile);
                }
            }
            else
            {
                result = new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Update Profile failed." };
            }

        }
        else
        {
            result = new ResultViewModel { Status = ResultStatusEnum.Error, Message = "Update Profile failed." };
        }

        return result;
    }

    public async Task<ResultViewModel> SendOtp(OtpViewModel data)
    {
        _client.DefaultRequestHeaders.Authorization = null;
        ResultViewModel result = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "Error"
        };

        var response = _client.PostAsJsonAsync($"api/v1/auth/Otp", data).GetAwaiter().GetResult();
        //_client.DefaultRequestHeaders.Remove("Content-Type");
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        else if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        return result;
    }

    public async Task<ResultViewModel> SignUp(SignUpViewModel data)
    {
        _client.DefaultRequestHeaders.Authorization = null;
        ResultViewModel result = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "Error"
        };

        var response = _client.PostAsJsonAsync($"api/v1/auth/SignUp", data).GetAwaiter().GetResult();
        //_client.DefaultRequestHeaders.Remove("Content-Type");
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        else if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        return result;
    }
}
