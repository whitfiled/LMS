using Lms.UI.Themes;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebUI;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

using (var brandingClient = new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
})
{
    var branding = await BrandingLoader.LoadAsync(brandingClient);

    builder.Services.AddSingleton(branding);

    Console.WriteLine("Branding loaded. Primary button: " + branding.ResolveDefaultValue("primary-button-background-color"));
}


await builder.Build().RunAsync();
