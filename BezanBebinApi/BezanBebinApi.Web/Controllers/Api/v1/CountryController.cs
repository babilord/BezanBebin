using System.Linq.Expressions;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/country")]
[Authorize(Roles = "Admin")]
public class CountryController : ControllerBase
{
    private readonly CountryRepository _countryRepository;
    private readonly IMapper _mapper;
    //private readonly IS3ServiceAws _s3Service;
    private readonly FileExplorerRepository _fileExplorerRepository;
    string userId = "";
    public CountryController(CountryRepository countryRepository,
        IMapper mapper,
        //IS3ServiceAws s3Service,
        FileExplorerRepository fileExplorerRepository)
    {
        _countryRepository = countryRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
        _fileExplorerRepository = fileExplorerRepository;
    }
    [HttpGet(nameof(List))]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        List<Expression<Func<Country, object>>> joins = new List<Expression<Func<Country, object>>>();
        joins.Add(x => x.ParentCountry);
        joins.Add(x => x.StateList);

        var query = _countryRepository.Queryable(joins, x => x.ParentId == null);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.Name.ToLower().Contains(model.Search.ToLower()));
        }
        IList<Country> resultList = await _countryRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);
        List<CountryResultViewModel> reponseList = new List<CountryResultViewModel>();
        reponseList = _mapper.Map(resultList, reponseList);

        var options = new JsonSerializerOptions
        {
            IgnoreReadOnlyFields = true,
            IgnoreReadOnlyProperties = true,
            MaxDepth = 1
        };

        ResultViewModel result = new ResultViewModel()
        {
            Status = reponseList.Count > 0 ? ResultStatusEnum.Success : ResultStatusEnum.DataNotFound,
            Message = reponseList.Count > 0 ? nameof(ResultStatusEnum.Success) : nameof(ResultStatusEnum.DataNotFound),
            MessageList = new ResultListViewModel()
            {
                QueryString = model,
                Data = reponseList
            }
        };


        return Ok(result);
    }

    [HttpPost(nameof(CreateOrUpdate))]
    public async Task<IActionResult> CreateOrUpdate([FromForm] CountryRequestViewModel model)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        Country country = new Country();
        userId = User.Identity!.Name;
        if (ModelState.IsValid)
        {
            // create code
            if (!model.Id.HasValue || model.Id.Value == 0)
            {
                country = new Country();
                country = _mapper.Map(model, country);
                country.CreatedBy = userId;
                country.UserId = userId;


                var status = await _countryRepository.Create(country);
                if (status)
                {
                    result.MessageList = new { Id = country.Id };
                    result.Message = "Create Success";
                    result.Status = ResultStatusEnum.Success;
                }
            }
            // update code
            else
            {
                country = await _countryRepository.FindByCondition(x => x.Id == model.Id);
                if (country != null)
                {
                    country = _mapper.Map(model, country);
                    country.ModifiedBy = userId;
                    if (country.UserId.IsNullOrEmpty())
                    {
                        country.UserId = userId;
                    }


                    var status = await _countryRepository.Update(country);
                    if (status)
                    {
                        result.MessageList = new { Id = country.Id };
                        result.Message = "Update Success";
                        result.Status = ResultStatusEnum.Success;
                    }
                }
            }
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet(nameof(Get))]
    public async Task<IActionResult> Get(int id)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Country not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<Country, object>>> joins = new List<Expression<Func<Country, object>>>();
        joins.Add(x => x.ParentCountry);
        joins.Add(x => x.StateList);
        var country = await _countryRepository.FindByCondition(joins, x => x.Id == id);
        if (country != null)
        {
            CountryResultViewModel model = new CountryResultViewModel();
            model = _mapper.Map(country, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }



        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpDelete(nameof(Delete))]
    public async Task<IActionResult> Delete(int id)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Country not found",
            Status = ResultStatusEnum.Error
        };
        var userId = User.Identity!.Name;
        var country = await _countryRepository.FindByCondition(c => c.Id == id);
        if (country != null)
        {
            _countryRepository.SoftDelete(country);
            result.Message = "Country deleted successfully";
            result.Status = ResultStatusEnum.Success;
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

}