//using Android.Telephony.Data;
using CommunityToolkit.Maui;
using MauiGame;
using MauiGame.Drawables;
using MauiGame.Models;
using MauiGame.Models.ViewModels.CategoryViewModel;
using MauiGame.Models.ViewModels.CountryViewModel;
using MauiGame.Models.ViewModels.GameListViewModel;
using MauiGame.Models.ViewModels.StageViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.Pages;
using MauiGame.Services;
using MauiGame.Services.Audio;
using MauiGame.Services.ConnectDataBase;
using MauiGame.Services.HttpClientService;
using MauiGame.Services.Touch;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Microsoft.Extensions.Configuration;
using Plugin.Maui.Audio;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Handlers;
using MauiGame.Services.Setting;

#if ANDROID
using Android.Graphics.Drawables;
#endif

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {

#if DEBUG
        Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
#endif

        var builder = MauiApp.CreateBuilder();

#if ANDROID
        EntryHandler.Mapper.AppendToMapping("NoBorderForSpecificEntry", (handler, view) =>
        {
            if (handler.PlatformView is Android.Widget.EditText editText && view is Entry entry)
            {
                /*if (entry.AutomationId == "txtAnswer")
                {*/
                editText.Background = new ColorDrawable(Android.Graphics.Color.Transparent);
                /*}*/
            }
        });
#endif

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { /* ... */ });

        /*// ۱) کانکشن‌استرینگ دیتابیس‌تان
        var connectionString =
           "Data Source= 10.0.2.2,1433;Initial Catalog= MauiGame; User Id=mauiuser; Password=BabiLord0761@;" +
           " Encrypt = False;TrustServerCertificate=True;";

        // ۲) ثبت DatabaseService با کانکشن‌استرینگ
        builder.Services.AddSingleton<IDatabaseService>(
            sp => new DatabaseService(connectionString));*/


        string environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
        var a = Assembly.GetExecutingAssembly();

        var resources = a.GetManifestResourceNames();
        using var baseStream = a.GetManifestResourceStream("MauiGame.Resources.appsettings.json");
        var configBuilder = new ConfigurationBuilder().AddJsonStream(baseStream);
        var envResourceName = $"MauiGame.Resources.appsettings.{environment}.json";
        if (OperatingSystem.IsAndroid() || OperatingSystem.IsIOS())
        {
            envResourceName = $"MauiGame.Resources.appsettings.{environment}.Mobile.json";
        }

        var envStream = a.GetManifestResourceStream(envResourceName);

        if (envStream != null)
        {
            configBuilder.AddJsonStream(envStream);
        }
        var config = configBuilder.Build();
        builder.Configuration.AddConfiguration(config);
        //var appSettings = config.GetSection("AppSettings").GetValue()  .Get<AppSettings>();
        //builder.Services.AddSingleton(appSettings);
        AppSettings.BaseAPIUrl = config.GetSection("AppSettings").GetValue<string>("BaseAPIUrl");
        builder.Services.AddHttpClient("ServerAPI", client =>
        {
            if (string.IsNullOrWhiteSpace(AppSettings.BaseAPIUrl))
                throw new InvalidOperationException("BaseAPIUrl is null");

            client.BaseAddress = new Uri(AppSettings.BaseAPIUrl);
            client.DefaultRequestHeaders.Add("User-Agent", "MauiApp.Client 1.0");
        }).AddHttpMessageHandler<ClientHttpInterceptorService>();

        builder.Services.AddHttpClient<ClientAuthenticationService>(client =>
        {
            client.BaseAddress = new Uri(AppSettings.BaseAPIUrl);
        }).AddHttpMessageHandler<ClientHttpInterceptorService>();


        /*builder.Services.AddHttpClient<ClientAuthenticationService>()
            .AddHttpMessageHandler<ClientHttpInterceptorService>();*/

        /*builder.Services.AddScoped<IDispatcherTimer>(sp =>
        {
            var dispatcher = sp.GetRequiredService<IDispatcher>();
            return dispatcher.CreateTimer();
        });*/


        builder.Services.AddSingleton<ClientHttpInterceptorService>();
        builder.Services.AddScoped<GameingApiService>();
        //builder.Services.AddScoped<ClientAuthenticationService>();

        builder.Services.AddSingleton<IClientAuthenticationService, ClientAuthenticationService>();
        builder.Services.AddSingleton<IAuthenticationStateManager, ClientAuthenticationStateManager>();
        builder.Services.AddSingleton<ILocalStorageService, LocalStorageService>();
        builder.Services.AddSingleton<ConnectivityService>();

        // ثبت سایر سرویس‌ها …
        builder.Services.AddSingleton<IMyService, MyService>();
        builder.Services.AddSingleton<ITouchHighlightService, TouchHighlightService>();
        builder.Services.AddSingleton<BackgroundDrawable>();
        builder.Services.AddSingleton<MainPage>();

        // ثبت صدا
        builder.Services.AddSingleton<IAudioManager>(AudioManager.Current);
        builder.Services.AddSingleton<IAudioService, AudioService>();
        builder.Services.AddSingleton<ISettingService, SettingService>();
        // ثبت صفحات

        if (OperatingSystem.IsWindows())
        {
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<NoInternet>();
            builder.Services.AddTransient<Register>();
        }
        else
        {
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<NoInternet>();
            builder.Services.AddSingleton<Register>();
        }



        builder.Services.AddSingleton<BackgroundDrawable>();


        // DataBase
        builder.Services.AddSingleton<BaseSqliteService<CategoryResultViewModel>>(provider => new BaseSqliteService<CategoryResultViewModel>());
        builder.Services.AddSingleton<BaseSqliteService<CountryResultViewModel>>(provider => new BaseSqliteService<CountryResultViewModel>());
        builder.Services.AddSingleton<BaseSqliteService<StageResultViewModel>>(provider => new BaseSqliteService<StageResultViewModel>());
        builder.Services.AddSingleton<BaseSqliteService<UserResultViewModel>>(provider => new BaseSqliteService<UserResultViewModel>());
        builder.Services.AddSingleton<BaseSqliteService<GameListResultViewModel>>(provider => new BaseSqliteService<GameListResultViewModel>());
        builder.Services.AddSingleton<BaseSqliteService<GameProfileResultViewModel>>(provider => new BaseSqliteService<GameProfileResultViewModel>());


        builder.UseMauiApp<App>().UseMauiCommunityToolkit();


        return builder.Build();
    }
}
