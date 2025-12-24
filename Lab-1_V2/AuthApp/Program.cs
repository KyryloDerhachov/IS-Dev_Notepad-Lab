using AuthApp.Application.Interfaces;
using AuthApp.Application.Services;
using AuthApp.Domain.Interfaces;
using AuthApp.Infrastructure.Data;
using AuthApp.Infrastructure.Logging;
using AuthApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using System;

var builder = WebApplication.CreateBuilder(args);
BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "g7Kp2Qm-u9xL4tA-vRb8CfW-uNjSHd3-";
var issuer = jwtSettings["Issuer"] ?? "AuthApp";
var audience = jwtSettings["Audience"] ?? "AuthAppClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("admin"));

    options.AddPolicy("RequireAccess", policy =>
        policy.RequireClaim("has_access", "True"));
});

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

if (args.Contains("--migrate"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
    builder.Services.AddScoped<MigrationService>();
}

var useMongo = builder.Configuration.GetValue<bool>("UseMongoDB", false);
if (useMongo)
{

    builder.Services.AddSingleton<MongoDbContext>();

    builder.Services.AddScoped<IUserRepository, MongoUserRepository>();
    builder.Services.AddScoped<INoteRepository, MongoNoteRepository>();

}
else
{
    if (!builder.Environment.IsEnvironment("Testing"))
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
    }
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<INoteRepository, NoteRepository>();
}

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IAdminService, AdminService>();



var app = builder.Build();
app.UseCors("AllowReactApp");
app.UseSerilogRequestLogging();
app.UseStaticFiles();
app.MapControllers();

if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    var migrator = scope.ServiceProvider.GetRequiredService<MigrationService>();
    await migrator.MigrateAsync();
    return;
}

app.Run();

public partial class Program { }