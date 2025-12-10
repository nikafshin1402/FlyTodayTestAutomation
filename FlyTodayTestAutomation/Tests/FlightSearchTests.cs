using System;
using System.Threading.Tasks;
using NUnit.Framework;
using FlyTodayTestAutomation.Pages;

namespace FlyTodayTestAutomation.Tests
{
    public class FlightSearchTests : BaseTest
    {
        [Test]
        public async Task SearchMultipleDestinationsTest()
        {
            var destinations = new[] { "MHD", "SYZ", "IFN", "RAS", "RZR" };
            var pageObject = new FlightSearchPage(Page);
            bool isFirstSearch = true;

            foreach (var dest in destinations)
            {
                int flightCount = await pageObject.SearchFlightAsync(dest, isFirstSearch);

                var result = flightCount > 0 ? "PASS" : "FAIL";
                var message = flightCount > 0 ? "Ticket available" : "No ticket found";

                LogResult("THR", dest, "2025-12-10", result, message);

                if (flightCount == 0)
                {
                    var shotName = $"logs/THR_{dest}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    await Page.ScreenshotAsync(new Microsoft.Playwright.PageScreenshotOptions { Path = shotName, FullPage = true });
                }

                isFirstSearch = false;  // از دومین مقصد به بعد تغییر جستجو فعال است
                await Task.Delay(2000);  // صبر کوتاه بین جستجوها
            }

            Assert.Pass("Multiple destination flight search completed.");
        }
    }
}
