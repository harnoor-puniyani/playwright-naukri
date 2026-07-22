using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
namespace playwright_try;



public class Tests : Program
{

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36",
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                { "Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8" },
                { "Accept-Language", "en-US,en;q=0.9" },
                { "sec-ch-ua", "\"Chromium\";v=\"124\", \"Google Chrome\";v=\"124\", \"Not-A.Brand\";v=\"99\"" },
                { "sec-ch-ua-mobile", "?0" },
                { "sec-ch-ua-platform", "\"Windows\"" }
            }
        };
    }

    //     public override BrowserTypeLaunchOptions LaunchOptions()
    // {
    //     return new BrowserTypeLaunchOptions
    //     {
    //         Headless = false, // You often MUST run headed to bypass advanced WAFs initially
    //         Args = new[] 
    //         {
    //             "--disable-blink-features=AutomationControlled", // Disables webdriver flag natively
    //             "--disable-infobars",
    //             "--window-size=1366,768",
    //             "--no-sandbox",
    //             "--disable-setuid-sandbox"
    //         }
    //     };
    // }

    [SetUp]
    public async Task Setup()
    {

    }

    [Test]
    public async Task Test1()
    {
        try
        {
            await Page.GotoAsync("https://www.naukri.com/nlogin/login");

            Console.WriteLine($"test : {Convert.ToString(Config?["username"])}");

            await Page.FillAsync("#usernameField", Convert.ToString(Config?["username"]));
            await Page.FillAsync("#passwordField", Convert.ToString(Config?["password"]));

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "test.jpg",
                FullPage = true
            });

            // await Page.ClickAsync("button='Login'");

            await Page.Locator("button[data-ga-track*='login|login|Save']").ClickAsync();

            // await Page.ReloadAsync();

            await Expect(Page.Locator("[title='Harnoor Puniyani']")).ToBeVisibleAsync(); 

                  await Page.GotoAsync("https://www.naukri.com/mnjuser/profile");

            await Page.Locator("em.icon.edit").ClickAsync();

            await Expect(Page.Locator("#saveBasicDetailsBtn")).ToBeVisibleAsync();

            await Page.ClickAsync("#saveBasicDetailsBtn");

            await Page.Locator("#editBasicDetailsForm").WaitForAsync(new LocatorWaitForOptions
            {
               State = WaitForSelectorState.Hidden,
               Timeout = 3000 
            });

            await Expect(Page.Locator("span.mod-date-val")).ToHaveTextAsync("Today");

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "test.jpg",
                FullPage = true
            });
            
        }
        catch (System.Exception)
        {

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "error.jpg",
                FullPage = true
            });
            throw;
        }



        // await Expect(Page.Locator("text='Google'")).ToBeVisibleAsync();

    }

}
