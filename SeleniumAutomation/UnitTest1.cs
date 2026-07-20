using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumAutomation.Core;
using SeleniumAutomation.Pages;
using SeleniumAutomation.Tests;
using System.Diagnostics.CodeAnalysis;

namespace SeleniumAutomation
{
    public class DemoTests : BaseTest
    {
        //private IWebDriver driver;
        private HomePage _homePage;

        [SetUp]
        public void Setup()
        {
            // Automatically download and setup ChromeDriver
           // ChromeOptions options = new ChromeOptions();
            // Initialize ChromeDriver
            //driver = new ChromeDriver(options);

            // Navigate to the website
            
        }

        [TearDown]
        public void TearDown()
        {
            
        }

        [Test]
        public void DemoTest1()
        {
            
            Driver.Navigate().GoToUrl("https://www.therapynotes.com/");
            Driver.Wait().Until(d => d.Title.Contains("TherapyNotes"));
            // Test the page title to verify navigation was successful
            Assert.That(Driver.Title, Does.Contain("TherapyNotes"), "Page should navigate to TherapyNotes");
            _homePage = new HomePage(Driver);
            _homePage.ClickLink("LogIn");
            _homePage.ClickLink("ForgotPracticeCode");
            _homePage.ClickButton(HomePage.ButtonRecoveryPracticeEmail);
            Driver.Wait().Until(d => d.FindElement(By.CssSelector("div.tn-content-bubble-banner-error")).Displayed);


        }
    }
}
