// مسیر: MauiGame/Services/ConnectDataBase/IDatabaseService.cs
using System.Threading.Tasks;
using MauiGame.Models;

namespace MauiGame.Services.ConnectDataBase
{
    /// <summary>
    /// قراردادی برای عملیات دیتابیس
    /// </summary>
    public interface IDatabaseService
    {
        /// <summary>
        /// محتوای مرحله را برای یک کاربر برمی‌گرداند.
        /// اگر کاربر پیدا نشد، null باز می‌گرداند.
        /// </summary>
        /// <param name="playerId">شناسهٔ کاربر</param>
        Task<StageContent?> GetStageContentAsync(int playerId);
        Task UpdateStageAsync(int playerId, int newStage);
        /// <summary>
        /// فقط مقدار Stage را برای یک PlayerID از جدول Player برمی‌گرداند.
        /// اگر رکوردی نبود، null بازمی‌گرداند.
        /// </summary>
        Task UpdateCoin(int playerId, int newCoin);
        Task<int?> GetPlayerStageAsync(int playerId);
        Task<int?> GetCoinAsync(int playerId);
        Task<User?> GetUserByCredentialsAsync(string username, string password);

    }
}
