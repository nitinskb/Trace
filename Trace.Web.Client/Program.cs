using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Trace.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7210/") });
builder.Services.AddScoped<ApiService>();

await builder.Build().RunAsync();
