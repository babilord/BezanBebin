using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Newtonsoft.Json;
using System.Net.Http.Json;

namespace BezanBebinUi.Services
{
    public class CountryService
    {
        private readonly HttpClient _http;

        public CountryService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CountryResultViewModel>> GetCountrys(int page = 1, int perPage = 10, string search = "")
        {
            List<CountryResultViewModel> ret = new List<CountryResultViewModel>(); 
            var url = $"api/v1/country/List?Page={page}&PerPage={perPage}{(!string.IsNullOrEmpty(search) ? $"&Search={search}" : "")}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                var resultList = JsonConvert.DeserializeObject<ResultListViewModel>(status.MessageList.ToString());
                ret = JsonConvert.DeserializeObject<List<CountryResultViewModel>>(resultList.Data.ToString());
            }
            return ret;


        }

        public async Task<CountryRequestViewModel?> GetCountryById(int id)
        {
            CountryRequestViewModel ret = new CountryRequestViewModel();
            var url = $"api/v1/country/Get?id={id}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                ret = JsonConvert.DeserializeObject<CountryRequestViewModel>(status.MessageList.ToString());
            }
            return ret;
        }

        public async Task<HttpResponseMessage> CreateOrUpdateCountry(MultipartFormDataContent content)
        {
            return await _http.PostAsync("api/v1/country/CreateOrUpdate", content);
        }

        public async Task DeleteCountry(int id)
        {
            await _http.DeleteAsync($"api/v1/country/Delete?id={id}");
        }
    }
}
