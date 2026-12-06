using CommunityToolkit.Maui.Views;
using MauiGame.Models.Enums.AuthEnum;
using MauiGame.Models.Enums.GlobalEnum;
using MauiGame.Models.ViewModels.AuthViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using MauiGame.PopupCls;
using MauiGame.Services;
using MauiGame.Services.HttpClientService;
using MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
using Microsoft.IdentityModel.Tokens;
using System.Timers;

namespace MauiGame.Pages;

public partial class Register : ContentPage
{
    readonly HttpClient _httpClient;
    //readonly IDatabaseService _dbService;
    readonly MainPage _mainPage;
    readonly IClientAuthenticationService _clientAuthenticationService;
    readonly ILocalStorageService _localStorage;
    readonly GameingApiService _gameingApiService;
    readonly BaseSqliteService<UserResultViewModel> _sqliteServiceUser;
    readonly BaseSqliteService<GameProfileResultViewModel> _sqliteServiceGameProfile;
    readonly LoginPage _loginPage;

    private LinearGradientBrush _gradientBrush;
    private System.Timers.Timer _timer;
    private double _offset = 0;

    public Register(
        HttpClient httpClient,
        MainPage mainPage,
        IClientAuthenticationService clientAuthenticationService,
        ILocalStorageService localStorage,
        GameingApiService gameingApiService,
        BaseSqliteService<UserResultViewModel> sqliteServiceUser,
        BaseSqliteService<GameProfileResultViewModel> sqliteServiceGameProfile,
        LoginPage loginPage)
    {
        InitializeComponent();
        _httpClient = httpClient;
        _mainPage = mainPage;
        _clientAuthenticationService = clientAuthenticationService;
        _localStorage = localStorage;
        _gameingApiService = gameingApiService;
        _sqliteServiceUser = sqliteServiceUser;
        _sqliteServiceGameProfile = sqliteServiceGameProfile;
        _loginPage = loginPage;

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

    async void OnRegisterClicked(object sender, EventArgs e)
    {

        if (txtPhoneNumber.Text.IsNullOrEmpty() || txtPassword.Text.IsNullOrEmpty() || txtPasswordConferm.Text.IsNullOrEmpty())
        {
            await this.ShowPopupAsync(new MyPopup(
                            "لطفا شماره تلفن و رمز های عبور را وارد کنید",
                            "icon_error.png"
                        ));
        }
        else
        {
            if (txtPassword.Text.IsNullOrEmpty() != txtPasswordConferm.Text.IsNullOrEmpty())
            {
                await this.ShowPopupAsync(new MyPopup(
                            "رمز عبور با تکرار آن برابر نیست",
                            "icon_error.png"
                        ));
            }
            else
            {
                if (btnRegister.Text == "ثبت نام")
                {
                    var status = await _clientAuthenticationService.SendOtp(new OtpViewModel
                    {
                        PhoneNumber = txtPhoneNumber.Text,
                        Email = "",
                        verifyByType = VerifyByTypeEnum.Sms
                    });

                    if (status.Status == ResultStatusEnum.Success)
                    {
                        btnRegister.Text = "تکمیل ثبت نام";
                        boxOpt.IsVisible = true;
                    }
                    else
                    {
                        if (status.Message == "The mobile number entered is wrong")
                        {
                            await this.ShowPopupAsync(new MyPopup("شماره تلفن را اشتباه وارد کرده اید",
                            "icon_error.png"));
                        }
                        else if (status.Message == "The mobile number is Exist")
                        {
                            await this.ShowPopupAsync(new MyPopup("با این شماره قبلا ثبت نام شده است",
                            "icon_error.png"));
                        }
                        else
                        {
                            await this.ShowPopupAsync(new MyPopup("خطایی رخ داده است یکبار دیگر امتحان کنید",
                            "icon_error.png"));
                        }
                    }
                }
                else
                {
                    var status = await _clientAuthenticationService.SignUp(new SignUpViewModel
                    {
                        PhoneNumber = txtPhoneNumber.Text,
                        Password = txtPassword.Text,
                        PasswordComfirm = txtPasswordConferm.Text,
                        OtpCode = txtOtp.Text,
                        verifyByType = VerifyByTypeEnum.Sms
                    });

                    if (status.Status == ResultStatusEnum.Success)
                    {
                        await this.ShowPopupAsync(new MyPopup(
                            "ثبت نام با موفقیت انجام شد",
                            "icon_success.png"
                        ));

                        btnRegister.Text = "ثبت نام";
                        boxOpt.IsVisible = false;
                        txtPhoneNumber.Text = "";
                        txtPassword.Text = "";
                        txtPasswordConferm.Text = "";
                        txtOtp.Text = "";
                    }
                    else
                    {
                        if (status.Message == "otpError" || status.Message == "InvalidCode")
                        {
                            await this.ShowPopupAsync(new MyPopup(
                                                            "کد یکبار مصرف را اشتباه وارد کرده اید",
                                                            "icon_error.png"
                                                        ));
                        }
                        else
                        {
                            await this.ShowPopupAsync(new MyPopup(
                                                            "خطایی رخ داده است یکبار دیگر امتحان کنید",
                                                            "icon_error.png"
                                                        ));
                        }

                    }
                }
            }
        }
    }

    async void OnLoginClicked(object sender, EventArgs e)
    {
        //Application.Current.MainPage = new NavigationPage(_loginPage);
        //await Shell.Current.GoToAsync("..");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        btnRegister.Text = "ثبت نام";
        boxOpt.IsVisible = false;
        txtPhoneNumber.Text = string.Empty;
        txtPassword.Text = string.Empty;
        txtPasswordConferm.Text = string.Empty;
        txtOtp.Text = string.Empty;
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