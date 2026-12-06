using AutoMapper;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/gamelist")]
[Authorize(Roles = "Admin")]
public class GameListController : ControllerBase
{
    private readonly GameListRepository _gameListRepository;
    private readonly IMapper _mapper;
    string userId = "";

    public GameListController(GameListRepository gameListRepository,
        IMapper mapper)
    {
        _gameListRepository = gameListRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
    }

    [HttpGet(nameof(List))]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        List<Expression<Func<GameList, object>>> joins = new List<Expression<Func<GameList, object>>>();
        joins.Add(x => x.User);
        var query = _gameListRepository.Queryable(joins, x => x.CreatedBy == userId);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.Name.ToLower().Contains(model.Search.ToLower()));
        }
        IList<GameList> resultList = await _gameListRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);
        List<GameListResultViewModel> reponseList = new List<GameListResultViewModel>();
        reponseList = _mapper.Map(resultList, reponseList);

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
    public async Task<IActionResult> CreateOrUpdate([FromForm] GameListRequestViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameList gamelist = new GameList();

        if (ModelState.IsValid)
        {
            // create code
            if (!model.Id.HasValue || model.Id.Value == 0)
            {

                gamelist = new GameList();
                gamelist = _mapper.Map(model, gamelist);
                gamelist.CreatedBy = userId;
                gamelist.UserId = userId;

                var status = await _gameListRepository.Create(gamelist);
                if (status)
                {

                    result.MessageList = new { Id = gamelist.Id };
                    result.Message = "Create Success";
                    result.Status = ResultStatusEnum.Success;
                }
            }
            // update code
            else
            {
                gamelist = await _gameListRepository.FindByCondition(x => x.Id == model.Id && x.CreatedBy == userId);
                if (gamelist != null)
                {
                    string mimeType = gamelist.ContentType;
                    string imageBase64 = gamelist.ImageBase64;
                    gamelist = _mapper.Map(model, gamelist);
                    if (gamelist.ContentType == "0" && gamelist.ImageBase64 == "0")
                    {
                        gamelist.ImageBase64 = imageBase64;
                        gamelist.ContentType = mimeType;
                    }
                    gamelist.ModifiedBy = userId;

                    var status = await _gameListRepository.Update(gamelist);
                    if (status)
                    {
                        result.MessageList = new { Id = gamelist.Id };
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
    public async Task<IActionResult> Get(long id)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Product not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<GameList, object>>> joins = new List<Expression<Func<GameList, object>>>();
        joins.Add(x => x.User);
        var gamelist = await _gameListRepository.FindByCondition(joins, x => x.Id == id && x.CreatedBy == userId);
        if (gamelist != null)
        {
            GameListResultViewModel model = new GameListResultViewModel();
            model = _mapper.Map(gamelist, model);
            result.Message = nameof(ResultStatusEnum.Success);
            result.Status = ResultStatusEnum.Success;
            result.MessageList = model;
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpDelete(nameof(Delete))]
    public async Task<IActionResult> Delete(long id)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Category not found",
            Status = ResultStatusEnum.Error
        };
        var userId = User.Identity!.Name;
        var category = await _gameListRepository.FindByCondition(c => c.Id == id);
        if (category != null)
        {
            result.Message = "Category not deleted, try again";
            _gameListRepository.SoftDelete(category);
            result.Message = "GameList deleted successfully";
            result.Status = ResultStatusEnum.Success;
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

}