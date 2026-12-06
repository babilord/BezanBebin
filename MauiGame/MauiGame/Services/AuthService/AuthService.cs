// 2) پیاده‌سازی ساده
using MauiGame.Models;
using MauiGame.Services.AuthService;
using MauiGame.Services.ConnectDataBase;

public class AuthService : IAuthService
{
    readonly IDatabaseService _db;
    public User? CurrentUser { get; private set; }
    public AuthService(IDatabaseService db) => _db = db;

    public async Task<bool> LoginAsync(string user, string pass)
    {
        var u = await _db.GetUserByCredentialsAsync(user, pass);
        CurrentUser = u;
        return u != null;   // <-- اصلاح شد
    }
}
