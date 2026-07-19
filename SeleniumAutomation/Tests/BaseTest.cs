using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumAutomation.Tests
{
    public class BaseTest
    {
        protected IWebDriver Driver { get; private set; }

        [SetUp]
        public void BaseSetup()
        {
            Driver = new ChromeDriver();
            Driver.Manage().Window.Maximize();
            //Driver.Navigate().GoToUrl("https://www.therapynotes.com/");
        }

        [TearDown]
        public void BaseTearDown()
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }
}
