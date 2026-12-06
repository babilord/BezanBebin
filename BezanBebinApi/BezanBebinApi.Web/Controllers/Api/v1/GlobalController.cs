using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using AutoMapper;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/global")]
[Authorize]
public class GlobalController : ControllerBase
{
	private readonly IWebHostEnvironment _webHostEnvironment;
	private readonly CategoryRepository _categoryRepository;
	private readonly CountryRepository _countryRepository;
	private readonly IMapper _mapper;
	string userId = "";

	public GlobalController(IWebHostEnvironment webHostEnvironment, IMapper mapper,
		CategoryRepository categoryRepository,
		CountryRepository countryRepository)
	{
		_webHostEnvironment = webHostEnvironment;
		_mapper = mapper;
		_categoryRepository = categoryRepository;
		_countryRepository = countryRepository;
	}

	[HttpPost(nameof(CountryList))]
	public async Task<IActionResult> CountryList()
	{
		IList<Country> resultList = await _countryRepository.FindListByCondition(x => x.ParentId == null && x.IsActive);
		List<CountryGlobalResultViewModel> reponseList = new List<CountryGlobalResultViewModel>();
		reponseList = _mapper.Map(resultList, reponseList);

		ResultViewModel result = new ResultViewModel()
		{
			Status = reponseList.Count > 0 ? ResultStatusEnum.Success : ResultStatusEnum.DataNotFound,
			Message = reponseList.Count > 0 ? nameof(ResultStatusEnum.Success) : nameof(ResultStatusEnum.DataNotFound),
			MessageList = new ResultListViewModel()
			{
				QueryString = null,
				Data = reponseList
			}
		};
		return Ok(result);
	}

	[HttpPost(nameof(StateCountryList))]
	public async Task<IActionResult> StateCountryList(int Id)
	{
		IList<Country> resultList = await _countryRepository.FindListByCondition(x => x.ParentId == Id && x.IsActive);
		List<CountryGlobalResultViewModel> reponseList = new List<CountryGlobalResultViewModel>();
		reponseList = _mapper.Map(resultList, reponseList);

		ResultViewModel result = new ResultViewModel()
		{
			Status = reponseList.Count > 0 ? ResultStatusEnum.Success : ResultStatusEnum.DataNotFound,
			Message = reponseList.Count > 0 ? nameof(ResultStatusEnum.Success) : nameof(ResultStatusEnum.DataNotFound),
			MessageList = new ResultListViewModel()
			{
				QueryString = null,
				Data = reponseList
			}
		};
		return Ok(result);
	}

	[HttpPost(nameof(CountryStateList))]
	public async Task<IActionResult> CountryStateList(int? CountryId)
	{
		IList<Country> resultList = await _countryRepository.FindListByCondition(x => x.StateList, x => x.Id == (CountryId.HasValue ? CountryId.Value : 0) && x.IsActive);
		List<CountryStateResultViewModel> reponseList = new List<CountryStateResultViewModel>();
		reponseList = _mapper.Map(resultList, reponseList);

		ResultViewModel result = new ResultViewModel()
		{
			Status = reponseList.Count > 0 ? ResultStatusEnum.Success : ResultStatusEnum.DataNotFound,
			Message = reponseList.Count > 0 ? nameof(ResultStatusEnum.Success) : nameof(ResultStatusEnum.DataNotFound),
			MessageList = new ResultListViewModel()
			{
				QueryString = null,
				Data = reponseList
			}
		};
		return Ok(result);
	}


}