using MauiGame.Services.Touch;
using Microsoft.Maui.Graphics.Platform;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class Base64ImageDrawable : IDrawable
    {
        private readonly Microsoft.Maui.Graphics.IImage? _image;
        readonly ITouchHighlightService _highlightService;
        private readonly List<CrackEffect> _cracks = new();
        bool _showFullAnswer = false;
        Microsoft.Maui.Graphics.IImage? _fgImage;
        public Base64ImageDrawable(string base64, ITouchHighlightService highlightService, bool showImage = false)
        {
            _showFullAnswer = showImage;
            if (!string.IsNullOrWhiteSpace(base64))
            {
                try
                {
                    var imageBytes = Convert.FromBase64String(CleanBase64String(base64));
                    using var stream = new MemoryStream(imageBytes);
                    _image = PlatformImage.FromStream(stream);
                }
                catch
                {
                    _image = null;
                }
            }

            _highlightService = highlightService;
            if (_fgImage == null)
            {
                using var fgStream = FileSystem
                    .OpenAppPackageFileAsync("foreground.jpg").Result;
                _fgImage = PlatformImage.FromStream(fgStream);
            }

        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (_image != null)
            {

                if (_showFullAnswer)
                {
                    canvas.DrawImage(
                        _image!,
                        dirtyRect.X, dirtyRect.Y,
                        dirtyRect.Width, dirtyRect.Height);
                    return;
                }

                // رسم تصویر
                canvas.DrawImage(
                    _fgImage!,
                    dirtyRect.X, dirtyRect.Y,
                    dirtyRect.Width, dirtyRect.Height);

                foreach (var p in _highlightService.TouchPoints)
                {
                    canvas.SaveState();

                    /*canvas.FillColor = Colors.Gray.WithAlpha(0.1f);
                    canvas.FillCircle(p.X, p.Y, 55);

                    canvas.FillColor = Colors.Gray.WithAlpha(0.1f);
                    canvas.FillCircle(p.X, p.Y, 60);

                    canvas.FillColor = Colors.Gray.WithAlpha(0.1f);
                    canvas.FillCircle(p.X, p.Y, 65);

                    canvas.FillColor = Colors.Gray.WithAlpha(0.05f);
                    canvas.FillCircle(p.X, p.Y, 70);*/


                    var path = new PathF();
                    path.AppendCircle(new PointF(p.X, p.Y), 50);
                    canvas.ClipPath(path);

                    // رسم تصویر در ناحیه برش
                    canvas.DrawImage(_image, dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height);

                    canvas.RestoreState();
                }
            }
            else
            {
                canvas.DrawString("تصویر نامعتبر است", 10, 10, HorizontalAlignment.Left);
            }
        }

        private string CleanBase64String(string base64)
        {
            var index = base64.IndexOf("base64,");
            return index >= 0 ? base64[(index + 7)..] : base64;
        }

    }
}
