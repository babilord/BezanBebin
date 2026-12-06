using BezanBebinApi.DAL.Contract;
using BezanBebinApi.DAL.Model.SqlModels;

namespace BezanBebinApi.DAL.SqlRepositories;

public class AppUserRepository : BaseSqlRepository<AppUser>
{
    public AppUserRepository(ApplicationDbContext repositoryContext) : base(repositoryContext)
    {
    }
}