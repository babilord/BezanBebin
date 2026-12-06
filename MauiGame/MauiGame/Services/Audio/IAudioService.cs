using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services.Audio
{
    public interface IAudioService
    {
        /// <summary>یک‌بار در استارت‌آپ اجرا شود</summary>
        Task InitializeAsync();

        /// <summary>پخش موسیقی متن با لوپ</summary>
        void PlayBackground();

        /// <summary>ایست موسیقی متن</summary>
        void StopBackground();

        /// <summary>پخش صدای موفقیت</summary>
        void PlaySuccess();

        /// <summary>پخش صدای خطا</summary>
        void PlayFailure();
        void PlayAnagram();

        void PlayGlassBreak();
    }
}
