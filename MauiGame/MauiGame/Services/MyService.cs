using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{   
    public class MyService: IMyService
    {
        public string GetGreeting()
        {
            return $"Hi Attractive. time is {DateTime.Now:HH:MM}";
        }
    }
}
