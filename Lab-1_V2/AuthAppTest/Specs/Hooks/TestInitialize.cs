using BoDi;
using Microsoft.AspNetCore.Mvc.Testing;
using TechTalk.SpecFlow;
using System.Net.Http;
using AuthAppTest.Integration;

[Binding]
public class TestInitialize
{
    public static WebApplicationFactory<Program> _factory = null!;
    public static HttpClient Client { get; private set; } = null!;

    [BeforeTestRun]
    public static void BeforeTestRun(ObjectContainer container)
    {
        Console.WriteLine("Start");

        _factory = new CustomWebApplicationFactory();
        Client = _factory.CreateClient();
        container.RegisterInstanceAs(Client);

        Console.WriteLine("Go");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Client?.Dispose();
        _factory?.Dispose();
    }
}
