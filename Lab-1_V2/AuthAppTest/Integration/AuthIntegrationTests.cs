using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Infrastructure.Data;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
namespace AuthAppTest.Integration
{
    public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        public AuthIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private async Task SeedUserAsync(string username, string password)
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = new User(username, password);
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsSuccess()
        {
            await SeedUserAsync("testuser", "password");

            var request = new LoginRequest("testuser", "password");
            var response = await _client.PostAsJsonAsync("/api/auth/login", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.ErrorMessage.Should().BeNull();
        }

        [Fact]
        public async Task Login_UserNotFound_ReturnsUnauthorized()
        {
            await SeedUserAsync("testuser", "password");
            var request = new LoginRequest("unknown", "password");

            var response = await _client.PostAsJsonAsync("/api/auth/login", request);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            result.Should().NotBeNull();
            result.ErrorMessage.Should().Contain("Wrong");
        }
    }
}
