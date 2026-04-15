using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;
//using Radzen.Blazor;
using ResumeSharp.Client;
using ResumeSharp.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Default HttpClient for the Blazor app itself
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Named HttpClient for the Logic API
builder.Services.AddHttpClient("LogicApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7023");
});

builder.Services.AddScoped<JobSearchClientService>();
builder.Services.AddScoped<ResumeParserClientService>();
builder.Services.AddScoped<TrackingClientService>();
builder.Services.AddSingleton<ResumeSessionService>();
builder.Services.AddSingleton<SearchSessionService>();
builder.Services.AddScoped<ResumeClientService>();

// Init Radzen Services
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();
