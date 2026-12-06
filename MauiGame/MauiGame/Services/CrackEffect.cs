using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class CrackEffect
    {
        public PointF Center { get; }
        public float Radius { get; private set; }
        public bool IsFinished => Radius >= MaxRadius;

        private const float MaxRadius = 100f;
        private const float Step = 4f;

        public CrackEffect(PointF center)
        {
            Center = center;
            Radius = 0;
        }

        public void Update()
        {
            Radius += Step;
        }

        public void Draw(ICanvas canvas)
        {
            var crackColor = Colors.Red.WithAlpha(0.6f);
            canvas.StrokeColor = crackColor;
            canvas.StrokeSize = 2;

            // افکت شکستگی اولیه به شکل دایره‌های پله‌ای
            canvas.DrawEllipse(Center.X - Radius / 2, Center.Y - Radius / 2, Radius, Radius);

            // خطوط ترک مانندی هم اضافه کنیم
            var rand = new Random();
            for (int i = 0; i < 5; i++)
            {
                var angle = i * 2 * Math.PI / 5;
                var x = Center.X + (float)(Radius * Math.Cos(angle));
                var y = Center.Y + (float)(Radius * Math.Sin(angle));
                canvas.DrawLine(Center.X, Center.Y, x, y);
            }
        }
    }

}
