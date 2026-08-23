using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System;
using System.IO;
using System.Reflection;
using WebDriverManager.DriverConfigs.Impl;

namespace MatchingEngine_Task.Utilities
{
    [TestFixture]
  

    
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            // Basic ChromeDriver creation. Adjust options and service as needed.
            var options = new ChromeOptions();
            // Uncomment headless for CI environments
            // options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--start-maximized");
            options.AddArgument("--incognito");

            Console.WriteLine("Entering Chromesetup");
            // Let SeleniumManager resolve and download the matching driver at runtime
            // by not specifying a ChromeDriverService. This avoids using a bundled
            // chromedriver that may not match the browser version.#

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            return new ChromeDriver(options);
        }
    }
}
