using CommunityToolkit.Maui.Views;
using Microsoft.Maui;  // برای Size
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.Timers;

namespace MauiGame.PopupCls
{
    public class MyPopup : Popup
    {
        /// <summary>
        /// message: متن اصلی
        /// icon: آیکون موفقیت یا خطا
        /// coinAmount: مقدار سکه افزوده شده
        /// coinIcon: نام فایل آیکون سکه (مثلاً "coin.png")
        /// </summary>
        /// 

        private LinearGradientBrush _gradientBrush;
        private System.Timers.Timer _timer;
        private double _offset = 0;

        public MyPopup(string message, string icon, int coinAmount, string coinIcon)
        {
            // ابعاد کلی Popup
            Size = new Size(300, 250);
            Color = Colors.Transparent;

            // فریم اصلی
            var frame = new Frame
            {
                BackgroundColor = Color.FromArgb("#7d8251"),
                CornerRadius = 25,
                HasShadow = true,
                Padding = 12,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                BorderColor = Color.FromRgba(0,0,0,0)
            };

            setBackGround(frame);

            // استک عمودی برای آیکون، پیام و سکه
            var layout = new VerticalStackLayout
            {
                Spacing = 12,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Center
            };

            // 1) آیکون اصلی (موفقیت/خطا)
            layout.Children.Add(new Image
            {
                Source = icon,
                WidthRequest = 38,
                HeightRequest = 38,
                HorizontalOptions = LayoutOptions.Center
            });

            // 2) پیام اصلی
            layout.Children.Add(new Label
            {
                Text = message,
                TextColor = Colors.White,
                FontSize = 20,
                HorizontalTextAlignment = TextAlignment.Center
            });

            // 3) ردیف سکه: "+20" و آیکون سکه
            layout.Children.Add(new HorizontalStackLayout
            {
                Spacing = 8,
                HorizontalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label
                    {
                        Text        = $"{(coinAmount > 0 ? "+" : "")}{coinAmount}",
                        TextColor = Colors.Yellow,
                        FontSize  = 20,
                        VerticalOptions = LayoutOptions.Center
                    },
                    new Image
                    {
                        Source            = coinIcon,
                        WidthRequest      = 30,
                        HeightRequest     = 30,
                        VerticalOptions   = LayoutOptions.Center
                    }
                }
            });

            // افزودن Gesture برای بستن Popup با تپ روی فریم
            frame.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() => this.Close())
            });

            // قرار دادن layout درون فریم
            frame.Content = layout;
            Content = frame;
        }

        public MyPopup(string message, string icon)
        {
            Size = new Size(300, 200);
            Color = Colors.Transparent;

            var frame = new Frame
            {
                BackgroundColor = Color.FromArgb("#7d8251"), // یا رنگ دلخواه
                CornerRadius = 25,
                HasShadow = true,
                Padding = 16,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                BorderColor = Color.FromRgba(0, 0, 0, 0)
            };

            setBackGround(frame);


            // استک‌لی اوت برای آیکون و متن
            var layout = new VerticalStackLayout
            {
                Spacing = 12,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Center
            };

            // 1) آیکون
            layout.Children.Add(new Image
            {
                Source = icon,
                WidthRequest = 40,
                HeightRequest = 40,
                HorizontalOptions = LayoutOptions.Center
            });

            // 2) پیام
            layout.Children.Add(new Label
            {
                Text = message,
                TextColor = Colors.White,
                FontSize = 20,
                HorizontalTextAlignment = TextAlignment.Center
            });

            frame.Content = layout;

            // بستن Popup با تپ روی خودِ فریم
            frame.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() => this.Close())
            });

            Content = frame;
        }

        private void AnimateGradient(object sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _offset += 0.01;
                if (_offset > 1) _offset = 0;

                // تغییر رنگ به صورت سینوسی
                var r = (byte)(128 + 127 * Math.Sin(_offset * Math.PI * 2));
                var g = (byte)(128 + 127 * Math.Sin((_offset + 0.33) * Math.PI * 2));
                var b = (byte)(128 + 127 * Math.Sin((_offset + 0.66) * Math.PI * 2));

                _gradientBrush.GradientStops[0].Color = Color.FromRgb(r, g, b);
                _gradientBrush.GradientStops[1].Color = Color.FromRgb(b, r, g);
            });
        }

        private void setBackGround(Frame frame)
        {
            // ساخت گرادیان
            _gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops =
            {
                new GradientStop(Color.FromRgb(255, 0, 150), 0.0f),
                new GradientStop(Color.FromRgb(0, 200, 255), 1.0f)
            }
            };

            // اعمال گرادیان به بک‌گراند صفحه
            frame.Background = _gradientBrush;

            // تایمر برای تغییر رنگ
            _timer = new System.Timers.Timer(50); // هر 50 میلی‌ثانیه
            _timer.Elapsed += AnimateGradient;
            _timer.Start();
        }
    }
}
