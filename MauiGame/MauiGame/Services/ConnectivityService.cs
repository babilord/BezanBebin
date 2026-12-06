using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services
{
    public class ConnectivityService
    {
        public async Task<bool> IsInternetAvailable()
        {
            // Check the connectivity
            var current = Connectivity.NetworkAccess;

            // Check if there is internet access
            if (current == NetworkAccess.Internet)
            {
                return true;
            }

            return false;
        }
    }
}
