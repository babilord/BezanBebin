using Plugin.Maui.Audio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services.Audio
{
    public class AudioService: IAudioService
    {
        readonly IAudioManager _audioManager;
        IAudioPlayer? _bgPlayer, _successPlayer,_anagramPlayer, _failurePlayer,_glassbreak;

        public AudioService(IAudioManager audioManager)
            => _audioManager = audioManager;

        public async Task InitializeAsync()
        {
            // موسیقی متن (m1.mp3) را لود و لوپ کن
            using var bg = await FileSystem.OpenAppPackageFileAsync("Background.mp3");
            _bgPlayer = _audioManager.CreatePlayer(bg);
            _bgPlayer.Loop = true;

            // صدای موفقیت (m2.mp3)
            using var ok = await FileSystem.OpenAppPackageFileAsync("Success.mp3");
            _successPlayer = _audioManager.CreatePlayer(ok);

            // صدای آناگرام
            using var anagram = await FileSystem.OpenAppPackageFileAsync("Anagram.mp3");
            _anagramPlayer = _audioManager.CreatePlayer(anagram);

            // صدای خطا (m3.mp3)
            using var err = await FileSystem.OpenAppPackageFileAsync("fail.mp3");
            _failurePlayer = _audioManager.CreatePlayer(err);

            // صدای خطا (m3.mp3)
            using var glass = await FileSystem.OpenAppPackageFileAsync("glass_break.mp3");
            _glassbreak = _audioManager.CreatePlayer(glass);
        }

        public void PlayBackground()
        {
            if (_bgPlayer?.IsPlaying != true)
                _bgPlayer?.Play();
        }

        public void StopBackground()
        {
            if (_bgPlayer?.IsPlaying == true)
                _bgPlayer?.Stop();
        }

        public void PlaySuccess()
        {
            _successPlayer?.Stop();
            _successPlayer?.Play();
        }

        public void PlayFailure()
        {
            _failurePlayer?.Stop();
            _failurePlayer?.Play();
        }
        public void PlayAnagram()
        {
            _anagramPlayer?.Stop();
            _anagramPlayer?.Play();
        }

        public void PlayGlassBreak()
        {
            _glassbreak?.Stop();
            _glassbreak?.Play();
        }
    }
}
