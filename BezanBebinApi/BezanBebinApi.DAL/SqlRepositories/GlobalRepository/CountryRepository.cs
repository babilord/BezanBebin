using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

public class CountryRepository : BaseSqlRepository<Country>
{
	public CountryRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}