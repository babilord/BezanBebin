using Newtonsoft.Json;
using System.Net.Http.Json;
using BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinUi.Services
{
    public class StageService
    {
        private readonly HttpClient _http;

        public StageService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<StageResultViewModel>> GetStages(int page = 1, int perPage = 10, string search = "")
        {
            List<StageResultViewModel> ret = new List<StageResultViewModel>(); 
            var url = $"api/v1/stage/List?Page={page}&PerPage={perPage}{(!string.IsNullOrEmpty(search) ? $"&Search={search}" : "")}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                var resultList = JsonConvert.DeserializeObject<ResultListViewModel>(status.MessageList.ToString());
                ret = JsonConvert.DeserializeObject<List<StageResultViewModel>>(resultList.Data.ToString());
            }
            return ret;


        }

        public async Task<StageRequestViewModel?> GetStageById(long id)
        {
            StageRequestViewModel ret = new StageRequestViewModel();
            var url = $"api/v1/stage/Get?id={id}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                ret = JsonConvert.DeserializeObject<StageRequestViewModel>(status.MessageList.ToString());
            }
            return ret;
        }

        public async Task<HttpResponseMessage> CreateOrUpdateStage(MultipartFormDataContent content)
        {
            return await _http.PostAsync("api/v1/stage/CreateOrUpdate", content);
        }

        public async Task DeleteStage(long id)
        {
            await _http.DeleteAsync($"api/v1/stage/Delete?id={id}");
        }
    }
}
