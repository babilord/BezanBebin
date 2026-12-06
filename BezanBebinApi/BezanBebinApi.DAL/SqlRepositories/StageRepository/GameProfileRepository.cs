using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class GameProfileRepository : BaseSqlRepository<GameProfile>
{
	public GameProfileRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}