using MauiGame.Services.Setting;
using MauiGame.Services.Audio;
using MauiGame.Utils;
namespace MauiGame;
public partial class Setting : ContentPage
{
    readonly ISettingService _settings;
    readonly IAudioService _audio;
    bool _bgMusicIcon = true;
    bool _iconMusicOn = true;
    public bool sound = true;
    public bool IconSound = true;
    public Setting()
	{
		InitializeComponent();
        _settings = ServiceHelper.GetService<ISettingService>();
        _audio = ServiceHelper.GetService<IAudioService>();

        ApplyIcons();
	}
    void ApplyIcons()
    {
        btnMusic.Source = _settings.IsBgMusicOn ? "background_on_music.png"
                                                : "background_off_music.png";

        btnSfx.Source = _settings.IsSfxOn ? "icon_on_music.png"
                                                : "icon_off_music.png";
    }

    // toggle background music
    void bgMusicIcon(object sender, EventArgs e)
    {
        _settings.IsBgMusicOn = !_settings.IsBgMusicOn;   // ??? ?? ?????? ?? ?? ???? ??????
        if (_settings.IsBgMusicOn) _audio.PlayBackground();
        else _audio.StopBackground();
        ApplyIcons();
    }

    // toggle sound effects
    void iconMusicIcon(object sender, EventArgs e)
    {
        _settings.IsSfxOn = !_settings.IsSfxOn;
        ApplyIcons();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyIcons(); // ???? ???????? ????? ?? ????? ?????????
    }
}