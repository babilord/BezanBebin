using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services.Setting
{
    public interface ISettingService
    {
        bool IsBgMusicOn { get; set; }   // موسیقی پس‌زمینه
        bool IsSfxOn { get; set; }   // افکت‌های صوتی

        event EventHandler? BgMusicToggled;
        event EventHandler? SfxToggled;
    }
}
