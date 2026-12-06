using System.Collections.Generic;
using Microsoft.Maui.Graphics;

namespace MauiGame.Services.Touch
{
    public class TouchHighlightService : ITouchHighlightService
    {
        readonly List<PointF> _points = new();
        public IReadOnlyList<PointF> TouchPoints => _points.AsReadOnly();
        public void AddTouch(PointF p)
        {
            _points.Add(p);
        }
        public void ClearTouches() => _points.Clear();  // ← اضافه کنید
    }
}
