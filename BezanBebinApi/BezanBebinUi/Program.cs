using BezanBebinApi.ViewModel.Models;
using BezanBebinUi;
using BezanBebinUi.Model;
using BezanBebinUi.Services;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using System.Net.Http.Json;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var environment = builder.HostEnvironment.Environment;
var tempHttp = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
AppSettings appSettings = new AppSettings();
if (environment == "Development")
{
    appSettings = await tempHttp.GetFromJsonAsync<AppSettings>($"appsettings.{environment}.json");
}
else
{
    appSettings = await tempHttp.GetFromJsonAsync<AppSettings>($"appsettings.json");
}


if (appSettings == null || string.IsNullOrWhiteSpace(appSettings.BaseAPIUrl))
{
    throw new InvalidOperationException("BaseAPIUrl is missing in configuration.");
}

// dotnet add package Microsoft.Extensions.Http
builder.Services.AddHttpClient(
                               "ServerAPI",
                               client =>
                               {
                                   var uriString = appSettings.BaseAPIUrl;
                                   if (string.IsNullOrWhiteSpace(uriString))
                                   {
                                       throw new InvalidOperationException("BaseAPIUrl is null");
                                   }

                                   client.BaseAddress = new Uri(uriString);
                                   client.DefaultRequestHeaders.Add("User-Agent", "BlazorWasm.Client 1.0");
                               }
                              )
       .AddHttpMessageHandler<ClientHttpInterceptorService>();
builder.Services.AddScoped<ClientHttpInterceptorService>();
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("ServerAPI"));

builder.Services.AddScoped<IClientAuthenticationService, ClientAuthenticationService>();
//builder.Services.AddScoped<IJSRuntime, JSRuntime>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<StageService>();
builder.Services.AddScoped<CountryService>();
builder.Services.AddScoped<GameListService>();

builder.Services.AddAuthorizationCore(options => options.AddAppPolicies());
builder.Services.AddScoped<AuthenticationStateProvider, ClientAuthenticationStateProvider>();

builder.Services.AddBlazoredLocalStorage();
await builder.Build().RunAsync();
