// MauiGame/Models/Person.cs
namespace MauiGame.Models
{
    public class Person
    {
        public int PlayerID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public int Stage { get; set; }
        public string PlayerName { get; set; } = "";
        public int Coin { get; set; }
    }
}
