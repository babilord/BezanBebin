// MauiGame/Pages/LoginPage.xaml.cs

using Azure;
using CommunityToolkit.Maui.Views;
using MauiGame.Models;
using MauiGame.Models.Enums.AuthEnum;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.AuthViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.PopupCls;
using MauiGame.Services;
using MauiGame.Services.ConnectDataBase;
using MauiGame.Services.HttpClientService;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using System;
using System.Timers;

namespace MauiGame
{
    public partial class LoginPage : ContentPage
    {
        readonly HttpClient _httpClient;
        //readonly IDatabaseService _dbService;
        readonly MainPage _mainPage;
        readonly IClientAuthenticationService _clientAuthenticationService;
        readonly ILocalStorageService _localStorage;
        readonly GameingApiService _gameingApiService;
        readonly BaseSqliteService<UserResultViewModel> _sqliteServiceUser;
        readonly BaseSqliteService<GameProfileResultViewModel> _sqliteServiceGameProfile;
        //readonly Register _register;

        private LinearGradientBrush _gradientBrush;
        private System.Timers.Timer _timer;
        private double _offset = 0;


        public LoginPage(
            HttpClient httpClient,
            //IDatabaseService dbService,
            MainPage mainPage,
            IClientAuthenticationService clientAuthenticationService,
            ILocalStorageService localStorage,
            GameingApiService gameingApiService,
            BaseSqliteService<UserResultViewModel> sqliteServiceUser,
            BaseSqliteService<GameProfileResultViewModel> sqliteServiceGameProfile)   // ← Inject MainPage
        {
            InitializeComponent();
            _httpClient = httpClient;
            //_dbService = dbService;
            _mainPage = mainPage;
            _clientAuthenticationService = clientAuthenticationService;
            _localStorage = localStorage;
            _gameingApiService = gameingApiService;
            _sqliteServiceUser = sqliteServiceUser;
            _sqliteServiceGameProfile = sqliteServiceGameProfile;
            //_register = register;

            // ساخت گرادیان
            _gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops =
            {
                new GradientStop(Color.FromRgb(255, 0, 150), 0.0f),
                new GradientStop(Color.FromRgb(0, 200, 255), 1.0f)
            }
            };

            // اعمال گرادیان به بک‌گراند صفحه
            this.Background = _gradientBrush;

            // تایمر برای تغییر رنگ
            _timer = new System.Timers.Timer(50); // هر 50 میلی‌ثانیه
            _timer.Elapsed += AnimateGradient;
            _timer.Start();
        }

        async void OnLoginClicked(object sender, EventArgs e)
        {
            //_httpClient.BaseAddress = new Uri("");
            var username = entryUsername.Text?.Trim() ?? "";
            var password = entryPassword.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                //await DisplayAlert("خطا", "لطفاً نام‌کاربری و رمز عبور را وارد کنید.", "باشه");
                await this.ShowPopupAsync(
                        new MyPopup(
                            "لطفاً نام‌کاربری و رمز عبور را وارد کنید.",
                            "icon_error.png"
                        ));
                return;
            }

            var status = await _clientAuthenticationService.LoginAsync(new LoginViewModel
            {
                Password = password,
                UserName = username,
                SignInType = SignInTypeEnum.Password
            });

            if (status.Status != ResultStatusEnum.Success)
            {
                //await DisplayAlert("خطا", "نام‌کاربری یا رمز عبور اشتباه است.", "باشه");
                await this.ShowPopupAsync(
                        new MyPopup(
                            "نام‌کاربری یا رمز عبور اشتباه است.",
                            "icon_error.png"
                        ));
                return;
            }

            /*var user = await _dbService.GetUserByCredentialsAsync(username, password);
            if (user == null)
            {
                await DisplayAlert("خطا", "نام‌کاربری یا رمز عبور اشتباه است.", "باشه");
                return;
            }*/
            // ← اینجا: ذخیره‌ی PlayerID در Preferences


            Preferences.Set("CurrentPlayerID", username);

            try
            {
                var user = JsonConvert.DeserializeObject<UserResultViewModel>(status!.MessageList.ToString() ?? "");
                if (user != null)
                {
                    await _sqliteServiceUser.ClearAsync();
                    await _sqliteServiceUser.AddAsync(user);

                    var createProfile = await _gameingApiService.CreateProfile();
                    if (createProfile.Status == ResultStatusEnum.Success)
                    {
                        var profile = await _gameingApiService.GetProfile();
                        await _sqliteServiceGameProfile.ClearAsync();
                        await _sqliteServiceGameProfile.AddAsync(profile);
                    }
                    else
                    {
                        await _sqliteServiceUser.ClearAsync();
                        await _sqliteServiceGameProfile.ClearAsync();
                        await _clientAuthenticationService.LogoutAsync();
                        await this.ShowPopupAsync(
                        new MyPopup(
                            "خطایی رخ داده است یک بار دیگر امتحان کنید",
                            "icon_error.png"
                        ));
                        //await DisplayAlert("خطا", "خطایی رخ داده است یک بار دیگر امتحان کنید", "باشه");
                        return;
                    }
                }
                else
                {
                    await _sqliteServiceUser.ClearAsync();
                    await _sqliteServiceGameProfile.ClearAsync();
                    await _clientAuthenticationService.LogoutAsync();
                    await this.ShowPopupAsync(
                        new MyPopup(
                            "خطایی رخ داده است یک بار دیگر امتحان کنید",
                            "icon_error.png"
                        ));
                    //await DisplayAlert("خطا", "خطایی رخ داده است یک بار دیگر امتحان کنید", "باشه");
                    return;
                }
            }
            catch (Exception)
            {
                await _sqliteServiceUser.ClearAsync();
                await _sqliteServiceGameProfile.ClearAsync();
                await _clientAuthenticationService.LogoutAsync();
                await this.ShowPopupAsync(
                        new MyPopup(
                            "خطایی رخ داده است یک بار دیگر امتحان کنید",
                            "icon_error.png"
                        ));
                //await DisplayAlert("خطا", "خطایی رخ داده است یک بار دیگر امتحان کنید", "باشه");
                return;
            }
            entryUsername.Text = "";
            entryPassword.Text = "";
            // حالا برو به MainPage
            Application.Current.MainPage = new AppShell(_clientAuthenticationService, _localStorage); // new NavigationPage(_mainPage);
        }

        async void OnRegisterClicked(object sender, EventArgs e)
        {
            //Application.Current.MainPage = new NavigationPage(_register);
            await Shell.Current.GoToAsync("register");
        }

        private void AnimateGradient(object sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _offset += 0.01;
                if (_offset > 1) _offset = 0;

                // تغییر رنگ به صورت سینوسی
                var r = (byte)(128 + 127 * Math.Sin(_offset * Math.PI * 2));
                var g = (byte)(128 + 127 * Math.Sin((_offset + 0.33) * Math.PI * 2));
                var b = (byte)(128 + 127 * Math.Sin((_offset + 0.66) * Math.PI * 2));

                _gradientBrush.GradientStops[0].Color = Color.FromRgb(r, g, b);
                _gradientBrush.GradientStops[1].Color = Color.FromRgb(b, r, g);
            });
        }
    }
}
