using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Reflection;

namespace MatchingEngine_Task.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver { get; }
        protected WebDriverWait Wait { get; }

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
        }

        public static class CommonHelper
        {
            // Returns the directory of the executing assembly; falls back to AppContext.BaseDirectory.
            public static string AssemblyDirectory =>
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;
        }
        protected IWebElement Find(By by) => Wait.Until(d => d.FindElement(by));
        protected IReadOnlyCollection<IWebElement> FindAll(By by) => Driver.FindElements(by);

        protected void Click(By by) => Find(by).Click();
        protected void EnterText(By by, string text)
        {
            var el = Find(by);
            el.Clear();
            el.SendKeys(text);
        }

        protected string TextOf(By by) => Find(by).Text;

        protected void NavigateTo(string url) => Driver.Navigate().GoToUrl(url);


      
    }
}
