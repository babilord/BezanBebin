using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

public class FileExplorerRepository : BaseSqlRepository<FileExplorer>
{
	public FileExplorerRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}