using AuthApp.Application.Interfaces;
using AuthApp.Application.Services;
using AuthApp.Domain.Interfaces;
using AuthApp.Infrastructure.Data;
using AuthApp.Infrastructure.Logging;
using AuthApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Host.UseSerilog();
SerilogConfig.Configure(builder.Host);

builder.Services.AddControllers();
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
}
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();
app.UseCors("AllowReactApp");
app.UseSerilogRequestLogging();
app.MapControllers();
app.Run();

public partial class Program { }