using Microsoft.Maui.Graphics.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class BreakableImageDrawable : IDrawable
    {
        private readonly Microsoft.Maui.Graphics.IImage? _image;
        private readonly List<BreakArea> _breaks = new();

        public BreakableImageDrawable(string base64Image)
        {
            if (!string.IsNullOrWhiteSpace(base64Image))
            {
                try
                {
                    var bytes = Convert.FromBase64String(CleanBase64String(base64Image));
                    using var stream = new MemoryStream(bytes);
                    _image = PlatformImage.FromStream(stream);
                }
                catch
                {
                    _image = null;
                }
            }
        }

        public void AddBreak(PointF p)
        {
            _breaks.Add(new BreakArea(p));
        }

        public void AnimateBreaks()
        {
            foreach (var b in _breaks.ToList())
            {
                b.Animate();
                if (b.IsDone)
                    _breaks.Remove(b);
            }
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {

            

            if (_image == null)
            {
                canvas.DrawString("تصویر بارگذاری نشد", 10, 10, HorizontalAlignment.Left);
                return;
            }

            // 1. رسم تصویر زمینه
            canvas.DrawImage(_image, dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height);

            // مرحله ۲: شبیه‌سازی لایه‌ی شیشه‌ای با ایجاد نواحی سوراخ شده
            canvas.SaveState();

            // حالت کلیپ "Odd" برای اینکه سوراخ‌ها داخل لایه باقی بمونن
            var glassPath = new PathF();
            glassPath.AppendRectangle(dirtyRect); // کل مستطیل شیشه

            // اضافه کردن ترک‌ها به صورت حفره داخل مستطیل
            foreach (var b in _breaks)
            {
                glassPath.AppendEllipse(b.Center.X - b.Radius / 2, b.Center.Y - b.Radius / 2, b.Radius, b.Radius);
            }

            canvas.ClipPath(glassPath, WindingMode.EvenOdd);

            // مرحله ۳: پر کردن لایه شیشه
            canvas.FillColor = Colors.LightGray.WithAlpha(0.95f);
            canvas.FillRectangle(dirtyRect);

            canvas.RestoreState();
        }

        private string CleanBase64String(string base64)
        {
            var index = base64.IndexOf("base64,");
            return index >= 0 ? base64[(index + 7)..] : base64;
        }
    }

}
