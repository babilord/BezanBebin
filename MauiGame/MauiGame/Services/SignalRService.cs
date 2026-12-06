using MauiGame.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace MauiGame.Services
{
    public class SignalRService
    {
        private HubConnection _connection;

        public async Task ConnectAsync(string userId)
        {
            _connection = new HubConnectionBuilder()
                .WithUrl($"{AppSettings.BaseAPIUrl}presenceHub?userId={userId}")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<string>("UserOnline", (onlineUserId) =>
            {
                Console.WriteLine($"User {onlineUserId} is now ONLINE");
            });

            _connection.On<string>("UserOffline", (offlineUserId) =>
            {
                Console.WriteLine($"User {offlineUserId} is now OFFLINE");
            });

            _connection.Closed += async (error) =>
            {
                Console.WriteLine("Disconnected, trying to reconnect...");
                await Task.Delay(2000);
                await _connection.StartAsync();
            };

            await _connection.StartAsync();
            Console.WriteLine("Connected to SignalR");
        }

        public async Task DisconnectAsync()
        {
            if (_connection != null)
                await _connection.StopAsync();
        }
    }
}
