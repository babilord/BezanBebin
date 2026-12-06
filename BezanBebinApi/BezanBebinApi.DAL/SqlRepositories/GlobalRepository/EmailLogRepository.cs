using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

public class EmailLogRepository : BaseSqlRepository<EmailLog>
{
	public EmailLogRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}