// MauiGame/Drawables/BackgroundDrawable.cs
using System.IO;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Platform;
using Microsoft.Maui.Storage;
using MauiGame.Services.Touch;
using IImage = Microsoft.Maui.Graphics.IImage;

namespace MauiGame.Drawables
{
    /// <summary>
    /// Drawable that shows a foreground (mask) and can reveal the underlying background
    /// in clipped holes or fully on demand.
    /// </summary>
    public class BackgroundDrawable : IDrawable
    {
        readonly ITouchHighlightService _highlightService;
        IImage? _fgImage;
        IImage? _bgImage;
        int _stage;              // Current stage, determines which background image to load
        bool _dirty = true;      // When true, forces reloading of fg & bg images
        bool _showFullAnswer;    // When true, reveal entire background image

        public BackgroundDrawable(ITouchHighlightService highlightService)
            => _highlightService = highlightService;

        /// <summary>
        /// Call this when you want to reveal the full background (e.g. on correct answer).
        /// </summary>
        public void RevealFullAnswer()
        {
            _showFullAnswer = true;
        }

        /// <summary>
        /// Change the stage (and reload background on next draw).
        /// </summary>
        public void SetStage(int stage)
        {
            if (stage != _stage)
            {
                _stage = stage;
                _dirty = true;
                _showFullAnswer = false; // Reset full-answer view for new stage
            }
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (_dirty)
                EnsureImagesLoaded();

            // If full-reveal mode is on, draw only the full background
            if (_showFullAnswer)
            {
                canvas.DrawImage(
                    _bgImage!,
                    dirtyRect.X, dirtyRect.Y,
                    dirtyRect.Width, dirtyRect.Height);
                return;
            }

            // Otherwise, draw the mask (foreground)
            canvas.DrawImage(
                _fgImage!,
                dirtyRect.X, dirtyRect.Y,
                dirtyRect.Width, dirtyRect.Height);

            // And for each touch point, clip a hole and draw the background beneath
            try
            {
                foreach (var p in _highlightService.TouchPoints)
                {
                    canvas.SaveState();

                    var hole = new RectF(
                        (float)(p.X - 37.5f),
                        (float)(p.Y - 37.5f),
                        75, 75);

                    var path = new PathF();
                    path.AppendRectangle(hole);
                    canvas.ClipPath(path);

                    canvas.DrawImage(
                        _bgImage!,
                        dirtyRect.X, dirtyRect.Y,
                        dirtyRect.Width, dirtyRect.Height);

                    canvas.RestoreState();
                }
            }
            catch (Exception)
            {}
            
        }

        void EnsureImagesLoaded()
        {
            // 1) Load foreground mask once
            if (_fgImage == null)
            {
                using var fgStream = FileSystem
                    .OpenAppPackageFileAsync("foreground.jpg").Result;
                _fgImage = PlatformImage.FromStream(fgStream);
            }

            // If stage not set, do nothing for background
            if (_stage < 1)
                return;

            // 2) Reload background when stage changes
            using var bgStream = FileSystem
                .OpenAppPackageFileAsync($"{_stage}.jpg").Result;
            _bgImage = PlatformImage.FromStream(bgStream);

            _dirty = false;
        }
    }
}
