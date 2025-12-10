using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FlyTodayTestAutomation.Tests
{
    public class BaseTest
    {
        protected IPlaywright PlaywrightInstance;
        protected IBrowser Browser;
        protected IBrowserContext Context;
        protected IPage Page;

        protected const string LogFilePath = "logs/search_results.csv";

        [OneTimeSetUp]
        public async Task GlobalSetup()
        {
            PlaywrightInstance = await Playwright.CreateAsync();
            Browser = await PlaywrightInstance.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false 
            });

            Context = await Browser.NewContextAsync();
            Page = await Context.NewPageAsync();

 
            var dir = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (!File.Exists(LogFilePath))
                File.WriteAllText(LogFilePath, "Origin,Destination,Date,Result,Message,Timestamp\n");
        }

        [OneTimeTearDown]
        public async Task GlobalTeardown()
        {
            try { await Page.CloseAsync(); } catch { }
            try { await Context.CloseAsync(); } catch { }
            try { await Browser.CloseAsync(); } catch { }
            PlaywrightInstance?.Dispose();
         }

        protected void LogResult(string origin, string dest, string date, string result, string message)
        {
            var ts = DateTime.UtcNow.ToString("o");
            var line = $"{origin},{dest},{date},{result},{message},{ts}\n";
            File.AppendAllText(LogFilePath, line);
        }
    }
}
