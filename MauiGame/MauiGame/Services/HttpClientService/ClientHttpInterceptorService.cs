using System.Net;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using CommunityToolkit.Maui.Alerts;
using MauiGame.Models;

namespace MauiGame.Services.HttpClientService
{
    public class ClientHttpInterceptorService : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorage;

        public ClientHttpInterceptorService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage ?? throw new ArgumentNullException(nameof(localStorage));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                                                                     CancellationToken cancellationToken)
        {
            HttpStatusCode status = HttpStatusCode.Unauthorized;

            try
            {
                if (request is null)
                    throw new ArgumentNullException(nameof(request));

                var token = await _localStorage.GetItemAsync<string>(ConstantKeys.LocalToken, cancellationToken);

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await base.SendAsync(request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    await Toast.Make($"خطا در درخواست {request.RequestUri} \nوضعیت: {response.StatusCode}").Show();

                    await NavigateByStatusCode(response.StatusCode);
                }

                return response;
            }
            catch (Exception)
            {
                status = HttpStatusCode.Unauthorized;
            }

            await NavigateByStatusCode(status);
            return new HttpResponseMessage(status); // avoid returning null
        }

        private static async Task NavigateByStatusCode(HttpStatusCode statusCode)
        {
            string route = statusCode switch
            {
                HttpStatusCode.NotFound => "/notfound",
                HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized => "/unauthorized",
                _ => "/error"
            };

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.GoToAsync(route);
            });
        }
    }
}
