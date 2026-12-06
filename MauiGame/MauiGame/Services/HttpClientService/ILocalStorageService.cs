using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiGame.Services.HttpClientService
{
    public interface ILocalStorageService
    {
        Task SetItemAsync<T>(string key, T value, CancellationToken cancellationToken = default);
        Task<T?> GetItemAsync<T>(string key, CancellationToken cancellationToken = default);
        Task RemoveItemAsync(string key);
        Task ClearAsync();
    }
}
