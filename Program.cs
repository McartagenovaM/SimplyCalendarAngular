using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CalendarWasm;
using CalendarWasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register services
builder.Services.AddSingleton<IndexedDbService>();
builder.Services.AddSingleton<DateTimeService>();
builder.Services.AddSingleton<CalendarService>();

var host = builder.Build();

// Open the IndexedDB connection and seed data
var calendarService = host.Services.GetRequiredService<CalendarService>();
var indexedDbService = host.Services.GetRequiredService<IndexedDbService>();
await indexedDbService.OpenAsync();
await calendarService.SeedInitialDataAsync();

await host.RunAsync();
