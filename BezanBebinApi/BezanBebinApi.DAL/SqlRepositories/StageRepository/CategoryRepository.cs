using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class CategoryRepository : BaseSqlRepository<Category>
{
	public CategoryRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}