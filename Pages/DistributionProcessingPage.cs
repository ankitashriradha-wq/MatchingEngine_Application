using MatchingEngine_Task.Pages;
using MatchingEngine_Task.Resource;
using MatchingEngine_Task.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace MatchingEngine_Task.Pages
{
    public class DistributionProcessingPage : BasePage
    {

        public DistributionProcessingPage(IWebDriver driver) : base(driver)
        {
        }

        readonly By AllinOneSolScale_Label = By.XPath("//h2[@class='Text_text__l6YJt Text_text--h2__ES1ch Text_text--left__IIYVU']");
        readonly By content1 = By.XPath("//div[@class='SPTRichText_sptRichText__jAgmw']/p[1]");
        readonly By content2 = By.XPath("//div[@class='SPTRichText_sptRichText__jAgmw']/p/strong");
        readonly By content3 = By.XPath("//div[@class='SPTRichText_sptRichText__jAgmw']/ul/li"); //List
        readonly By content4 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Prevent missing payments')]");
        readonly By content5 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Comply with international standards')]");
        readonly By content6 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Run analytics and queries')]");
        readonly By content7 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Manage different collection share pictures')]");
        readonly By content8 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Minimise manual intervention')]");
        readonly By content9 = By.XPath("//div[@class='Card_content__S6jz_']/h5[contains(text(),'Tackle fluctuating data volumes')]");
        readonly By content10 = By.XPath("//div[@class='SPTRichText_sptRichText__jAgmw Card_body__lUZT0']/p"); //list



        public void AllinOneScaleLSection_Validation()
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(200));
            wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(200));
            JavaScriptExecutorHelper.ScrollIntoView(Driver, AllinOneSolScale_Label);

            var allinOneSecHeaderText = Driver.FindElement(AllinOneSolScale_Label).Text;
            Assert.That(allinOneSecHeaderText, Is.EqualTo("All-in-one solution for scale"), "heading is not visible or incorrect");
            Console.WriteLine($"Assertion passed: heading = '{allinOneSecHeaderText}'");

            var c1 = Driver.FindElement(content1).Text;
            Assert.That(c1, Is.EqualTo(ContentList.DP_C1), $"content is not matching , {ContentList.DP_C1}");
            Console.WriteLine($"Assertion passed: content1 = '{c1}'");

            var c2 = Driver.FindElement(content2).Text;
            Assert.That(c2, Is.EqualTo(ContentList.DP_C2), $"content is not matching, {ContentList.DP_C2}");
            Console.WriteLine($"Assertion passed: content2 = '{c2}'");

            IList<IWebElement> liContent = Driver.FindElements(content3);


            Assert.That(liContent[0].Text, Is.EqualTo(ContentList.DP_C3), $"content is not matching, {ContentList.DP_C3}");
            Console.WriteLine($"Assertion passed: liContent[0] = '{liContent[0].Text}'");
            Assert.That(liContent[1].Text, Is.EqualTo(ContentList.DP_C4), $"content is not matching, {ContentList.DP_C4}");
            Console.WriteLine($"Assertion passed: liContent[1] = '{liContent[1].Text}'");
            Assert.That(liContent[2].Text, Is.EqualTo(ContentList.DP_C5), $"content is not matching, {ContentList.DP_C5}");
            Console.WriteLine($"Assertion passed: liContent[2] = '{liContent[2].Text}'");



            var c4 = Driver.FindElement(content4).Text;
            Assert.That(c4, Is.EqualTo(ContentList.DP_C6), $"content is not matching i.e., {ContentList.DP_C6}");
            Console.WriteLine($"Assertion passed: content4 = '{c4}'");

            var c5 = Driver.FindElement(content5).Text;
            Assert.That(c5, Is.EqualTo(ContentList.DP_C7), $"content is not matching i.e., {ContentList.DP_C7}");
            Console.WriteLine($"Assertion passed: content5 = '{c5}'");

            var c6 = Driver.FindElement(content6).Text;
            Assert.That(c6, Is.EqualTo(ContentList.DP_C8), $"content is not matching i.e., {ContentList.DP_C8}");
            Console.WriteLine($"Assertion passed: content6 = '{c6}'");

            var c7 = Driver.FindElement(content7).Text;
            Assert.That(c7, Is.EqualTo(ContentList.DP_C9), $"content is not matching i.e., {ContentList.DP_C9}");
            Console.WriteLine($"Assertion passed: content7 = '{c7}'");

            var c8 = Driver.FindElement(content8).Text;
            Assert.That(c8, Is.EqualTo(ContentList.DP_C10), $"content is not matching i.e., {ContentList.DP_C10}");
            Console.WriteLine($"Assertion passed: content8 = '{c8}'");

            var c9 = Driver.FindElement(content9).Text;
            Assert.That(c9, Is.EqualTo(ContentList.DP_C11), $"content is not matching i.e., {ContentList.DP_C11}");
            Console.WriteLine($"Assertion passed: content9 = '{c9}'");

            IList<IWebElement> ptagContent = Driver.FindElements(content10);
            for (int i = 0; i < ptagContent.Count; i++)
            {
                var ptagText = ptagContent[i].Text;
                var text = TestData.pTagContent_List[i];
                Assert.That(ptagText, Is.EqualTo(TestData.pTagContent_List[i]), $"content is not matching i.e., {TestData.pTagContent_List[i]}");
                Console.WriteLine($"Assertion passed: ptagContent[{i}] = '{ptagText}'");
            }
        }

    }
}