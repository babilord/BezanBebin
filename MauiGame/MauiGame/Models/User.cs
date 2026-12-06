// MauiGame/Models/User.cs
namespace MauiGame.Models
{
    public class User
    {
        public int PlayerID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int Stage { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Coin { get; set; }
    }
}
