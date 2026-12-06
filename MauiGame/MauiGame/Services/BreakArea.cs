using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class BreakArea
    {
        public PointF Center { get; }
        public float Radius { get; private set; }
        public bool IsDone => Radius >= MaxRadius;

        private const float MaxRadius = 70f;
        private const float Step = 3f;

        public BreakArea(PointF center)
        {
            Center = center;
            Radius = 0;
        }

        public void Animate()
        {
            Radius += Step;
        }

        public void ApplyClip(ICanvas canvas)
        {
            var path = new PathF();
            path.AppendEllipse(Center.X - Radius / 2, Center.Y - Radius / 2, Radius, Radius);
            canvas.ClipPath(path, WindingMode.EvenOdd);
        }
    }


}
