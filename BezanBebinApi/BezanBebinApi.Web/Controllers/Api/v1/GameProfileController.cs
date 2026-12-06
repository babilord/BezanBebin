using AutoMapper;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/gameprofile")]
[Authorize(Roles = "Admin")]
public class GameProfileController : ControllerBase
{
    private readonly GameProfileRepository _gameProfileRepository;
    private readonly IMapper _mapper;
    string userId = "";

    public GameProfileController(GameProfileRepository gameProfileRepository,
        IMapper mapper)
    {
        _gameProfileRepository = gameProfileRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
    }

    [HttpGet(nameof(List))]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        List<Expression<Func<GameProfile, object>>> joins = new List<Expression<Func<GameProfile, object>>>();
        joins.Add(x => x.User);
        joins.Add(x => x.GameList);
        var query = _gameProfileRepository.Queryable(joins, x => x.CreatedBy == userId);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.User.UserName.ToLower().Contains(model.Search.ToLower()) ||
            x.GameList.Name.ToLower().Contains(model.Search.ToLower()));
        }
        IList<GameProfile> resultList = await _gameProfileRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);
        List<GameProfileResultViewModel> reponseList = new List<GameProfileResultViewModel>();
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
    public async Task<IActionResult> CreateOrUpdate([FromForm] GameProfileRequestViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameProfile gameprofile = new GameProfile();

        if (ModelState.IsValid)
        {
            // create code
            if (!model.Id.HasValue || model.Id.Value == 0)
            {

                gameprofile = new GameProfile();
                gameprofile = _mapper.Map(model, gameprofile);
                gameprofile.CreatedBy = userId;
                gameprofile.UserId = userId;

                var status = await _gameProfileRepository.Create(gameprofile);
                if (status)
                {

                    result.MessageList = new { Id = gameprofile.Id };
                    result.Message = "Create Success";
                    result.Status = ResultStatusEnum.Success;
                }
            }
            // update code
            else
            {
                gameprofile = await _gameProfileRepository.FindByCondition(x => x.Id == model.Id && x.CreatedBy == userId);
                if (gameprofile != null)
                {
                    gameprofile = _mapper.Map(model, gameprofile);
                    gameprofile.ModifiedBy = userId;
                    var status = await _gameProfileRepository.Update(gameprofile);
                    if (status)
                    {
                        result.MessageList = new { Id = gameprofile.Id };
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

        List<Expression<Func<GameProfile, object>>> joins = new List<Expression<Func<GameProfile, object>>>();
        joins.Add(x => x.User);
        joins.Add(x => x.GameList);
        var gameprofile = await _gameProfileRepository.FindByCondition(joins, x => x.Id == id && x.CreatedBy == userId);
        if (gameprofile != null)
        {
            GameProfileResultViewModel model = new GameProfileResultViewModel();
            model = _mapper.Map(gameprofile, model);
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
        var category = await _gameProfileRepository.FindByCondition(c => c.Id == id);
        if (category != null)
        {
            result.Message = "Category not deleted, try again";
            _gameProfileRepository.SoftDelete(category);
            result.Message = "GameProfile deleted successfully";
            result.Status = ResultStatusEnum.Success;
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

}