using System.Linq.Expressions;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using BezanBebinApi.Core.GlobalService;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;

namespace BezanBebinApi.Web.Controllers.Api.v1;

[ApiExplorerSettings(GroupName = "v1")]
[ApiController]
[Route("api/v1/category")]
[Authorize(Roles = "Admin")]
public class CategoryController : ControllerBase
{
    private readonly CategoryRepository _categoryRepository;
    private readonly IMapper _mapper;
    //private readonly IS3ServiceAws _s3Service;
    private readonly FileExplorerRepository _fileExplorerRepository;
    string userId = "";
    public CategoryController(CategoryRepository categoryRepository,
        IMapper mapper,
        //IS3ServiceAws s3Service,
        FileExplorerRepository fileExplorerRepository)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
        //_s3Service = s3Service;
        _fileExplorerRepository = fileExplorerRepository;
    }
    [HttpGet(nameof(List))]
    public async Task<IActionResult> List([FromQuery] RequestListViewModel model)
    {
        List<Expression<Func<Category, object>>> joins = new List<Expression<Func<Category, object>>>();
        joins.Add(x => x.ParentCategory);
        joins.Add(x => x.CategoryChildList);

        var query = _categoryRepository.Queryable(joins, x => x.ParentId == null);
        if (!model!.Search.IsNullOrEmpty())
        {
            query = query.Where(x => x.Title.ToLower().Contains(model.Search.ToLower()));
        }
        IList<Category> resultList = await _categoryRepository.FindListByConditionPagenation(query, model.Page, model.PerPage);
        List<CategoryResultViewModel> reponseList = new List<CategoryResultViewModel>();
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
    public async Task<IActionResult> CreateOrUpdate([FromForm] CategoryRequestViewModel model)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Error",
            Status = ResultStatusEnum.Error
        };
        Category category = new Category();
        userId = User.Identity!.Name;
        if (ModelState.IsValid)
        {
            // create code
            if (!model.Id.HasValue || model.Id.Value == 0)
            {
                category = new Category();
                category = _mapper.Map(model, category);
                category.CreatedBy = userId;
                category.UserId = userId;


                var status = await _categoryRepository.Create(category);
                if (status)
                {
                    result.MessageList = new { Id = category.Id };
                    result.Message = "Create Success";
                    result.Status = ResultStatusEnum.Success;
                }
            }
            // update code
            else
            {
                category = await _categoryRepository.FindByCondition(x => x.Id == model.Id);
                if (category != null)
                {
                    category = _mapper.Map(model, category);
                    category.ModifiedBy = userId;
                    if (category.UserId.IsNullOrEmpty())
                    {
                        category.UserId = userId;
                    }


                    var status = await _categoryRepository.Update(category);
                    if (status)
                    {
                        result.MessageList = new { Id = category.Id };
                        result.Message = "Update Success";
                        result.Status = ResultStatusEnum.Success;
                    }
                }
            }
        }

        // s3 uploader
        /*if (model.ImageFile != null && result.Status == ResultStatusEnum.Success)
		{
			string key = "category/" + NameGenerator.GenerateUniqueCode();
			var state = await _s3Service.UploadFileAsync(key, model.ImageFile);
			if (!state.ETag.IsNullOrEmpty())
			{
				var oldPic = await _fileExplorerRepository.FindByCondition(x => x.IdInt64 == category!.Id && x.Type == FileTypeEnum.category);
				if (oldPic != null)
				{
					await _s3Service.DeleteFileAsync(oldPic.FileName);
					if (category!.Id > 0)
					{
						category.FileId = null;
						await _categoryRepository.Update(category);
					}
					_fileExplorerRepository.HardDelete(oldPic);
				}

				string url = _s3Service.GetUrlFile(key).GetAwaiter().GetResult()!;
				FileExplorer file = new FileExplorer
				{
					ContentType = model.ImageFile.ContentType,
					FileName = key,
					Url = url,
					Type = FileTypeEnum.category,
					UserId = userId,
					CreatedBy = userId,
					IdInt64 = category.Id,
				};
				await _fileExplorerRepository.Create(file);

				category.ImageUrl = url;
				category.FileId = file.Id;
				await _categoryRepository.Update(category);
			}
		}*/

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

    [HttpGet(nameof(Get))]
    public async Task<IActionResult> Get(long id)
    {
        ResultViewModel result = new ResultViewModel()
        {
            Message = "Category not found",
            Status = ResultStatusEnum.Error
        };

        List<Expression<Func<Category, object>>> joins = new List<Expression<Func<Category, object>>>();
        joins.Add(x => x.ParentCategory);
        var category = await _categoryRepository.FindByCondition(joins, x => x.Id == id);
        if (category != null)
        {
            CategoryWithParentResultViewModel model = new CategoryWithParentResultViewModel();
            model = _mapper.Map(category, model);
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
        var category = await _categoryRepository.FindByCondition(c => c.Id == id);
        if (category != null)
        {
            result.Message = "Category not deleted, try again";

            /*category.FileId = null;
			await _categoryRepository.Update(category);

			var pictureObject = await _fileExplorerRepository.FindByCondition(x => x.IdInt64 == category!.Id && x.Type == FileTypeEnum.category);

			bool IsDelete = pictureObject == null ? true : false;
			if (pictureObject != null)
			{
				var statusS3 = await _s3Service.DeleteFileAsync(pictureObject.FileName);
				if (statusS3)
				{
					IsDelete = _fileExplorerRepository.HardDelete(pictureObject);
					if (!IsDelete)
					{
						IsDelete = await _fileExplorerRepository.Any(x => x.Id == id && !x.IsDeleted);
						IsDelete = !IsDelete ? true : true;
					}
				}
			}*/

            //if (IsDelete)
            //{
            _categoryRepository.SoftDelete(category);
            result.Message = "Category deleted successfully";
            result.Status = ResultStatusEnum.Success;
            //}

        }

        if (result.Status == ResultStatusEnum.Success) return Ok(result);
        return BadRequest(result);
    }

}