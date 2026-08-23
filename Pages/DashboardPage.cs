using MatchingEngine_Task.Resource;
using NUnit.Framework.Constraints;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MatchingEngine_Task.Pages
{

    public class DashboardPage : BasePage
    {
        WebDriverWait wait;
        IList<string> SolList = new List<string>();

        public DashboardPage(IWebDriver driver) : base(driver)
        {

        }

        readonly By Allowall_element = By.Id("CybotCookiebotDialogBodyLevelButtonLevelOptinAllowAll");
        readonly By AllowSelect_element = By.Id("CybotCookiebotDialogBodyLevelButtonLevelOptinAllowallSelection");
        readonly By Deny_element = By.Id("CybotCookiebotDialogBodyButtonDecline");
        readonly By Solutions_Link = By.CssSelector("span#nav-toggle-solutions.MainNavLink_linkEl__ZECPn");
        readonly By DistProcessing = By.XPath("//a/span[contains(text(), 'Distribution processing')]");
        readonly By SolutionsTabList = By.XPath("//div[@class='SubNavLink_subRoot__jqzFL']/a/span[@class='SubNavLink_text___WBOF']");


        // Consolidated cookie actions into a single method using a switch-case.
        // action values (case-insensitive): "allowall", "allowselection", "deny"
        public void HandleCookies(string action)
        {
            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("action must be provided", nameof(action));

            switch (action.Trim().ToLowerInvariant())
            {
                case "allowall":
                    var ck_allowAll = Driver.FindElement(Allowall_element);
                    ck_allowAll.Click();

                    break;

                case "allowselection":
                    var ck_allowSelect = Driver.FindElement(AllowSelect_element);
                    ck_allowSelect.Click();
                    break;

                case "deny":
                    var ck_Deny = Driver.FindElement(Deny_element);
                    ck_Deny.Click();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown cookie action");
            }
        }

        public void SolutionsLink()
        {


            var clk_SolLink = Driver.FindElement(Solutions_Link);
            clk_SolLink.Click();

            var elements = Driver.FindElements(SolutionsTabList);
            // collect texts into SolList
            SolList = elements.Select(e => e.Text).ToList();

            // find a match (or null if not found)
            var val = SolList.FirstOrDefault(s => s == TestData.SolutionsTabListitem.FirstOrDefault());




            Assert.That(SolList, Has.Count.EqualTo(TestData.SolutionsTabListitem.Count), "Solution lists have different lengths");
            for (int i = 0; i < SolList.Count; i++)
            {
                Assert.That(SolList[i], Is.EqualTo(TestData.SolutionsTabListitem[i]), $"Mismatch at index, Solutions toggle list are not matching {i}");

                var oneLine = $"{DateTime.UtcNow:O} Solutions: {((val == null) ? "null" : SolList[i])}";
                Console.WriteLine(oneLine);
            }



            wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(200));
            wait.Until(ExpectedConditions.ElementIsVisible(DistProcessing));

            Driver.FindElement(DistProcessing).Click();


        }
    }
}
