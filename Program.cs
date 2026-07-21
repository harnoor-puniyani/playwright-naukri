using Microsoft.Extensions.Configuration;
using Microsoft.Playwright.NUnit;

public class Program: PageTest
{

protected IConfiguration Config;

    [OneTimeSetUp]
    public void Globals()
    {
        Config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables() // Allows CI/CD variables to override JSON
    .Build();

    }
}