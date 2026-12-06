using BezanBebinApi.DAL.SqlRepositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using BezanBebinApi.DAL.SqlRepositories.StageRepository;
using BezanBebinApi.DAL.SqlRepositories.GlobalRepository;

namespace BezanBebinApi.IocLayer
{
	public static class RepositoryInstance
	{
		public static void AddRepositoryInstance(this IServiceCollection services)
		{
			#region Write Repository
			services.AddScoped<AppUserRepository>();
			services.AddScoped<UserOnlineRepository>();

			#region Global
			services.AddScoped<SmsLogRepository>();
			services.AddScoped<EmailLogRepository>();
			services.AddScoped<FileExplorerRepository>();
			services.AddScoped<CountryRepository>();
			services.AddScoped<SliderRepository>();
			#endregion

			#region Stages
			services.AddScoped<CategoryRepository>();
			services.AddScoped<StageRepository>();
			services.AddScoped<GameListRepository>();
			services.AddScoped<GameProfileRepository>();
			services.AddScoped<GameProfileStageRepository>();
			#endregion


			#endregion
		}
	}
}
