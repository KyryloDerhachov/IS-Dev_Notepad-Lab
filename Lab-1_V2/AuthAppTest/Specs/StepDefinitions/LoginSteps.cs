using AuthApp.Application.DTOs;
using AuthApp.Infrastructure.Data;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using System.Net.Http.Json;
using TechTalk.SpecFlow;

[Binding]
public class LoginSteps
{
    private readonly HttpClient _client;
    private HttpResponseMessage _response = null!;
    private JObject _responseBody = null!;

    public LoginSteps()
    {
        _client = TestInitialize.Client;
    }

    [Given("a user exists with username (.*) and password (.*)")]
    public async Task GivenAUserExistsWithUsernameAndPassword(string username, string password)
    {
        
        using var scope = TestInitialize._factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = new AuthApp.Domain.Entities.User(username, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    [When("I send a POST request to (.*) with the following data:")]
    public async Task WhenISendAPOSTRequestToWithTheFollowingData(string endpoint, Table table)
    {
        var row = table.Rows[0];
        var payload = new
        {
            username = row["username"],
            password = row["password"]
        };

        _response = await _client.PostAsJsonAsync(endpoint, payload);
        var content = await _response.Content.ReadAsStringAsync();
        _responseBody = JObject.Parse(content);
    }

    [Then("the response status code should be (.*)")]
    public void ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        ((int)_response.StatusCode).Should().Be(statusCode);
    }

    [Then("the response body should contain success: true")]
    public void ThenTheResponseBodyShouldContainSuccessTrue()
    {
        _responseBody["success"]!.Value<bool>().Should().BeTrue();
    }

    [Then(@"the response body should contain an error field with text containing (.*)")]
    public void ThenTheResponseBodyShouldContainAnErrorFieldWithTextContaining(string expectedText)
    {
        var error = _responseBody["errorMessage"]?.ToString();
        error.Should().NotBeNull();
        error.Should().Contain(expectedText);
    }
}
