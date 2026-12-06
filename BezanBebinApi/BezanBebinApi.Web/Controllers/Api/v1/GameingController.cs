using Amazon.S3.Model;
using AutoMapper;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.Enums.StageEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/gameing")]
[Authorize]
public class GameingController : ControllerBase
{
    private readonly GameProfileRepository _gameProfileRepository;
    private readonly StageRepository _stageRepository;
    private readonly GameProfileStageRepository _gameProfileStageRepository;
    private readonly IMapper _mapper;
    string userId = "";
    long AnswerSucc = 20;
    long AnswerError = 0;
    long AnswerWithHelp = -10;
    long AnswerReject = -40;

    public GameingController(
        GameProfileRepository gameProfileRepository,
        StageRepository stageRepository,
        GameProfileStageRepository gameProfileStageRepository,
        IMapper mapper)
    {
        _gameProfileRepository = gameProfileRepository;
        _stageRepository = stageRepository;
        _gameProfileStageRepository = gameProfileStageRepository;
        _mapper = mapper;
    }

    [HttpGet(nameof(CreateProfile))]
    public async Task<IActionResult> CreateProfile()
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameProfile gameprofile = new GameProfile();



        gameprofile = await _gameProfileRepository.FindByCondition(x => x.CreatedBy == userId && x.GameListId == 1);
        if (gameprofile == null)
        {
            gameprofile = new GameProfile();
            gameprofile.CreatedBy = userId;
            gameprofile.UserId = userId;
            gameprofile.Rate = 0;
            gameprofile.GameListId = 1;

            //find first stage
            List<Expression<Func<Stage, object>>> stageJoins = new List<Expression<Func<Stage, object>>>();
            stageJoins.Add(x => x.Category.CategoryChildList);
            stageJoins.Add(x => x.Country.StateList);
            var stageQuery = _stageRepository.Queryable(stageJoins, x => x.Show);
            stageQuery = stageQuery.OrderBy(x => x.OrderBy);
            IList<Stage> firstStageList = await _stageRepository.FindListByConditionPagenation(stageQuery, 1, 1);

            gameprofile.CurrentStage = firstStageList[0].Id;
            var status = await _gameProfileRepository.Create(gameprofile);
            if (status)
            {
                result.MessageList = gameprofile.Id;
                result.Message = "Update Success";
                result.Status = ResultStatusEnum.Success;
            }
        }
        else
        {
            result.MessageList = gameprofile.Id;
            result.Message = "Ok !";
            result.Status = ResultStatusEnum.Success;
        }


        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost(nameof(Answer))]
    public async Task<IActionResult> Answer(GameProfileAnswerRequestViewModel data)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameProfile gameprofile = new GameProfile();
        GameProfileResultViewModel gameprofileResultViewModel = new GameProfileResultViewModel();


        if (ModelState.IsValid)
        {
            gameprofile = await _gameProfileRepository.FindByCondition(x => x.CreatedBy == userId && x.GameListId == 1);
            if (gameprofile != null)
            {
                var stage = await _stageRepository.FindByCondition(x => x.Id == data.StageId);
                if (stage != null)
                {

                    // for current and next stage find
                    List<Expression<Func<Stage, object>>> stageJoins = new List<Expression<Func<Stage, object>>>();
                    stageJoins.Add(x => x.Category.CategoryChildList);
                    stageJoins.Add(x => x.Country.StateList);
                    var stageQuery = _stageRepository.Queryable(stageJoins, x => x.Show);
                    IList<Stage> stages = await _stageRepository.FindListByConditionPagenation(stageQuery.Where(x => x.Id >= data.StageId).OrderBy(x => x.OrderBy), 1, 2);

                    var gameProfileStageData = new GameProfileStage
                    {
                        Coin = 0,
                        CreatedBy = userId,
                        UserId = userId,
                        NextStage = stages.Count == 2 ? stages[1].Id : 0,
                        GameProfileId = gameprofile.Id,
                        Rate = 1,
                        StageId = stage.Id,
                        Status = StageStatusEnum.Wrong,
                        UserAnswer = data.Answer
                    };

                    if (stage.Answer == data.Answer)
                    {

                        var getLastAnswser = await _gameProfileStageRepository.
                            FindByCondition(x => x.UserId == userId && x.StageId == data.StageId && (x.Status == StageStatusEnum.Success || x.Status == StageStatusEnum.RejectStage));

                        if (getLastAnswser == null)
                        {

                            gameProfileStageData.Coin = AnswerSucc;
                            gameProfileStageData.Rate = 5;
                            gameProfileStageData.Status = StageStatusEnum.Success;

                            var statusGamePrStage = await _gameProfileStageRepository.Create(gameProfileStageData);

                            // update game profile
                            if (statusGamePrStage)
                            {
                                gameprofile.Coins += AnswerSucc;
                            }
                            await _gameProfileRepository.Update(await goToNextStage(gameprofile, stages, 0));
                            result.Message = "Success answer";
                            result.Status = ResultStatusEnum.Success;
                        }
                        else
                        {
                            await _gameProfileRepository.Update(await goToNextStage(gameprofile, stages, 1));
                            result.Message = "After Success answer";
                            result.Status = ResultStatusEnum.Warning;
                        }
                    }
                    else
                    {
                        gameProfileStageData.Coin = 0;
                        gameProfileStageData.Rate = 1;
                        gameProfileStageData.Status = StageStatusEnum.Wrong;
                        await _gameProfileStageRepository.Create(gameProfileStageData);
                        result.Message = "Success answer";
                        result.Status = ResultStatusEnum.Error;
                    }
                }
                else
                {
                    result.Message = "stage not found";
                }
            }
            else
            {
                result.Message = "user not found";
            }
        }

        result.MessageList = _mapper.Map(gameprofile, gameprofileResultViewModel);

        if (result.Status == ResultStatusEnum.Success || result.Status == ResultStatusEnum.Warning) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost(nameof(RejectStage))]
    public async Task<IActionResult> RejectStage(GameProfileAnswerRequestViewModel data)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameProfile gameprofile = new GameProfile();
        GameProfileResultViewModel gameprofileResultViewModel = new GameProfileResultViewModel();


        if (ModelState.IsValid)
        {
            gameprofile = await _gameProfileRepository.FindByCondition(x => x.CreatedBy == userId && x.GameListId == 1);
            if (gameprofile != null)
            {
                var stage = await _stageRepository.FindByCondition(x => x.Id == data.StageId);
                if (stage != null)
                {

                    // for current and next stage find
                    List<Expression<Func<Stage, object>>> stageJoins = new List<Expression<Func<Stage, object>>>();
                    stageJoins.Add(x => x.Category.CategoryChildList);
                    stageJoins.Add(x => x.Country.StateList);
                    var stageQuery = _stageRepository.Queryable(stageJoins, x => x.Show);
                    IList<Stage> stages = await _stageRepository
                        .FindListByConditionPagenation(stageQuery.Where(x => x.Id >= data.StageId).OrderBy(x => x.OrderBy), 1, 2);


                    var gameProfileStageData = new GameProfileStage
                    {
                        Coin = AnswerReject,
                        CreatedBy = userId,
                        UserId = userId,
                        NextStage = stages.Count == 2 ? stages[1].Id : 0,
                        GameProfileId = gameprofile.Id,
                        Rate = 0,
                        StageId = stage.Id,
                        Status = StageStatusEnum.RejectStage,
                        UserAnswer = data.Answer
                    };



                    var getLastAnswser = await _gameProfileStageRepository.
                        FindByCondition(x => x.UserId == userId && x.StageId == data.StageId 
                        && x.Status == StageStatusEnum.RejectStage);

                    if (getLastAnswser == null)
                    {
                        var statusGamePrStage = await _gameProfileStageRepository.Create(gameProfileStageData);

                        // update game profile
                        if (statusGamePrStage)
                        {
                            gameprofile.Coins += AnswerReject;
                            await _gameProfileRepository.Update(await goToNextStage(gameprofile, stages, 0));
                        }

                        result.Message = "Success reject answer";
                        result.Status = ResultStatusEnum.Success;
                    }
                    else
                    {
                        await _gameProfileRepository.Update(await goToNextStage(gameprofile, stages, 1));
                        result.Message = "After Success reject answer";
                        result.Status = ResultStatusEnum.Warning;
                    }

                }
                else
                {
                    result.Message = "stage not found";
                }
            }
            else
            {
                result.Message = "user not found";
            }
        }

        result.MessageList = _mapper.Map(gameprofile, gameprofileResultViewModel);

        if (result.Status == ResultStatusEnum.Success || result.Status == ResultStatusEnum.Warning) return Ok(result);
        return BadRequest(result);
    }

    [HttpPost(nameof(HelpForStage))]
    public async Task<IActionResult> HelpForStage(GameProfileAnswerRequestViewModel data)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        GameProfile gameprofile = new GameProfile();
        GameProfileResultViewModel gameprofileResultViewModel = new GameProfileResultViewModel();


        if (ModelState.IsValid)
        {
            gameprofile = await _gameProfileRepository.FindByCondition(x => x.CreatedBy == userId && x.GameListId == 1);
            if (gameprofile != null)
            {
                var stage = await _stageRepository.FindByCondition(x => x.Id == data.StageId);
                if (stage != null)
                {

                    // for current and next stage find
                    List<Expression<Func<Stage, object>>> stageJoins = new List<Expression<Func<Stage, object>>>();
                    stageJoins.Add(x => x.Category.CategoryChildList);
                    stageJoins.Add(x => x.Country.StateList);
                    var stageQuery = _stageRepository.Queryable(stageJoins, x => x.Show);
                    IList<Stage> stages = await _stageRepository
                        .FindListByConditionPagenation(stageQuery.Where(x => x.Id >= data.StageId).OrderBy(x => x.OrderBy), 1, 2);


                    var gameProfileStageData = new GameProfileStage
                    {
                        Coin = AnswerWithHelp,
                        CreatedBy = userId,
                        UserId = userId,
                        NextStage = stages.Count == 2 ? stages[1].Id : 0,
                        GameProfileId = gameprofile.Id,
                        Rate = 0,
                        StageId = stage.Id,
                        Status = StageStatusEnum.HelpWithShowCharecter,
                        UserAnswer = data.Answer
                    };



                    var getLastAnswser = await _gameProfileStageRepository
                        .FindByCondition(x => x.UserId == userId && x.StageId == data.StageId && x.Status == StageStatusEnum.HelpWithShowCharecter);

                    if (getLastAnswser == null)
                    {
                        var statusGamePrStage = await _gameProfileStageRepository.Create(gameProfileStageData);

                        // update game profile
                        if (statusGamePrStage)
                        {
                            gameprofile.Coins += AnswerWithHelp;
                            await _gameProfileRepository.Update(gameprofile);
                        }

                        result.Message = "Success help answer";
                        result.Status = ResultStatusEnum.Success;
                    }
                    else
                    {
                        result.Message = "After Success help answer";
                        result.Status = ResultStatusEnum.Warning;
                    }
                }
                else
                {
                    result.Message = "stage not found";
                }
            }
            else
            {
                result.Message = "user not found";
            }
        }

        result.MessageList = _mapper.Map(gameprofile, gameprofileResultViewModel);

        if (result.Status == ResultStatusEnum.Success || result.Status == ResultStatusEnum.Warning) return Ok(result);
        return BadRequest(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="gameprofile"></param>
    /// <param name="stages"></param>
    /// <param name="role">0 for if | 1 for else</param>
    /// <returns></returns>
    private async Task<GameProfile> goToNextStage(GameProfile gameprofile, IList<Stage> stages,int role = 0)
    {
        if (role == 0)
        {
            if (stages.Count == 2)
            {
                gameprofile.CurrentStage = stages[1].Id;
            }
        }
        else
        {
            if (stages.Count == 2)
            {
                if (gameprofile.CurrentStage != stages[1].Id)
                {
                    gameprofile.CurrentStage = stages[1].Id;
                }
            }
        }
        
        return gameprofile;
    }

    [HttpGet(nameof(GetProfile))]
    public async Task<IActionResult> GetProfile()
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error, not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<GameProfile, object>>> joins = new List<Expression<Func<GameProfile, object>>>();
        joins.Add(x => x.User);
        joins.Add(x => x.GameList);
        var gameprofile = await _gameProfileRepository.FindByCondition(joins, x => x.GameListId == 1 && x.CreatedBy == userId);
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

    [AllowAnonymous]
    [HttpGet(nameof(Stages))]
    public async Task<IActionResult> Stages([FromQuery] RequestListViewModel model)
    {
        userId = User.Identity!.Name ?? "";

        List<Expression<Func<Stage, object>>> joins = new List<Expression<Func<Stage, object>>>();
        joins.Add(x => x.Category.CategoryChildList);
        joins.Add(x => x.Country.StateList);
        var query = _stageRepository.Queryable(joins, x => x.Show);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.Name.ToLower().Contains(model.Search.ToLower()));
        }
        query = query.OrderBy(x => x.OrderBy);
        IList<Stage> resultList = await _stageRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);
        List<StageResultViewModel> reponseList = new List<StageResultViewModel>();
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

}