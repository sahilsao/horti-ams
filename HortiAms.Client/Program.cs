using HortiAms.Client;
using HortiAms.Client.MultiLanguage;
using HortiAms.Client.Services.Auth;
using HortiAms.Client.Services.Blocks;
using HortiAms.Client.Services.Common;
using HortiAms.Client.Services.Dashboard;
using HortiAms.Client.Services.Districts;
using HortiAms.Client.Services.Employee;
using HortiAms.Client.Services.Posts;
using HortiAms.Shared.Interfaces.Auth;
using HortiAms.Shared.Interfaces.Blocks;
using HortiAms.Shared.Interfaces.Dashboard;
using HortiAms.Shared.Interfaces.Districts;
using HortiAms.Shared.Interfaces.Employee;
using HortiAms.Shared.Interfaces.Posts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();

// ── Auth
builder.Services.AddScoped<TokenAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<TokenAuthenticationStateProvider>());
builder.Services.AddAuthorizationCore();
builder.Services.AddTransient<AuthorizationMessageHandler>();

builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<LocalStorageService>();

// HttpClient pointed at the Api project (not the WASM host itself)
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7099/");
})
.AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

builder.Services.AddScoped<LanguageService, LanguageService>();
builder.Services.AddScoped<IAuthService, AuthApiService>();

// ── Feature Services (Master Data) — API-backed implementations

builder.Services.AddScoped<IDistrictsService, DistrictsApiService>();
builder.Services.AddScoped<IBlocksService, BlocksApiService>();
builder.Services.AddScoped<IPostsService, PostsApiService>();
builder.Services.AddScoped<IAttendanceSummaryService, AttendanceSummaryApiService>();
builder.Services.AddScoped<IEmployeeService, EmployeeApiService>();
builder.Services.AddScoped<IAttendanceService, AttendanceApiService>();
builder.Services.AddScoped<IAttendanceReportService, AttendanceReportApiService>();

await builder.Build().RunAsync();

