using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class GameProfileStageRepository : BaseSqlRepository<GameProfileStage>
{
	public GameProfileStageRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}