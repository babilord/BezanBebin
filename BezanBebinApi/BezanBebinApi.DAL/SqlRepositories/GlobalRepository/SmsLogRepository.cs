using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

public class SmsLogRepository : BaseSqlRepository<SmsLog>
{
	public SmsLogRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}