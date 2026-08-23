using AngleSharp.Dom.Events;
using MatchingEngine_Task.Hooks;
using MatchingEngine_Task.Pages;
using OpenQA.Selenium;

namespace MatchingEngine_Task.AutomationTests
{
    public class DistributionProcessingTest : Base
    {
        // no explicit ctor — use Basepage's initialization of driver

        [Test, Category("Test1 - Distribution Processing page test")]
        public void DP_Allinonesol_sectionTest()
        {

            var page1 = new Pages.DashboardPage(driver!);
            // Example usage (adjust selectors and URL to your AUT)
            driver!.Navigate().GoToUrl(Utilities.Config.BaseUrl);


            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(200);

            page1.HandleCookies("allowall");

            page1.SolutionsLink();

            var DistProcessPage = new DistributionProcessingPage(driver);
            DistProcessPage.AllinOneScaleLSection_Validation();


        }
    }
}
