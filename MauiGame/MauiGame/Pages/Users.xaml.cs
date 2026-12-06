using MauiGame.Drawables;
using MauiGame.Models.ViewModels.StageViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.Pages;
using MauiGame.Services;
using MauiGame.Services.Audio;
using MauiGame.Services.HttpClientService;
using MauiGame.Services.Touch;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Bson;
using System.Net.Http;
using MauiGame.Services.Setting;
namespace MauiGame;

public partial class Users : ContentPage
{

    //readonly IDatabaseService _db;
    readonly ITouchHighlightService _highlightService;
    readonly BackgroundDrawable _backgroundDrawable;
    readonly IAudioService _audio;
    readonly BaseSqliteService<StageResultViewModel> _stageDbServiec;
    readonly BaseSqliteService<UserResultViewModel> _sqliteServiceUser;
    readonly BaseSqliteService<GameProfileResultViewModel> _sqliteServiceGameProfile;
    readonly IClientAuthenticationService _clientAuthenticationService;
    readonly HttpClient _httpClient;
    readonly ILocalStorageService _localStorage;
    readonly GameingApiService _gameingApiService;
    readonly ConnectivityService _connectivityService;
    readonly ISettingService _settings;
    readonly IMyService _myService;

    string ImageBase64 = "";
    UserResultViewModel user = null;

    long _currentStage;
    long _coinCount;
    public StageResultViewModel stage = new StageResultViewModel();
    List<StageResultViewModel> stageListLocal = new List<StageResultViewModel>();
    // Bindable properties
    public long CurrentStage
    {
        get => _currentStage;
        set
        {
            if (_currentStage != value)
            {
                _currentStage = value;
                OnPropertyChanged();
            }
        }
    }
    public long CoinCount
    {
        get => _coinCount;
        set
        {
            if (_coinCount != value)
            {
                _coinCount = value;
                OnPropertyChanged();
            }
        }
    }

    string _firstname = "";
    string _lastname = "";
    // Bindable properties
    public string FirstName
    {
        get => _firstname;
        set
        {
            if (_firstname != value)
            {
                _firstname = value;
                OnPropertyChanged();
            }
        }
    }
    public string LastName
    {
        get => _lastname;
        set
        {
            if (_lastname != value)
            {
                _lastname = value;
                OnPropertyChanged();
            }
        }
    }

    public Users(
        IAudioService audioService,
        IMyService myService,
        ITouchHighlightService highlightService,
        BackgroundDrawable backgroundDrawable,
        BaseSqliteService<StageResultViewModel> stageDbServiec,
        BaseSqliteService<UserResultViewModel> sqliteServiceUser,
        BaseSqliteService<GameProfileResultViewModel> sqliteServiceGameProfile,
        IClientAuthenticationService clientAuthenticationService,
        HttpClient httpClient,
        ILocalStorageService localStorage,
        GameingApiService gameingApiService,
        ConnectivityService connectivityService,
        ISettingService settings)
    {
        InitializeComponent();

        //_db = databaseService;
        _highlightService = highlightService;
        _backgroundDrawable = backgroundDrawable;
        _audio = audioService;
        _stageDbServiec = stageDbServiec;
        BindingContext = this;
        _sqliteServiceUser = sqliteServiceUser;
        _sqliteServiceGameProfile = sqliteServiceGameProfile;
        _clientAuthenticationService = clientAuthenticationService;
        _httpClient = httpClient;
        _localStorage = localStorage;
        _gameingApiService = gameingApiService;
        _connectivityService = connectivityService;
        _settings = settings;
        _myService = myService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        LoadProfile();
    }

    private async void LoadProfile()
    {
        var profile = await _sqliteServiceUser.GetAllAsync();
        if (profile.Count > 0)
        {
            user = profile[0];
            setImageToObject(user.ImageUrl);
            if (!user.FirstName.IsNullOrEmpty() && !user.LastName.IsNullOrEmpty() &&
                (user.FirstName.Length > 1 && user.LastName.Length > 1))
            {
                lblUserTitle.Text = $"{user.FirstName} {user.LastName}";
            }
            else
            {
                lblUserTitle.Text = $"{user.UserName}";
            }
            FirstName = user.FirstName;
            LastName = user.LastName;
        }
        else
        {
            lblUserTitle.Text = "کاربر مهمان خوش آمدید";
        }

        try
        {
            var gameProfile = await _sqliteServiceGameProfile.GetAllAsync();
            if (gameProfile.Count > 0)
            {
                stageListLocal = await _stageDbServiec.GetAllAsync();
                stageListLocal = stageListLocal.OrderBy(x => x.OrderBy).ToList();
                stage = stageListLocal.Find(x => x.Id == gameProfile[0].CurrentStage);

                if (stage == null)
                {
                    stage = stageListLocal.FirstOrDefault();
                }
                CurrentStage = stage.OrderBy;
                CoinCount = gameProfile[0].Coins;
            }
        }
        catch (Exception)
        { }


    }

    public async void btnLogout(object sender, EventArgs e)
    {
        await _clientAuthenticationService.LogoutAsync();
        Application.Current.MainPage = new AppShell(_clientAuthenticationService, _localStorage);
        //await Shell.Current.GoToAsync("login");
        //await Shell.Current.GoToAsync("//LoginPage");
        //await Shell.Current.GoToAsync("LoginPage");
        //Application.Current.MainPage = new NavigationPage(new LoginPage(_httpClient, new MainPage(_audio, null, _highlightService, _backgroundDrawable, _stageDbServiec, _sqliteServiceUser, _sqliteServiceGameProfile, _clientAuthenticationService, _httpClient, _localStorage, _gameingApiService, _connectivityService,_settings), _clientAuthenticationService, _localStorage, _gameingApiService, _sqliteServiceUser, _sqliteServiceGameProfile));
    }

    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        ImageBase64 = await CapturePhotoAndConvertToBase64();
        if (!ImageBase64.IsNullOrEmpty())
        {
            setImageToObject(ImageBase64);
            btnSavePhotoFrame.IsVisible = true;
        }
    }

    private async void OnPickPhotoClicked(object sender, EventArgs e)
    {
        ImageBase64 = await PickPhotoAndConvertToBase64();
        if (!ImageBase64.IsNullOrEmpty())
        {
            setImageToObject(ImageBase64);
            btnSavePhotoFrame.IsVisible = true;

        }
    }

    private async void OnSavePhotoClicked(object sender, EventArgs e)
    {
        btnSavePhotoFrame.IsVisible = false;
        var status = await _clientAuthenticationService.UpdateProfile(new UserRequestViewModel
        {
            Id = user.Id,
            ImageUrl = ImageBase64,
            FirstName = "",
            LastName = ""
        });
        if (status.Status == Models.Enums.GlobalEnum.ResultStatusEnum.Success)
        {
            LoadProfile();

        }
        else
        {
            await App.Current.MainPage.DisplayAlert("Error", status.Message, "OK");
        }
    }

    private async void OnUpdateProfileClicked(object sender, EventArgs e)
    {
        btnSavePhotoFrame.IsVisible = false;
        if (FirstName.IsNullOrEmpty() || LastName.IsNullOrEmpty())
        {
            await App.Current.MainPage.DisplayAlert("Error", "لطفا نام و نام خانوادگی را وارد نمایید", "بسیار خب");
            return;
        }
        var status = await _clientAuthenticationService.UpdateProfile(new UserRequestViewModel
        {
            Id = user.Id,
            ImageUrl = ImageBase64.IsNullOrEmpty() ? "" : ImageBase64,
            FirstName = FirstName,
            LastName = LastName
        });
        if (status.Status == Models.Enums.GlobalEnum.ResultStatusEnum.Success)
        {
            LoadProfile();
        }
        else
        {
            await App.Current.MainPage.DisplayAlert("Error", status.Message, "OK");
        }
    }

    private async void setImageToObject(string base64)
    {
        if (!base64.IsNullOrEmpty())
        {
            byte[] imageBytes = Convert.FromBase64String(base64);
            previewImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
        }

    }

    public async Task<string> CapturePhotoAndConvertToBase64()
    {
        try
        {
            // گرفتن عکس از دوربین
            var photo = await MediaPicker.CapturePhotoAsync();

            if (photo == null)
                return null;

            using var stream = await photo.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            byte[] imageBytes = memoryStream.ToArray();
            string base64String = Convert.ToBase64String(imageBytes);

            return base64String;
        }
        catch (FeatureNotSupportedException)
        {
            await App.Current.MainPage.DisplayAlert("Error", "Camera not supported on this device.", "OK");
        }
        catch (PermissionException)
        {
            await App.Current.MainPage.DisplayAlert("Error", "Permission denied.", "OK");
        }
        catch (Exception ex)
        {
            await App.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }

        return null;
    }

    public async Task<string> PickPhotoAndConvertToBase64()
    {
        var photo = await MediaPicker.PickPhotoAsync();

        if (photo == null)
            return null;

        using var stream = await photo.OpenReadAsync();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);

        byte[] imageBytes = memoryStream.ToArray();
        return Convert.ToBase64String(imageBytes);
    }
}