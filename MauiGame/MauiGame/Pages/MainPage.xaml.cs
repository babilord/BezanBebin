using CommunityToolkit.Maui.Views;
using MauiGame.Drawables;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.StageViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.Pages;
using MauiGame.PopupCls;
using MauiGame.Services;
using MauiGame.Services.Audio;
using MauiGame.Services.HttpClientService;
using MauiGame.Services.Touch;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using MauiGame.Services.Setting;
using System.Timers;
using MauiGame.Models;
using Microsoft.IdentityModel.Tokens;  // ← اضافه شود

namespace MauiGame
{
    public partial class MainPage : ContentPage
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
        private readonly ISettingService _settings;

        //readonly LoginPage _loginPage;
        int _currentPlayerId;
        int _limitTouch = 4;

        // backing fields
        long _currentStage;
        long _coinCount;
        string _answer = "";
        string _anagram = "";

        List<StageResultViewModel> stageListLocal = new List<StageResultViewModel>();
        GameProfileResultViewModel gameprofile = new GameProfileResultViewModel();
        public StageResultViewModel stage = new StageResultViewModel();
        private BreakableImageDrawable _drawable;

        private LinearGradientBrush _gradientBrush;
        private System.Timers.Timer _timer;
        private double _offset = 0;

        public MainPage(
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
                    //this.SetValue(NavigationPage.NavigationCacheModeProperty, NavigationCacheMode.Enabled);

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
            // اتصال به رویداد تغییر وضعیت موزیک پس‌زمینه
            _settings.BgMusicToggled += OnBgMusicToggled;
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
        public string Answer
        {
            get => _answer;
            set
            {
                if (_answer != value)
                {
                    _answer = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Anagram
        {
            get => _anagram;
            set
            {
                if (_anagram != value)
                {
                    _anagram = value;
                    OnPropertyChanged();
                }
            }
        }
        public int LimitTouch
        {
            get => _limitTouch;
            set
            {
                if (_limitTouch != value)
                {
                    _limitTouch = value;
                    OnPropertyChanged();
                }
            }
        }
        // GraphicsView drawable
        public IDrawable Drawable => _backgroundDrawable;
        // واکنش به تغییر تنظیمات در لحظه

        void OnBgMusicToggled(object? sender, EventArgs e)
        {
            if (_settings.IsBgMusicOn) _audio.PlayBackground();
            else _audio.StopBackground();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            string mainState = await _localStorage.GetItemAsync<string>(ConstantKeys.MainPageState);

            if (mainState.IsNullOrEmpty())
            {
                await _localStorage.SetItemAsync(ConstantKeys.MainPageState, "true");
                await grid_anagram.FadeTo(1, 100);
                await grid_anagram.FadeTo(0.5, 100);

                // تضمین نداشتن دوبار سابسکرایب
                _settings.BgMusicToggled -= OnBgMusicToggled;
                _settings.BgMusicToggled += OnBgMusicToggled;
                // بارگذاری و پخش موسیقی متن
                await _audio.InitializeAsync();
                if (_settings.IsBgMusicOn)
                {
                    _audio.PlayBackground();
                }
                else
                {
                    _audio.StopBackground();
                }
                stageListLocal = await _stageDbServiec.GetAllAsync();
                stageListLocal = stageListLocal.OrderBy(x => x.OrderBy).ToList();
                var gameprofileList = await _sqliteServiceGameProfile.GetAllAsync();
                if (gameprofileList.Count > 0)
                {
                    gameprofile = gameprofileList[0];
                }
                // prepare canvas
                _highlightService.ClearTouches();
                //CanvasView.Invalidate();

                // online game
                if (await _connectivityService.IsInternetAvailable())
                {
                    UpdateGameProfileTH();

                }
                else
                {
                    // ooffline game
                    stage = stageListLocal.Find(x => x.Id == gameprofile.CurrentStage);

                    if (stage == null)
                    {
                        stage = stageListLocal.FirstOrDefault();
                    }
                }

                /**/


                CurrentStage = stage.OrderBy;
                CoinCount = gameprofile.Coins;

                /*if (stage == null)
                {
                    stage = stageListLocal[0];
                    if (stage != null)
                    {

                        updateStageId(stage);

                    }
                }
                string base64 = $"data:{stage.ContentType};base64,{stage.ImageBase64}";
                base64 = CleanBase64String(base64);
                CanvasView.Drawable = new Base64ImageDrawable(base64, _highlightService);
                CanvasView.Invalidate();*/

                var profile = await _sqliteServiceUser.GetAllAsync();
                if (profile.Count > 0)
                {
                    lblUserTitle.Text = $"خوش آمدید  {profile[0].UserName} ";
                }
                else
                {
                    lblUserTitle.Text = "کاربر مهمان خوش آمدید";
                }
                LimitTouch = 4;
                lblLimitTouch.TextColor = Color.FromHex("212121");
            }
        }
        protected override void OnDisappearing()
        {
            _settings.BgMusicToggled -= OnBgMusicToggled;
            base.OnDisappearing();
        }

        private void OnCanvasTapped(object sender, TappedEventArgs e)
        {
            var position = e.GetPosition(CanvasView);
            if (position.HasValue && _limitTouch != 0)
            {
                AddImageAtPosition(position.Value);
            }
        }

        private void AddImageAtPosition(PointF position)
        {
            _highlightService.AddTouch((PointF)position);
            LimitTouch--;
            CanvasView.Invalidate();

            _audio.PlayGlassBreak();
        }

        private async void UpdateGameProfileTH()
        {
            await Task.Run(async () =>
            {
                try
                {
                    var getProfile = await _gameingApiService.GetProfile();
                    await _sqliteServiceGameProfile.ClearAsync();
                    await _sqliteServiceGameProfile.AddAsync(getProfile);
                    var gameprofileList = await _sqliteServiceGameProfile.GetAllAsync();
                    if (gameprofileList.Count > 0)
                    {
                        gameprofile = gameprofileList[0];
                    }

                    stage = stageListLocal.Find(x => x.Id == gameprofile.CurrentStage);
                    CurrentStage = stage.OrderBy;
                    CoinCount = gameprofile.Coins;
                    NextStage(stage.Id, 0);
                }
                catch (Exception ex)
                {
                    // مدیریت خطا
                    System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                }
            });
        }

        private string CleanBase64String(string base64)
        {
            // حذف پیشوند مثل "data:image/png;base64,"
            var index = base64.IndexOf("base64,");
            return index >= 0 ? base64[(index + 7)..] : base64;
        }

        void OnCanvasTouched(object sender, TouchEventArgs e)
        {
            if (OperatingSystem.IsIOS() || OperatingSystem.IsAndroid())
            {
                if (_limitTouch != 0 && e.Touches.Length > 0)
                {
                    var t = e.Touches[0];
                    AddImageAtPosition(t);
                }
            }
            else if (OperatingSystem.IsWindows())
            {
                if (_limitTouch != 0 && e.Touches.Length > 0)
                {
                    var t = e.Touches[0];
                    AddImageAtPosition(t);
                }
            }

            if (_limitTouch == 0)
            {
                AnimationLimitTouche();
                _audio.PlayFailure();
            }
        }

        private async void AnimationLimitTouche()
        {
            await Task.Run(async () =>
            {
                try
                {
                    lblLimitTouch.TextColor = Colors.Red;

                    uint duration = 50;
                    for (int i = 0; i < 3; i++)
                    {
                        await lblLimitTouchObj.TranslateTo(-10, 0, duration);
                        await lblLimitTouchObj.TranslateTo(10, 0, duration);
                    }
                    await lblLimitTouchObj.TranslateTo(0, 0, duration);
                }
                catch (Exception ex)
                { }
            });
        }

        private async void AnimationBtnAnswer()
        {
            await Task.Run(async () =>
            {
                try
                {
                    uint duration = 50;
                    for (int i = 0; i < 3; i++)
                    {
                        await btnAnswerObj.TranslateTo(-10, 10, duration);
                        await btnAnswerObj.TranslateTo(15, -10, duration);
                        await btnAnswerObj.TranslateTo(-5, 0, duration);
                    }
                    await btnAnswerObj.TranslateTo(-5, 0, duration);
                }
                catch (Exception ex)
                { }
            });
        }
        public async void btnAnswer(object sender, EventArgs e)
        {

            AnimationBtnAnswer();

            var playerAnswer = Answer.Trim().ToLower(); // txtAnswer.Text.Trim().ToLower(); // txtAnswer.Text?.Trim().ToLowerInvariant() ?? "";

            /*var isCorrect =
                (CurrentStage == 1 && playerAnswer == "هانیه توسلی") ||
                (CurrentStage == 2 && playerAnswer == "الناز شاکردوست") ||
                (CurrentStage == 3 && playerAnswer == "عادل فردوسی پور") ||
                (CurrentStage == 4 && playerAnswer == "نعیمه نظام دوست") ||
                (CurrentStage == 5 && playerAnswer == "شهاب حسینی") ||
                (CurrentStage == 6 && playerAnswer == "نیکی کریمی") ||
                (CurrentStage == 7 && playerAnswer == "علی دایی") ||
                (CurrentStage == 8 && playerAnswer == "طناز طباطبایی") ||
                (CurrentStage == 9 && playerAnswer == "حمید لولایی") ||
                (CurrentStage == 10 && playerAnswer == "شیلا خداداد");*/

            var status = await _gameingApiService.Answer(new GameProfileAnswerRequestViewModel
            {
                StageId = stage.Id,
                Answer = playerAnswer,
            });

            GameProfileResultViewModel currentGameProfile = null;
            if (status.MessageList != null)
            {
                currentGameProfile = JsonConvert.DeserializeObject<GameProfileResultViewModel>(status.MessageList.ToString());
            }


            if (status.Status == ResultStatusEnum.Success)
            {
                _audio.PlaySuccess();
                await this.ShowPopupAsync(
                    new MyPopup(
                        "آفرین! پاسخ صحیح بود 😊",
                        "icon_success.png",
                        coinAmount: +20,
                        coinIcon: "coin.png"
                    )
                );
                ShowOrigImageStage();
                await Task.Delay(1000);
                if (currentGameProfile != null)
                {
                    NextStage(currentGameProfile.CurrentStage, 1);
                }
                UpdateGameProfileTH();

            }
            else if (status.Status == ResultStatusEnum.Warning)
            {
                _audio.PlaySuccess();
                await this.ShowPopupAsync(
                    new MyPopup(
                        "آفرین! شما قبلا به این پاسخ صحیح داده بودی 😊",
                        "icon_success.png"
                    )
                );
                ShowOrigImageStage();
                await Task.Delay(1000);
                if (currentGameProfile != null)
                {
                    NextStage(currentGameProfile.CurrentStage, 1);
                }
                UpdateGameProfileTH();

            }
            else
            {
                await this.ShowPopupAsync(
                    new MyPopup("نه، اگه سخته روی دکمه جایزه کلیک کن", "icon_error.png")
                );
                //txtAnswer.Text = "";
                //Answer = "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="StageId"></param>
        /// <param name="type">0 current , 1 next</param>
        public async void NextStage(long StageId, int type)
        {
            var stageCurrentAndNext = stageListLocal.Where(x => x.Id >= StageId).Take(2).ToList();
            bool isFillImage = false;

            if (type == 1 && stageCurrentAndNext.Count == 2)
            {
                stage = stageCurrentAndNext[1];
                updateStageId(stage);
                isFillImage = true;
            }
            else if (type == 0 && stageCurrentAndNext.Count > 0)
            {
                stage = stageCurrentAndNext[0];
                updateStageId(stage);
                isFillImage = true;
            }
            else
            {
                await this.ShowPopupAsync(
                    new MyPopup(
                        "آفرین! پایان بازی تو بردی منتظر مراحل بعدی باش 😊",
                        "icon_success.png",
                        coinAmount: +20,
                        coinIcon: "coin.png"
                    )
                );
            }


            if (isFillImage)
            {
                _highlightService.ClearTouches();
                string base64 = $"data:{stage.ContentType};base64,{stage.ImageBase64}";
                base64 = CleanBase64String(base64);
                CanvasView.Drawable = new Base64ImageDrawable(base64, _highlightService);
                CanvasView.Invalidate();
                try
                {
                    Answer = "";
                    LimitTouch = 4;
                    lblLimitTouch.TextColor = Color.FromHex("212121");
                    Anagram = "";
                    await grid_anagram.FadeTo(1, 100);
                    await grid_anagram.FadeTo(0.5, 100);
                }
                catch (Exception)
                { }
            }
        }

        public async void ShowOrigImageStage()
        {
            _highlightService.ClearTouches();
            string base64 = $"data:{stage.ContentType};base64,{stage.ImageBase64}";
            base64 = CleanBase64String(base64);
            CanvasView.Drawable = new Base64ImageDrawable(base64, _highlightService, true);
            CanvasView.Invalidate();
        }


        private async void AnimationBtnLetters()
        {
            await Task.Run(async () =>
            {
                try
                {
                    uint duration = 50;
                    for (int i = 0; i < 3; i++)
                    {
                        await btnHelpGrid.TranslateTo(-10, 0, duration);
                        await btnHelpGrid.TranslateTo(10, 0, duration);
                    }
                    await btnHelpGrid.TranslateTo(0, 0, duration);
                }
                catch (Exception ex)
                { }
            });
        }
        public async void btnLetters(object sender, EventArgs e)
        {
            AnimationBtnLetters();

            // 1) بررسی موجودی سکه
            if (CoinCount < 10)
            {
                _audio.PlayFailure();
                //await DisplayAlert("سکه کم است", "برای گرفتن جایزه ۱۰ سکه نیاز دارید.", "باشه");
                await this.ShowPopupAsync(
                    new MyPopup("برای گرفتن جایزه ۱۰ سکه نیاز دارید.", "icon_error.png")
                );
                return;
            }

            var status = await _gameingApiService.HelpForStage(new GameProfileAnswerRequestViewModel
            {
                StageId = stage.Id,
                Answer = "-",
            });
            GameProfileResultViewModel currentGameProfile = null;
            if (status.MessageList != null)
            {
                currentGameProfile = JsonConvert.DeserializeObject<GameProfileResultViewModel>(status.MessageList.ToString());
                CoinCount = currentGameProfile.Coins;
            }
            if (status.Status == ResultStatusEnum.Success || status.Status == ResultStatusEnum.Warning)
            {
                _audio.PlayAnagram();
                var scrambled = Scramble(stage.Answer);
                Anagram = scrambled;
                //grid_anagram.IsVisible = true;
                await grid_anagram.FadeTo(0.5, 100);
                await grid_anagram.FadeTo(1, 100);
            }
            else
            {
                await this.ShowPopupAsync(
                    new MyPopup("خطایی رخ داده است لطفا یک بار دیگر امتحان کنید", "icon_error.png")
                );
            }

            // 2) کسر ۱۰ سکه و به‌روزرسانی در DB

        }


        private async void AnimationBtnNextWithCoin()
        {
            await Task.Run(async () =>
            {
                try
                {
                    uint duration = 50;
                    for (int i = 0; i < 3; i++)
                    {
                        await btnRejectGrid.TranslateTo(-10, 0, duration);
                        await btnRejectGrid.TranslateTo(10, 0, duration);
                    }
                    await btnRejectGrid.TranslateTo(0, 0, duration);
                }
                catch (Exception ex)
                { }
            });
        }
        public async void btnNextWithCoin(object sender, EventArgs e)
        {
            
            AnimationBtnNextWithCoin();

            if (CoinCount < 40)
            {
                _audio.PlayFailure();
                //await DisplayAlert("سکه کم است", "برای رد کردن مرحله 40 سکه نیاز دارید.", "باشه");
                await this.ShowPopupAsync(
                    new MyPopup("برای رد کردن مرحله 40 سکه نیاز دارید.", "icon_error.png")
                );
                return;
            }
            var status = await _gameingApiService.RejectStage(new GameProfileAnswerRequestViewModel
            {
                StageId = stage.Id,
                Answer = "-",
            });
            GameProfileResultViewModel currentGameProfile = null;
            if (status.MessageList != null)
            {
                currentGameProfile = JsonConvert.DeserializeObject<GameProfileResultViewModel>(status.MessageList.ToString());
                CoinCount = currentGameProfile.Coins;
            }
            if (status.Status == ResultStatusEnum.Success || status.Status == ResultStatusEnum.Warning)
            {
                _audio.PlayAnagram();
                await this.ShowPopupAsync(
                new MyPopup(
                    "فدای سرت😢 جبران می‌کنی ",
                    "icon_success.png",
                    coinAmount: -40,
                    coinIcon: "coin.png"
                ));
                ShowOrigImageStage();
                await Task.Delay(1000);
                if (currentGameProfile != null)
                {
                    NextStage(currentGameProfile.CurrentStage, 1);
                }
                UpdateGameProfileTH();

            }
            else
            {
                await this.ShowPopupAsync(
                    new MyPopup("خطایی رخ داده است لطفا یک بار دیگر امتحان کنید", "icon_error.png")
                );
            }
        }

        public async void btnLogout(object sender, EventArgs e)
        {
            await _clientAuthenticationService.LogoutAsync();
            //await Shell.Current.GoToAsync("//LoginPage");
            /*Application.Current.MainPage = new NavigationPage(
                new LoginPage(_httpClient, this, _clientAuthenticationService, _localStorage, _gameingApiService, _sqliteServiceUser, _sqliteServiceGameProfile,
                ));*/
        }

        async void OnFailStage(object sender, EventArgs e)
        {
            CurrentStage++;
            //_backgroundDrawable.SetStage(CurrentStage);
            //await _db.UpdateStageAsync(_currentPlayerId, CurrentStage);

            //_highlightService.ClearTouches();
            //CanvasView.Invalidate();
        }

        string GetAnswerForStage(long stage) => stage switch
        {
            1 => "هانیه توسلی",
            2 => "الناز شاکردوست",
            3 => "عادل فردوسی پور",
            4 => "نعیمه نظام دوست",
            5 => "شهاب حسینی",
            6 => "نیکی کریمی",
            7 => "علی دایی",
            8 => "طناز طباطبایی",
            9 => "حمید لولایی",
            10 => "شیلا خداداد",
            _ => string.Empty
        };

        string Scramble(string input)
        {
            var chars = input.Replace(" ", "")
                             .ToCharArray()
                             .OrderBy(_ => Guid.NewGuid())
                             .ToArray();
            return string.Join(" ", chars);
        }

        async void updateStageId(StageResultViewModel _stage)
        {

            gameprofile.CurrentStage = _stage.Id;
            await _sqliteServiceGameProfile.UpdateAsync(gameprofile);
        }

        private async Task ShakeBtn(Button button)
        {
            double originalX = button.TranslationX;

            for (int i = 0; i < 5; i++)
            {
                // حرکت به سمت راست
                await button.TranslateTo(originalX + 10, 0, 50, Easing.CubicInOut);
                // حرکت به سمت چپ
                await button.TranslateTo(originalX - 10, 0, 50, Easing.CubicInOut);
            }

            // برگرداندن به موقعیت اصلی
            await button.TranslateTo(originalX, 0, 50, Easing.CubicInOut);
        }
    }
}
