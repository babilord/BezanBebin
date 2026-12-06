using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// مسیر: MauiGame/PopupCls/AnagramPopup.cs
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui;  // برای Size

namespace MauiGame.PopupCls
{
    public class AnagramPopup : Popup
    {
        public AnagramPopup(string scrambled, string correct)
        {
            // ابعاد کلی Popup
            Size = new Size(280, 220);

            var frame = new Frame
            {
                BackgroundColor = Colors.DarkSlateGray,
                CornerRadius = 12,
                HasShadow = true,
                Padding = 16,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            var entry = new Entry
            {
                Placeholder = "جواب را بنویس",
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var btn = new Button
            {
                Text = "ارسال",
                BackgroundColor = Colors.Teal,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center
            };

            bool? result = null;
            btn.Clicked += (s, e) =>
            {
                // مقایسه بدون توجه به فاصله و حروف بزرگ/کوچک
                result = (entry.Text?.Trim().ToLower() == correct.Trim().ToLower());
                Close(result);
            };

            frame.Content = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    new Label
                    {
                        Text = $"حروف را مرتب کن:\n{scrambled}",
                        TextColor = Colors.White,
                        FontSize = 20,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    entry,
                    btn
                }
            };

            Content = frame;
        }
    }
}
