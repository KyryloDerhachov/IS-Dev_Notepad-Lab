using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Infrastructure.Data;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using System.Net.Http.Json;
using TechTalk.SpecFlow;

[Binding]
public class ProfileSteps
{
    private readonly HttpClient _client;
    private HttpResponseMessage _response = null!;
    private JObject _responseBody = null!;
    private string _currentToken = null!;

    public ProfileSteps()
    {
        _client = TestInitialize.Client;
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        _client.DefaultRequestHeaders.Authorization = null; // очищаем на всякий
        _currentToken = null;
    }

    [Given(@"there is a registered and authenticated user with username ""(.*)"" and password ""(.*)""")]
    public async Task GivenThereIsARegisteredAndAuthenticatedUser(string username, string password)
    {
        // 1. Создаём пользователя в БД
        using var scope = TestInitialize._factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var existing = db.Users.FirstOrDefault(u => u.Username == username);
        if (existing != null)
        {
            db.Users.Remove(existing);
            await db.SaveChangesAsync();
        }

        var user = new User(username, password); // пароль хешируется в конструкторе или сервисе
        db.Users.Add(user);
        await db.SaveChangesAsync();

        // 2. Логинимся через API и получаем токен
        var loginPayload = new { username, password };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginPayload);

        loginResponse.EnsureSuccessStatusCode(); // если упадёт — сразу видим ошибку логина

        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JObject.Parse(loginContent);

        _currentToken = loginJson["token"]!.ToString();

        // 3. Устанавливаем Bearer токен для всех последующих запросов
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _currentToken);
    }

    [When(@"the user requests their profile via GET ""(.*)""")]
    public async Task WhenTheUserRequestsProfile(string endpoint)
    {
        _response = await _client.GetAsync(endpoint);
        await ParseResponseBody();
    }

    [When(@"the user updates their profile via PUT ""(.*)"" using the following details:")]
    [When(@"the user attempts to update profile via PUT ""(.*)"" with these details:")]
    public async Task WhenUpdateProfile(string endpoint, Table table)
    {
        var row = table.Rows[0];

        var request = new UpdateProfileRequest(
            NickName: row["NickName"],
            FirstName: GetValueOrNull(row, "FirstName"),
            LastName: GetValueOrNull(row, "LastName"),
            DateOfBirth: row["DateOfBirth"],
            Sex: int.Parse(row["Sex"]),
            Status: int.Parse(row["Status"]),
            PhotoUrl: GetValueOrNull(row, "PhotoUrl")
        );

        _response = await _client.PutAsJsonAsync(endpoint, request);
        await ParseResponseBody();
    }

    [When(@"an unauthenticated client requests GET ""(.*)""")]
    public async Task WhenUnauthenticatedRequest(string endpoint)
    {
        // Создаём чистый клиент без токена
        var unauthClient = TestInitialize._factory.CreateClient();
        _response = await unauthClient.GetAsync(endpoint);
        await ParseResponseBody();
    }

    // Остальные Then шаги остаются без изменений
    [Then(@"the HTTP status code is (\d+)")]
    public async Task ThenStatusCodeAsync(int statusCode)
    {
        var actual = (int)_response.StatusCode;
        actual.Should().Be(statusCode,
            because: $"Response body: {await _response.Content.ReadAsStringAsync()}");
    }

    [Then(@"the response contains ""(.*)"" equal to (true|false)")]
    public void ThenFieldEquals(string field, bool value)
    {
        _responseBody[field]?.Value<bool>().Should().Be(value);
    }

    [Then(@"the response contains message ""(.*)""")]
    public void ThenMessageContains(string text)
    {
        _responseBody["message"]?.ToString().Should().Contain(text);
    }

    [Then(@"the profile data includes username ""(.*)""")]
    public void ThenUsernameInData(string username)
    {
        _responseBody["data"]?["Username"]?.ToString().Should().Be(username);
    }

    private async Task ParseResponseBody()
    {
        var content = await _response.Content.ReadAsStringAsync();
        _responseBody = string.IsNullOrWhiteSpace(content) ? new JObject() : JObject.Parse(content);
    }

    private static string? GetValueOrNull(TableRow row, string key) =>
        row.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val) ? val : null;
}