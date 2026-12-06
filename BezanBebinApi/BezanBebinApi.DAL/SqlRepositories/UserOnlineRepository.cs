using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;


namespace BezanBebinApi.DAL.SqlRepositories.StageRepository;

public class UserOnlineRepository : BaseSqlRepository<UserOnline>
{
	public UserOnlineRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}