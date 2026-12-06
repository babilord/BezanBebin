using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class GameListRepository : BaseSqlRepository<GameList>
{
	public GameListRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}