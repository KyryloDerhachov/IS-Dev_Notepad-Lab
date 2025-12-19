using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AuthAppTest.Integration;

public class ProfileIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ProfileIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAndGetTokenAsync(string username = "testuser", string password = "password123")
    {
        await SeedUserAsync(username, password);

        var loginRequest = new LoginRequest(username, password);
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.token.Should().NotBeNullOrWhiteSpace();

        return result.token!;
    }

    private async Task SeedUserAsync(string username, string password)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var existing = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (existing != null)
        {
            db.Users.Remove(existing);
            await db.SaveChangesAsync();
        }

        var user = new User(username, password)
        {
            NickName = "Nick",
            FirstName = "First",
            LastName = "Last",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Sex = Sex.Male,
            Status = UserStatus.Student,
            Photo = "testUrl"
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task GetProfile_WithValidToken_ReturnsProfileData()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/profile");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("success").GetBoolean().Should().BeTrue();

        var data = json.GetProperty("data");
        data.GetProperty("username").GetString().Should().Be("testuser");
        data.GetProperty("nickName").GetString().Should().Be("Nick");
        data.GetProperty("firstName").GetString().Should().Be("First");
        data.GetProperty("lastName").GetString().Should().Be("Last");
        data.GetProperty("sex").GetInt32().Should().Be(0);
        data.GetProperty("status").GetInt32().Should().Be(0);
        data.GetProperty("photoUrl").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetProfile_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/profile");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UpdateProfile_ValidRequest_ReturnsSuccess()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new UpdateProfileRequest
           (
               NickName: "NewNick",
               FirstName: "NewFirst",
               LastName: "NewLast",
               DateOfBirth: "2000-05-15",
               Sex: 1,
               Status: 0,
               PhotoUrl: "testUrl"
           );

        var response = await _client.PutAsJsonAsync("/api/profile", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<UpdateProfileResponse>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();

        var getResponse = await _client.GetAsync("/api/profile");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var getJson = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        var data = getJson.GetProperty("data");

        data.GetProperty("nickName").GetString().Should().Be("NewNick");
        data.GetProperty("firstName").GetString().Should().Be("NewFirst");
        data.GetProperty("lastName").GetString().Should().Be("NewLast");
        data.GetProperty("sex").GetInt32().Should().Be(1);
        data.GetProperty("status").GetInt32().Should().Be(0);
        data.GetProperty("photoUrl").GetString().Should().Be("testUrl");
    }

    [Fact]
    public async Task UpdateProfile_UserNotFound_ReturnsBadRequestWithErrorMessage()
    {
        var token = await LoginAndGetTokenAsync("tempuser", "pass");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == "tempuser");
        db.Users.Remove(user!);
        await db.SaveChangesAsync();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new UpdateProfileRequest("test", null, null, "2000-01-01", 0, 0, null);

        var response = await _client.PutAsJsonAsync("/api/profile", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<UpdateProfileResponse>();
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        
    }

    [Fact]
    public async Task UpdateProfile_NoToken_ReturnsUnauthorized()
    {
        var request = new UpdateProfileRequest("nick", null, null, "2000-01-01", 0, 0, null);
        var response = await _client.PutAsJsonAsync("/api/profile", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}