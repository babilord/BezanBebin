// مسیر: MauiGame/Models/StageContent.cs
using System;

namespace MauiGame.Models
{
    /// <summary>
    /// محتوای مرحله‌ی بازی برای یک بازیکن خاص
    /// </summary>
    public class StageContent
    {
        // ===== مشخصات کاربر =====
        public int PlayerID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public int Stage { get; set; }

        // ===== محتوای مرحله =====
        public int GameStage { get; set; } // این فیلد برای تطابق با دیتابیس است، در صورت نیاز می‌توانید حذف کنید
        public string Puzzle1 { get; set; } = string.Empty;
        public string Puzzle2 { get; set; } = string.Empty;

        /// <summary>
        /// دادهٔ باینری تصویر اول (ستون Picture1 از دیتابیس)
        /// </summary>
        public byte[] Picture1 { get; set; } = Array.Empty<byte>();

        /// <summary>
        /// دادهٔ باینری تصویر دوم (ستون Picture2 از دیتابیس)
        /// </summary>
        public byte[] Picture2 { get; set; } = Array.Empty<byte>();

        /// <summary>
        /// جواب مرحله
        /// </summary>
        public string Answer { get; set; } = string.Empty;
    }
}
