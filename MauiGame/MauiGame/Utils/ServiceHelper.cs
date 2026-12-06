using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Utils
{
    public class ServiceHelper
    {
        public static IServiceProvider Services =>
       Application.Current?.Handler?.MauiContext?.Services
       ?? throw new InvalidOperationException("ServiceProvider is not ready.");

        public static T GetService<T>() where T : notnull =>
            Services.GetRequiredService<T>();
    }
}
