using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Newtonsoft.Json;
using System.Net.Http.Json;

namespace BezanBebinUi.Services
{
    public class CategoryService
    {
        private readonly HttpClient _http;

        public CategoryService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CategoryResultViewModel>> GetCategories(int page = 1, int perPage = 10, string search = "")
        {
            List<CategoryResultViewModel> ret = new List<CategoryResultViewModel>(); 
            var url = $"api/v1/category/List?Page={page}&PerPage={perPage}{(!string.IsNullOrEmpty(search) ? $"&Search={search}" : "")}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                var resultList = JsonConvert.DeserializeObject<ResultListViewModel>(status.MessageList.ToString());
                ret = JsonConvert.DeserializeObject<List<CategoryResultViewModel>>(resultList.Data.ToString());
            }
            return ret;


        }

        public async Task<CategoryRequestViewModel?> GetCategoryById(long id)
        {
            CategoryRequestViewModel ret = new CategoryRequestViewModel();
            var url = $"api/v1/category/Get?id={id}";
            var status = await _http.GetFromJsonAsync<ResultViewModel>(url);
            if (status.Status == ResultStatusEnum.Success)
            {
                ret = JsonConvert.DeserializeObject<CategoryRequestViewModel>(status.MessageList.ToString());
            }
            return ret;
        }

        public async Task<HttpResponseMessage> CreateOrUpdateCategory(MultipartFormDataContent content)
        {
            return await _http.PostAsync("api/v1/category/CreateOrUpdate", content);
        }

        public async Task DeleteCategory(long id)
        {
            await _http.DeleteAsync($"api/v1/category/Delete?id={id}");
        }
    }
}
