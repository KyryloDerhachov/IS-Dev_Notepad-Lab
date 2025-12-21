using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Infrastructure.Data;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using System.Net.Http.Json;
using TechTalk.SpecFlow;

[Binding]
public class NotesSteps
{
    private readonly HttpClient _client;
    private HttpResponseMessage _response = null!;
    private JObject _responseBody = null!;

    public NotesSteps()
    {
        _client = TestInitialize.Client;
    }


    [Given(@"an account is created and authorized with login ""(.*)"" and secret ""(.*)""")]
    public async Task GivenAccountIsCreatedAndAuthorized(string username, string password)
    {
        using var scope = TestInitialize._factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var existing = db.Users.FirstOrDefault(u => u.Username == username);
        if (existing != null)
        {
            db.Users.Remove(existing);
            await db.SaveChangesAsync();
        }

        var user = new User(username, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var loginPayload = new { username, password };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginPayload);
        loginResponse.EnsureSuccessStatusCode();

        var json = JObject.Parse(await loginResponse.Content.ReadAsStringAsync());
        var token = json["token"]!.ToString();

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    [Given(@"at least one note entry exists for this account with heading ""(.*)""")]
    public async Task GivenNoteExistsForAccount(string title)
    {
        using var scope = TestInitialize._factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = db.Users.First();

        var note = new Note
        {
            UserId = user.Id,
            Title = title,
            Content = "Auto-generated content"
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();
    }

    [When(@"a request is sent to retrieve notes using GET ""(.*)""")]
    public async Task WhenRequestToRetrieveNotes(string endpoint)
    {
        _response = await _client.GetAsync(endpoint);
        await ParseResponse();
    }

    [When(@"a note creation request is sent to POST ""(.*)"" containing:")]
    public async Task WhenNoteCreationRequestSent(string endpoint, Table table)
    {
        var row = table.Rows[0];

        var request = new CreateOrUpdateNoteRequest
        {
            Title = row["Title"],
            Content = row["Content"]
        };

        _response = await _client.PostAsJsonAsync(endpoint, request);
        await ParseResponse();
    }

    [When(@"a client without credentials calls GET ""(.*)""")]
    public async Task WhenClientWithoutCredentialsCalls(string endpoint)
    {
        var unauthClient = TestInitialize._factory.CreateClient();
        _response = await unauthClient.GetAsync(endpoint);
        await ParseResponse();
    }


    [Then(@"server responds with status (\d+)")]
    public void ThenServerRespondsWithStatus(int statusCode)
    {
        ((int)_response.StatusCode).Should().Be(statusCode);
    }

    [Then(@"payload contains success set to (true|false)")]
    public void ThenPayloadContainsSuccess(bool expected)
    {
        _responseBody["success"]?.Value<bool>().Should().Be(expected);
    }

    [Then(@"payload includes message ""(.*)""")]
    public void ThenPayloadIncludesMessage(string message)
    {
        _responseBody["message"]?.ToString().Should().Contain(message);
    }


    private async Task ParseResponse()
    {
        var content = await _response.Content.ReadAsStringAsync();
        _responseBody = string.IsNullOrWhiteSpace(content)
            ? new JObject()
            : JObject.Parse(content);
    }
}
