using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Use the API server address during local development so relative API calls reach the backend
var apiBaseAddress = builder.HostEnvironment.IsDevelopment()
    ? new Uri("http://localhost:5125/")
    : new Uri(builder.HostEnvironment.BaseAddress);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = apiBaseAddress });

await builder.Build().RunAsync();
