using BezanBebinApi.DAL.Model.SqlModels;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace BezanBebinApi.IocLayer
{
	public static class AutoMapping
	{
		public static void AddMapping(this IServiceCollection services)
		{
			var config = new AutoMapper.MapperConfiguration(cfg =>
			{
				cfg.CreateMap<AppUser, AppUserViewModel>().ReverseMap();
				cfg.CreateMap<AppUser, UserResultViewModel>().ReverseMap();

				#region Global
				cfg.CreateMap<Country, CountryRequestViewModel>().ReverseMap();
                cfg.CreateMap<CountryResultViewModel,Country>().ReverseMap()
				.ForMember(dto => dto.CountryStateList, m => m.MapFrom(e => e.StateList));

				cfg.CreateMap<Country, CountryGlobalResultViewModel>().ReverseMap();
                cfg.CreateMap<Country, CountryStateResultViewModel>().ReverseMap();

				#endregion

				#region Stage
				cfg.CreateMap<Category, CategoryRequestViewModel>().ReverseMap();
				cfg.CreateMap<Category, CategoryResultViewModel>().ReverseMap()
				.MaxDepth(1);
				cfg.CreateMap<Category, CategoryWithParentResultViewModel>().ReverseMap();

				cfg.CreateMap<Stage, StageRequestViewModel>().ReverseMap();
				cfg.CreateMap<StageResultViewModel, Stage>().ReverseMap()
				.ForMember(dto => dto.Category, m => m.MapFrom(e => e.Category))
				.ForMember(dto => dto.Country, m => m.MapFrom(e => e.Country));

                cfg.CreateMap<GameList, GameListRequestViewModel>().ReverseMap();
                cfg.CreateMap<GameList, GameListResultViewModel>().ReverseMap();

                cfg.CreateMap<GameProfile, GameProfileRequestViewModel>().ReverseMap();
                cfg.CreateMap<GameProfile, GameProfileResultViewModel>().ReverseMap()
                .ForMember(dto => dto.GameList, m => m.MapFrom(e => e.GameListResult))
                .ForMember(dto => dto.User, m => m.MapFrom(e => e.User));
                #endregion
            });
			var mapper = config.CreateMapper();
			services.AddSingleton(mapper);
		}
	}
}