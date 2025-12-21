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

public class NotesIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public NotesIntegrationTests(CustomWebApplicationFactory factory)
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
            NickName = "TestNick",
            FirstName = "Test",
            LastName = "User"
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    private async Task<Guid> SeedNoteAsync(Guid userId, string title = "Test Note", string content = "Test Content")
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var note = new Note
        {
            UserId = userId,
            Title = title,
            Content = content
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return note.Id;
    }

    private async Task<Guid> GetUserIdFromTokenAsync(string token)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("testuser", "password123"));
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == "testuser");
        return user!.Id;
    }

    [Fact]
    public async Task GetNotes_WithValidToken_ReturnsNotesList()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var userId = await GetUserIdFromTokenAsync(token);
        await SeedNoteAsync(userId, "Note 1", "Content 1");
        await SeedNoteAsync(userId, "Note 2", "Content 2");

        var response = await _client.GetAsync("/api/notes");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("success").GetBoolean().Should().BeTrue();

        var data = json.GetProperty("data").EnumerateArray();
        data.Should().HaveCount(2);
        data.First().GetProperty("title").GetString().Should().BeOneOf("Note 1", "Note 2");
    }

    [Fact]
    public async Task GetNotes_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/notes");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateNote_ValidRequest_ReturnsCreatedNote()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new CreateOrUpdateNoteRequest("New Note", "Some content");

        var response = await _client.PostAsJsonAsync("/api/notes", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeTrue();

        var data = result.GetProperty("data");
        data.GetProperty("title").GetString().Should().Be("New Note");
        data.GetProperty("content").GetString().Should().Be("Some content");
    }

    [Fact]
    public async Task CreateNote_MissingTitle_ReturnsBadRequest()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new CreateOrUpdateNoteRequest(null, "Content without title");

        var response = await _client.PostAsJsonAsync("/api/notes", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeFalse();
        result.GetProperty("message").GetString()!.ToLowerInvariant().Should().Contain("title");
    }

    [Fact]
    public async Task UpdateNote_ValidRequest_ReturnsSuccess()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var userId = await GetUserIdFromTokenAsync(token);
        var noteId = await SeedNoteAsync(userId, "Old Title", "Old Content");

        var request = new CreateOrUpdateNoteRequest("Updated Title", "Updated Content");

        var response = await _client.PutAsJsonAsync($"/api/notes/{noteId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeTrue();
        result.GetProperty("message").GetString()!.ToLowerInvariant().Should().Contain("updated");
        var getResponse = await _client.GetAsync($"/api/notes/{noteId}");
        var getData = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        var noteData = getData.GetProperty("data");
        noteData.GetProperty("title").GetString().Should().Be("Updated Title");
        noteData.GetProperty("content").GetString().Should().Be("Updated Content");
    }

    [Fact]
    public async Task UpdateNote_NoteNotFoundOrNotOwned_ReturnsBadRequest()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var invalidId = Guid.NewGuid();

        var request = new CreateOrUpdateNoteRequest("Title", "Content");

        var response = await _client.PutAsJsonAsync($"/api/notes/{invalidId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeFalse();
        result.GetProperty("message").GetString()!.ToLowerInvariant().Should().Contain("not found");
    }

    [Fact]
    public async Task DeleteNote_ValidId_ReturnsSuccess()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var userId = await GetUserIdFromTokenAsync(token);
        var noteId = await SeedNoteAsync(userId);

        var response = await _client.DeleteAsync($"/api/notes/{noteId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeTrue();
        result.GetProperty("message").GetString()!.ToLowerInvariant().Should().Contain("deleted");

        var getResponse = await _client.GetAsync($"/api/notes/{noteId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteNote_InvalidId_ReturnsBadRequest()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var invalidId = Guid.NewGuid();

        var response = await _client.DeleteAsync($"/api/notes/{invalidId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeFalse();
    }

    [Fact]
    public async Task GetNoteById_WithValidTokenAndOwnedNote_ReturnsNote()
    {
        var token = await LoginAndGetTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var userId = await GetUserIdFromTokenAsync(token);
        var noteId = await SeedNoteAsync(userId, "Specific Note", "Specific Content");

        var response = await _client.GetAsync($"/api/notes/{noteId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeTrue();

        var data = result.GetProperty("data");
        data.GetProperty("title").GetString().Should().Be("Specific Note");
        data.GetProperty("content").GetString().Should().Be("Specific Content");
    }
}