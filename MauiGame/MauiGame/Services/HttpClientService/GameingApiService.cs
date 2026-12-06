using BezanBebinUi.Utils;
using MauiGame.Models;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.AuthViewModel;
using MauiGame.Models.ViewModels.Global;
using MauiGame.Models.ViewModels.StageViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MauiGame.Services.HttpClientService;

public class GameingApiService
{
    private readonly ILocalStorageService _localStorage;
    private readonly IAuthenticationStateManager _authManager;
    private readonly HttpClient _client;
    string token = string.Empty;

    public GameingApiService(
        ILocalStorageService localStorage,
        IAuthenticationStateManager authManager,
        HttpClient client)
    {
        _localStorage = localStorage;
        _authManager = authManager;
        _client = client;
        if (_client.BaseAddress == null)
        {
            _client.BaseAddress = new Uri(AppSettings.BaseAPIUrl);
            _client.DefaultRequestHeaders.Add("User-Agent", "MauiApp.Client 1.0");
        }
        token = _localStorage.GetItemAsync<string>(ConstantKeys.LocalToken).GetAwaiter().GetResult();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
       
    }

    public async Task<ResultViewModel> CreateProfile()
    {
        await getToken();
        ResultViewModel? result = null;
        var response = _client.GetAsync($"api/v1/gameing/CreateProfile").GetAwaiter().GetResult();
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        else
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>()
                     ?? new ResultViewModel { Status = ResultStatusEnum.Error, Message = "get failed." };
        }

        return result;
    }

    public async Task<GameProfileResultViewModel> GetProfile()
    {
        await getToken();
        ResultViewModel? result = null;
        GameProfileResultViewModel? gameProfile = null;
        var response = _client.GetAsync($"api/v1/gameing/GetProfile").GetAwaiter().GetResult();
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
            gameProfile = JsonConvert.DeserializeObject<GameProfileResultViewModel>(result.MessageList.ToString());
        }

        return gameProfile;
    }

    public async Task<List<StageResultViewModel>> Stages()
    {
        await getToken();
        List<StageResultViewModel> result = new List<StageResultViewModel> { new StageResultViewModel() };
        ResultViewModel? responseModel = null;
        var response = _client.GetAsync($"api/v1/gameing/Stages?Page=1&PerPage=200").GetAwaiter().GetResult();
        if (response.IsSuccessStatusCode)
        {
            responseModel = await response.Content.ReadFromJsonAsync<ResultViewModel>();
            if (responseModel.Status == ResultStatusEnum.Success)
            {
                var resultList = JsonConvert.DeserializeObject<ResultListViewModel>(responseModel.MessageList.ToString());
                result = JsonConvert.DeserializeObject<List<StageResultViewModel>>(resultList.Data.ToString());

            }
        }

        return result;
    }

    public async Task<ResultViewModel> Answer(GameProfileAnswerRequestViewModel data)
    {
        await getToken();
        ResultViewModel result = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "Error"
        };
        //_client.DefaultRequestHeaders.Add("Content-Type", "application/json");
        var response = _client.PostAsJsonAsync($"api/v1/gameing/Answer",data).GetAwaiter().GetResult();
        //_client.DefaultRequestHeaders.Remove("Content-Type");
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        return result;
    }

    public async Task<ResultViewModel> RejectStage(GameProfileAnswerRequestViewModel data)
    {
        await getToken();
        ResultViewModel result = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "Error"
        };
        data.Answer = "-";
        //_client.DefaultRequestHeaders.Add("Content-Type", "application/json");
        var response = _client.PostAsJsonAsync($"api/v1/gameing/RejectStage", data).GetAwaiter().GetResult();
        //_client.DefaultRequestHeaders.Remove("Content-Type");
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        return result;
    }

    public async Task<ResultViewModel> HelpForStage(GameProfileAnswerRequestViewModel data)
    {
        await getToken();
        ResultViewModel result = new ResultViewModel()
        {
            Status = ResultStatusEnum.Error,
            Message = "Error"
        };
        data.Answer = "-";
        //_client.DefaultRequestHeaders.Add("Content-Type", "application/json");
        var response = _client.PostAsJsonAsync($"api/v1/gameing/HelpForStage", data).GetAwaiter().GetResult();
        //_client.DefaultRequestHeaders.Remove("Content-Type");
        if (response.IsSuccessStatusCode)
        {
            result = await response.Content.ReadFromJsonAsync<ResultViewModel>();
        }
        return result;
    }

    private async Task getToken()
    {
        token = _localStorage.GetItemAsync<string>(ConstantKeys.LocalToken).GetAwaiter().GetResult();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
