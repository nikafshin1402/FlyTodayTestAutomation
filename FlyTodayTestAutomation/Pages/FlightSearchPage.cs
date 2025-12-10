using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace FlyTodayTestAutomation.Pages
{
    public class FlightSearchPage
    {
        private readonly IPage _page;
        private readonly string _csvPath = "flight_results.csv";

        public FlightSearchPage(IPage page)
        {
            _page = page;

            if (!File.Exists(_csvPath))
            {
                using var writer = new StreamWriter(_csvPath);
                writer.WriteLine("Origin,Destination,Date,AvailableFlights");
            }
        }

        private ILocator OriginInput => _page.Locator("[data-test=\"flight-origin\"]");
        private ILocator OriginTHR => _page.Locator("[data-test=\"THR\"]");
        private ILocator DestinationInput => _page.Locator("[data-test=\"flight-destination\"]");
        private ILocator DateInput => _page.Locator("[data-test=\"start-date-field\"]");
        private ILocator CalendarDay => _page.Locator("[data-test=\"calendarDay-0-19\"]");
        private ILocator ConfirmDate => _page.Locator("[data-test=\"confirmDate\"]");
        private ILocator SearchButton => _page.Locator("[data-test=\"flightSearchBtn\"]");
        private ILocator ChangeSearchButton => _page.Locator("[data-test=\"change-search-Btn\"]");

        private async Task HandlePopupAsync()
        {
            var frameLocator = _page.FrameLocator("iframe[name=\"webpush-onsite\"]");
            var popupButton = frameLocator.Locator("button:text('خیر')");
            if (await popupButton.CountAsync() > 0)
            {
                await popupButton.ClickAsync();
            }
        }

        public async Task<int> SearchFlightAsync(string destinationCode, bool isFirstSearch)
        {
            if (isFirstSearch)
            {
                await _page.GotoAsync("https://www.flytoday.ir/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
                await Task.Delay(5000);
                await HandlePopupAsync();

                await OriginInput.ClickAsync();
                await OriginTHR.ClickAsync();

                await DestinationInput.ClickAsync();
                await _page.Locator($"[data-test=\"{destinationCode}\"]").ClickAsync();

                await DateInput.ClickAsync();
                await CalendarDay.ClickAsync();
                await ConfirmDate.ClickAsync();

                await SearchButton.ClickAsync();
            }
            else
            {
                // تغییر جستجو برای مقصد بعدی
                await ChangeSearchButton.ClickAsync();
                await DestinationInput.ClickAsync();
                await _page.Locator($"[data-test=\"{destinationCode}\"]").ClickAsync();
                await SearchButton.ClickAsync();
            }

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // شمارش تیکت‌های موجود
            var flightCount = await _page.Locator("div.relative").CountAsync();

            // ذخیره در CSV
            using (var writer = new StreamWriter(_csvPath, append: true))
            {
                writer.WriteLine($"THR,{destinationCode},2025-12-09,{flightCount}");
            }

            Console.WriteLine($"{destinationCode}: {flightCount} پرواز موجود است");

            return flightCount;
        }
    }
}
