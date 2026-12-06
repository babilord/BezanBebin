using System.Net.Http.Headers;
using System.Security.Claims;
using BezanBebinUi.Utils;
using MauiGame.Models;
using Microsoft.Extensions.Logging;

namespace MauiGame.Services.HttpClientService;

public interface IAuthenticationStateManager
{
    Task<ClaimsPrincipal> GetCurrentPrincipalAsync();
    Task NotifyUserLoggedInAsync(string token);
    void NotifyUserLogout();
}

public class ClientAuthenticationStateManager : IAuthenticationStateManager
{
    private readonly System.Net.Http.HttpClient _client;
    private readonly ILocalStorageService _localStorage;
    private ClaimsPrincipal _currentPrincipal = new(new ClaimsIdentity());

    public ClientAuthenticationStateManager(
        System.Net.Http.HttpClient client,
        ILocalStorageService localStorage)
    {
        _client = client;
        _localStorage = localStorage;
    }

    public async Task<ClaimsPrincipal> GetCurrentPrincipalAsync()
    {
        var token = await _localStorage.GetItemAsync<string>(ConstantKeys.LocalToken);
        if (string.IsNullOrEmpty(token)) return new ClaimsPrincipal(new ClaimsIdentity());

        var jwtInfo = JwtParser.ParseClaimsFromJwt(token);
        if (jwtInfo.IsExpired)
        {
            await _localStorage.RemoveItemAsync(ConstantKeys.LocalToken);
            _client.DefaultRequestHeaders.Authorization = null;
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _currentPrincipal = new ClaimsPrincipal(new ClaimsIdentity(jwtInfo.Claims, "jwtAuthType"));
        return _currentPrincipal;
    }

    public async Task NotifyUserLoggedInAsync(string token)
    {
        var jwtInfo = JwtParser.ParseClaimsFromJwt(token);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _currentPrincipal = new ClaimsPrincipal(new ClaimsIdentity(jwtInfo.Claims, "jwtAuthType"));
        await Task.CompletedTask;
    }

    public void NotifyUserLogout()
    {
        _currentPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
        _client.DefaultRequestHeaders.Authorization = null;
    }
}
