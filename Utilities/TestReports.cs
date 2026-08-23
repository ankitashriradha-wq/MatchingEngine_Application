using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Reflection;

namespace MatchingEngine_Task.Utilities
{
    public class TestReports
    {
        protected IWebDriver Driver { get; }
        protected WebDriverWait Wait { get; }

        protected TestReports(IWebDriver driver)
        {
            Driver = driver;
        }
        public static class CommonHelper
        {
            // Returns the directory of the executing assembly; falls back to AppContext.BaseDirectory.
            public static string ReportDir =>
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;


        }


        protected void TakeScreenshot(string path)
        {
            if (Driver is ITakesScreenshot s)
            {
                var ss = s.GetScreenshot();
                ss.SaveAsFile(path, ScreenshotImageFormat.Png);
            }
        }


    }
}
