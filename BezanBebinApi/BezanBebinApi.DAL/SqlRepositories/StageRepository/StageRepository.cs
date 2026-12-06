using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class StageRepository : BaseSqlRepository<Stage>
{
	public StageRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}