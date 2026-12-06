using System.Collections.Generic;
using Microsoft.Maui.Graphics;

namespace MauiGame.Services.Touch
{
    public interface ITouchHighlightService
    {
        void AddTouch(PointF point);
        IReadOnlyList<PointF> TouchPoints { get; }
        void ClearTouches();   
    }
}
