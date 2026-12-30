using HortiAms.Api.Data;
using HortiAms.Api.Repository.Authentication;
using HortiAms.Api.Repository.Blocks;
using HortiAms.Api.Repository.Dashboard;
using HortiAms.Api.Repository.Districts;
using HortiAms.Api.Repository.Employee;
using HortiAms.Api.Repository.Posts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add Services to the container.
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

// ── Database Factory
builder.Services.AddScoped<IDbConnectionFactory, MySqlConnectionFactory>();

// ── Services
builder.Services.AddScoped<LoginRepository>();
builder.Services.AddScoped<PasswordRepository>();
builder.Services.AddScoped<JwtTokenRepository>();
builder.Services.AddScoped<AuthenticationRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();
builder.Services.AddHostedService<RefreshTokenCleanupRepository>(); // if using cleanup

builder.Services.AddScoped<DistrictsRepository>();
builder.Services.AddScoped<BlocksRepository>();
builder.Services.AddScoped<PostsRepository>();
builder.Services.AddScoped<AttendanceSummaryRepository>();

builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<AttendanceReportRepository>();

// ── CORS (allow the WASM client to call this API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
        policy.WithOrigins(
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

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // default route: /scalar/v1
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseCors("AllowClient");

app.UseAuthentication(); // will start doing something once JWT is added
app.UseAuthorization();
app.MapControllers();
app.Run();