using MauiGame.Models;
using MauiGame.Pages;
using MauiGame.Services;
using MauiGame.Services.HttpClientService;
using Microsoft.IdentityModel.Tokens;
using System.Timers;

namespace MauiGame
{
    public partial class AppShell : Shell
    {
        private readonly SignalRService _signalRService = new();
        readonly IClientAuthenticationService _auth;
        readonly ILocalStorageService _localStorage;

        public AppShell(IClientAuthenticationService auth, ILocalStorageService localStorage)
        {
            InitializeComponent();
            _auth = auth;
            _localStorage = localStorage;

            // Simple routes
            Routing.RegisterRoute("login", typeof(LoginPage));
            Routing.RegisterRoute("register", typeof(Register));

            // Nested route example
            Routing.RegisterRoute("main", typeof(MainPage));

            string token = localStorage.GetItemAsync<string>(ConstantKeys.LocalToken).GetAwaiter().GetResult();
            if (token.IsNullOrEmpty())
            {
                SinglePage.IsVisible = true;
                MultiPage.IsVisible = false;
            }
            else
            {
                SinglePage.IsVisible = false;
                MultiPage.IsVisible = true;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var userDetail = _auth.getUserDetail().GetAwaiter().GetResult();
            if (userDetail != null)
            {
                await _signalRService.ConnectAsync(userDetail.Id); // Your logged-in user ID
            }
        }

        protected override async void OnDisappearing()
        {
            await _signalRService.DisconnectAsync();
            await _localStorage.RemoveItemAsync(ConstantKeys.MainPageState);
            base.OnDisappearing();
        }

    }
}
