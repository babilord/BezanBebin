using MauiGame.Models;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.StageViewModel;
using MauiGame.Pages;
using MauiGame.Services;
using MauiGame.Services.HttpClientService;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace MauiGame
{
    public partial class App : Application
    {
        public App(LoginPage loginPage,
            ILocalStorageService localStorage,
            MainPage mainpage,
            GameingApiService gameingApiService,
            IClientAuthenticationService auth,
            BaseSqliteService<StageResultViewModel> stageDbServiec,
            ConnectivityService connectivityService,
            NoInternet noInternet)
        {
            InitializeComponent();
            localStorage.RemoveItemAsync(ConstantKeys.MainPageState).GetAwaiter();
            MainPage = new AppShell(auth, localStorage);

            string token = localStorage.GetItemAsync<string>(ConstantKeys.LocalToken).GetAwaiter().GetResult();
            if (!token.IsNullOrEmpty())
            {
                var userDetail = auth.getUserDetail().GetAwaiter().GetResult();
                if (userDetail != null)
                {
                    if (connectivityService.IsInternetAvailable().GetAwaiter().GetResult())
                    {
                        var au = auth.IsLoginAsync(userDetail.UserName, token).GetAwaiter().GetResult();
                        if (au.Status == ResultStatusEnum.Success)
                        {
                            var createProfile = gameingApiService.CreateProfile().GetAwaiter().GetResult();
                            MainPage = new AppShell(auth, localStorage);
                        }
                    }
                    else
                    {
                        MainPage = new AppShell(auth, localStorage);
                    }
                }
            }


            List<StageResultViewModel> stageListLocal = stageDbServiec.GetAllAsync().GetAwaiter().GetResult();

            if (connectivityService.IsInternetAvailable().GetAwaiter().GetResult())
            {
                List<StageResultViewModel> stageListOnline = gameingApiService.Stages().GetAwaiter().GetResult();
                if (stageListLocal.Count == 0)
                {
                    stageDbServiec.AddRengeAsync(stageListOnline).GetAwaiter();
                }
                else
                {
                    if (stageListOnline.Count > 0)
                    {
                        if (stageListLocal.Count != stageListOnline.Count)
                        {
                            stageDbServiec.ClearAsync().GetAwaiter();
                            stageDbServiec.AddRengeAsync(stageListOnline).GetAwaiter();
                        }
                    }
                }
            }
            else
            {
                if (stageListLocal.Count == 0)
                {
                    MainPage = noInternet;
                }
            }
            Console.WriteLine("Hi");


            // اگر می‌خواهی نوار بالای صفحه لاگین هم داشته باشی:
            // MainPage = new NavigationPage(loginPage);
        }
    }
}
