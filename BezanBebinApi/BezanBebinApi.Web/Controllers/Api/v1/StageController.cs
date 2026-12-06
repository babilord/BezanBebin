using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using Microsoft.AspNetCore.Components.Forms;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/stage")]
[Authorize(Policy = "EveryOnePolicy")]
public class StageController : ControllerBase
{
    private readonly CategoryRepository _categoryRepository;
    private readonly StageRepository _stageRepository;
    private readonly IMapper _mapper;
    //private readonly IS3ServiceAws _s3Service;
    private readonly FileExplorerRepository _fileExplorerRepository;
    string userId = "";

    public StageController(CategoryRepository categoryRepository,
        StageRepository stageRepository,
        IMapper mapper,
        //IS3ServiceAws s3Service,
        FileExplorerRepository fileExplorerRepository)
    {
        _categoryRepository = categoryRepository;
        _stageRepository = stageRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
        _fileExplorerRepository = fileExplorerRepository;
    }

    [HttpGet(nameof(List))]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        List<Expression<Func<Stage, object>>> joins = new List<Expression<Func<Stage, object>>>();
        joins.Add(x => x.Category.CategoryChildList);
        joins.Add(x => x.Country.StateList);
        var query = _stageRepository.Queryable(joins, x => x.IsDeleted == false);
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

    [HttpPost(nameof(CreateOrUpdate))]
    public async Task<IActionResult> CreateOrUpdate([FromForm] StageRequestViewModel model)
    {
        userId = User.Identity!.Name ?? "";
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        Stage stage = new Stage();

        if (ModelState.IsValid)
        {
            // create code
            if (!model.Id.HasValue || model.Id.Value == 0)
            {

                stage = new Stage();
                stage = _mapper.Map(model, stage);
                stage.CreatedBy = userId;
                stage.UserId = userId;

                

                if (stage.OrderBy == 0)
                {
                    List<Expression<Func<Stage, object>>> joins = new List<Expression<Func<Stage, object>>>();
                    joins.Add(x => x.Category.CategoryChildList);
                    joins.Add(x => x.Country.StateList);
                    var query = _stageRepository.Queryable(joins, x => x.CreatedBy == userId && x.Show).OrderByDescending(x => x.OrderBy);
                    IList<Stage> lastStage = await _stageRepository.FindListByConditionPagenation(query, 1, 1);

                    if (lastStage.Count == 0)
                    {
                        stage.OrderBy = 1;
                    }
                    else
                    {
                        stage.OrderBy = lastStage[0].OrderBy + 1;
                    }
                }
                

                var status = await _stageRepository.Create(stage);
                if (status)
                {

                    result.MessageList = new { Id = stage.Id };
                    result.Message = "Create Success";
                    result.Status = ResultStatusEnum.Success;
                }
            }
            // update code
            else
            {
                stage = await _stageRepository.FindByCondition(x => x.Id == model.Id && x.CreatedBy == userId);
                if (stage != null)
                {
                    string mimeType = stage.ContentType;
                    string imageBase64 = stage.ImageBase64;
                    stage = _mapper.Map(model, stage);
                    if (stage.ContentType == "0" && stage.ImageBase64 == "0")
                    {
                        stage.ImageBase64 = imageBase64;
                        stage.ContentType = mimeType;
                    }
                    stage.ModifiedBy = userId;

                    var status = await _stageRepository.Update(stage);
                    if (status)
                    {
                        result.MessageList = new { Id = stage.Id };
                        result.Message = "Update Success";
                        result.Status = ResultStatusEnum.Success;
                    }
                }
            }
        }

        // s3 uploader
        //if (model.ImageList.Count > 0 && result.Status == ResultStatusEnum.Success)
        //{
        //	foreach (var ImageFile in model.ImageList)
        //	{
        //		string key = "stage/" + NameGenerator.GenerateUniqueCode();
        //		var state = await _s3Service.UploadFileAsync(key, ImageFile);
        //		if (!state.ETag.IsNullOrEmpty())
        //		{
        //			string url = _s3Service.GetUrlFile(key).GetAwaiter().GetResult()!;
        //			FileExplorer file = new FileExplorer
        //			{
        //				ContentType = ImageFile.ContentType,
        //				FileName = key,
        //				Url = url,
        //				Type = FileTypeEnum.stage,
        //				UserId = userId,
        //				CreatedBy = userId,
        //				IdInt64 = stage!.Id,
        //				StageId = stage!.Id
        //			};
        //			await _fileExplorerRepository.Create(file);
        //		}
        //	}
        //}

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

        List<Expression<Func<Stage, object>>> joins = new List<Expression<Func<Stage, object>>>();
        joins.Add(x => x.Category.CategoryChildList);
        joins.Add(x => x.Category.ParentCategory);
        joins.Add(x => x.Country.StateList);
        var stage = await _stageRepository.FindByCondition(joins, x => x.Id == id && x.CreatedBy == userId);
        if (stage != null)
        {
            StageResultViewModel model = new StageResultViewModel();
            model = _mapper.Map(stage, model);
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
        var category = await _stageRepository.FindByCondition(c => c.Id == id);
        if (category != null)
        {
            result.Message = "Category not deleted, try again";
            _stageRepository.SoftDelete(category);
            result.Message = "Stage deleted successfully";
            result.Status = ResultStatusEnum.Success;
        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }
}