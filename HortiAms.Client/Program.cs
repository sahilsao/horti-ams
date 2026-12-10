using HortiAms.Client;
using HortiAms.Client.MultiLanguage;
using HortiAms.Client.Services.Authentication;
using HortiAms.Client.Services.Blocks;
using HortiAms.Client.Services.Common;
using HortiAms.Client.Services.Dashboard;
using HortiAms.Client.Services.Districts;
using HortiAms.Client.Services.Employee;
using HortiAms.Client.Services.Posts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();

// ── Authentication
builder.Services.AddScoped<TokenAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<TokenAuthenticationStateProvider>());
builder.Services.AddAuthorizationCore();
builder.Services.AddTransient<AuthorizationMessageHandler>();
builder.Services.AddTransient<RefreshTokenDelegatingHandler>();

builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<LocalStorageService>();

// HttpClient pointed at the Api project (not the WASM host itself)
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5152/");
})
.AddHttpMessageHandler<RefreshTokenDelegatingHandler>()
.AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<AuthenticationApiService>();

// ── Feature Services (Master Data) — API-backed implementations

builder.Services.AddScoped<DistrictsApiService>();
builder.Services.AddScoped<BlocksApiService>();
builder.Services.AddScoped<PostsApiService>();
builder.Services.AddScoped<AttendanceSummaryApiService>();
builder.Services.AddScoped<EmployeeApiService>();
builder.Services.AddScoped<AttendanceApiService>();
builder.Services.AddScoped<AttendanceReportApiService>();

await builder.Build().RunAsync();

