using Newtonsoft.Json;
using System.Net.Http.Json;
using BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinUi.Services
{
    public class GameListService
    {
        private readonly HttpClient _http;

        public GameListService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<GameListResultViewModel>> GetGameLists(int page = 1, int perPage = 10, string search = "")
        {
            List<GameListResultViewModel> ret = new List<GameListResultViewModel>(); 
            var url = $"api/v1/gamelist/List?Page={page}&PerPage={perPage}{(!string.IsNullOrEmpty(search) ? $"&Search={search}" : "")}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                var resultList = JsonConvert.DeserializeObject<ResultListViewModel>(status.MessageList.ToString());
                ret = JsonConvert.DeserializeObject<List<GameListResultViewModel>>(resultList.Data.ToString());
            }
            return ret;


        }

        public async Task<GameListRequestViewModel?> GetGameListById(long id)
        {
            GameListRequestViewModel ret = new GameListRequestViewModel();
            var url = $"api/v1/gamelist/Get?id={id}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                ret = JsonConvert.DeserializeObject<GameListRequestViewModel>(status.MessageList.ToString());
            }
            return ret;
        }

        public async Task<HttpResponseMessage> CreateOrUpdateGameList(MultipartFormDataContent content)
        {
            return await _http.PostAsync("api/v1/gamelist/CreateOrUpdate", content);
        }

        public async Task DeleteGameList(long id)
        {
            await _http.DeleteAsync($"api/v1/gamelist/Delete?id={id}");
        }
    }
}
