using HortiAms.Api.Data.Contexts;
using HortiAms.Api.Services.Auth;
using HortiAms.Api.Services.Blocks;
using HortiAms.Api.Services.Dashboard;
using HortiAms.Api.Services.Districts;
using HortiAms.Api.Services.Employee;
using HortiAms.Api.Services.Posts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

// ── Data Context
builder.Services.AddSingleton<DapperContext>();

// ── Services
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddHostedService<RefreshTokenCleanupService>(); // if using cleanup

builder.Services.AddScoped<IDistrictsService, DistrictsService>();
builder.Services.AddScoped<IBlocksService, BlocksService>();
builder.Services.AddScoped<IPostsService, PostsService>();
builder.Services.AddScoped<IAttendanceSummaryService, AttendanceSummaryService>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAttendanceReportService, AttendanceReportService>();

// ── CORS (allow the WASM client to call this API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
        policy.WithOrigins(
                "https://localhost:7042",
                "http://localhost:5078",
                "https://cghorticulture.gov.in",
                "https://www.cghorticulture.gov.in")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // default route: /scalar/v1
}

app.UseHttpsRedirection();

app.UseCors("AllowClient");

app.UseAuthentication(); // will start doing something once JWT is added
app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();
app.Run();