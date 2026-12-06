using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiGame.Services.HttpClientService
{
    public class LocalStorageService : ILocalStorageService
    {
        public Task SetItemAsync<T>(string key, T value, CancellationToken cancellationToken = default)
        {
            if (value is string str)
            {
                Preferences.Set(key, str);
            }
            else
            {
                var json = JsonSerializer.Serialize(value);
                Preferences.Set(key, json);
            }

            return Task.CompletedTask;
        }

        public Task<T?> GetItemAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            if (typeof(T) == typeof(string))
            {
                var str = Preferences.Get(key, string.Empty);
                return Task.FromResult((T?)(object?)str);
            }

            var json = Preferences.Get(key, null);
            if (json == null)
                return Task.FromResult(default(T?));

            try
            {
                var obj = JsonSerializer.Deserialize<T>(json);
                return Task.FromResult(obj);
            }
            catch
            {
                return Task.FromResult(default(T?));
            }
        }

        public Task RemoveItemAsync(string key)
        {
            Preferences.Remove(key);
            return Task.CompletedTask;
        }

        public Task ClearAsync()
        {
            Preferences.Clear();
            return Task.CompletedTask;
        }
    }
}
