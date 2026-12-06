using AutoMapper;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.DAL.Model.SqlModels;
using BezanBebinApi.DAL.SqlRepositories;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using System.Text.Json;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/user")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly AppUserRepository _appUserRepository;
    private readonly IMapper _mapper;
    //private readonly IS3ServiceAws _s3Service;
    private readonly FileExplorerRepository _fileExplorerRepository;
    string userId = "";
    public UserController(AppUserRepository appUserRepository,
        IMapper mapper,
        //IS3ServiceAws s3Service,
        FileExplorerRepository fileExplorerRepository)
    {
        _appUserRepository = appUserRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
        _fileExplorerRepository = fileExplorerRepository;
    }

    [HttpGet(nameof(List))]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();

        var query = _appUserRepository.Queryable(joins, null);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.UserName.ToLower().Contains(model.Search.ToLower())
                || x.Email.ToLower().Contains(model.Search.ToLower())
                || x.PhoneNumber.ToLower().Contains(model.Search.ToLower()));
        }
        IList<AppUser> resultList = await _appUserRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);

        var options = new JsonSerializerOptions
        {
            IgnoreReadOnlyFields = true,
            IgnoreReadOnlyProperties = true,
            MaxDepth = 1
        };

        ResultViewModel result = new ResultViewModel()
        {
            Status = resultList.Count > 0 ? ResultStatusEnum.Success : ResultStatusEnum.DataNotFound,
            Message = resultList.Count > 0 ? nameof(ResultStatusEnum.Success) : nameof(ResultStatusEnum.DataNotFound),
            MessageList = new ResultListViewModel()
            {
                QueryString = model,
                Data = resultList
            }
        };


        return Ok(result);
    }

    [HttpGet(nameof(GetUserById))]
    public async Task<IActionResult> GetUserById(string id)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "AppUser not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();
        var user = await _appUserRepository.FindByCondition(joins, x => x.Id == id);
        if (user != null)
        {
            UserResultViewModel model = new UserResultViewModel();
            model = _mapper.Map(user, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }



        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet(nameof(GetUserByUsername))]
    public async Task<IActionResult> GetUserByUsername(string username)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "AppUser not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();
        var user = await _appUserRepository.FindByCondition(joins, x => x.UserName == username);
        if (user != null)
        {
            UserResultViewModel model = new UserResultViewModel();
            model = _mapper.Map(user, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }



        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet(nameof(GetUserByEnmail))]
    public async Task<IActionResult> GetUserByEnmail(string email)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "AppUser not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();
        var user = await _appUserRepository.FindByCondition(joins, x => x.Email.ToLower() == email.ToLower());
        if (user != null)
        {
            UserResultViewModel model = new UserResultViewModel();
            model = _mapper.Map(user, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }



        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet(nameof(GetUserByPhoneNumber))]
    public async Task<IActionResult> GetUserByPhoneNumber(string phone)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "AppUser not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();
        var user = await _appUserRepository.FindByCondition(joins, x => x.PhoneNumber.ToLower() == phone.ToLower());
        if (user != null)
        {
            UserResultViewModel model = new UserResultViewModel();
            model = _mapper.Map(user, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }



        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost(nameof(Update))]
    public async Task<IActionResult> Update([FromBody] UserRequestViewModel request)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "User not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<AppUser, object>>> joins = new List<Expression<Func<AppUser, object>>>();
        var user = await _appUserRepository.FindByCondition(joins, x => x.Id == request.Id);

        if (user != null)
        {
            if (!request.ImageUrl.IsNullOrEmpty())
                user.ImageUrl = request.ImageUrl;
            if (!request.FirstName.IsNullOrEmpty())
                user.FirstName = request.FirstName;
            if (!request.LastName.IsNullOrEmpty())
                user.LastName = request.LastName;
            var status = await _appUserRepository.Update(user);

            if (status)
            {
                UserResultViewModel model = new UserResultViewModel();
                model = _mapper.Map(user, model);
                result.Message = nameof(ResultStatusEnum.Success);
                result.Status = ResultStatusEnum.Success;
                result.MessageList = model;
            }
            else
            {
                result.Message = "User not update";
            }
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }
}