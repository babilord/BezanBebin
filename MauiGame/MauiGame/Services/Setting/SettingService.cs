using MauiGame.Services.Setting;

public class SettingService : ISettingService
{
    const string KEY_BG = "settings_bg_music_on";
    const string KEY_SFX = "settings_sfx_on";

    public bool IsBgMusicOn
    {
        get => Preferences.Get(KEY_BG, true);
        set
        {
            if (value == IsBgMusicOn) return;
            Preferences.Set(KEY_BG, value);
            BgMusicToggled?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsSfxOn
    {
        get => Preferences.Get(KEY_SFX, true);
        set
        {
            if (value == IsSfxOn) return;
            Preferences.Set(KEY_SFX, value);
            SfxToggled?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? BgMusicToggled;
    public event EventHandler? SfxToggled;
}
