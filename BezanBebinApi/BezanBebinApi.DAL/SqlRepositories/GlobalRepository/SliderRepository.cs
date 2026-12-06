using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL;
using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

public class SliderRepository : BaseSqlRepository<Slider>
{
	public SliderRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
	{
	}
}