using Lms.UI.Themes;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using WebUI;
using WebUI.Services.Authentication;
using WebUI.Services.Preferences;
using WebUI.Services.Accounts;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseAddress = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddScoped(_ => new SessionClient(new HttpClient { BaseAddress = new Uri(apiBaseAddress) }));
builder.Services.AddScoped(provider => new NavigationPreferenceClient(
    new HttpClient { BaseAddress = new Uri(apiBaseAddress) }, provider.GetRequiredService<SessionClient>()));
builder.Services.AddScoped(_ => new AccountDirectoryClient(new HttpClient { BaseAddress = new Uri(apiBaseAddress) }));

BrandingCatalog branding;

using (var brandingClient = new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
})
{
    branding = await BrandingLoader.LoadAsync(brandingClient);

    builder.Services.AddSingleton(branding);

}

var host = builder.Build();

try
{
    var colors = BrandingColors.Resolve(branding);
    var javascript = host.Services.GetRequiredService<IJSRuntime>();
    await using var module = await javascript.InvokeAsync<IJSObjectReference>("import", "./_content/Lms.UI/js/branding.js");
    await module.InvokeVoidAsync("applyBrandingColors", colors);
}
catch (Exception exception) when (exception is JSException or InvalidOperationException or KeyNotFoundException)
{
    Console.Error.WriteLine("Branding colors could not be applied. Browser default colors will be used.");
}

await host.RunAsync();
