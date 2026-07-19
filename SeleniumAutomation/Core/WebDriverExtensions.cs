using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumAutomation.Core
{
    public static class WebDriverExtensions
    {
        #region constants
        public const int StandardWaitingInSeconds = 10;
        public const int ShortWaitingInSeconds = 5;
        public const int LongWaitingInSeconds = 20;

        #endregion
        /// <summary>
        /// Provides a waiter that waits for the standard number of seconds.
        /// </summary>
        /// <param name="webDriver"></param>
        /// <returns></returns>
        public static WebDriverWait Wait(this IWebDriver webDriver)
        {
            return webDriver.Wait(StandardWaitingInSeconds);
        }

        /// <summary>
        /// Provides a waiter that waits for the maximum of the specified number of seconds
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="numberOfSeconds"></param>
        /// <returns></returns>
        public static WebDriverWait Wait(this IWebDriver webDriver, int numberOfSeconds)
        {
            return new WebDriverWait(webDriver, TimeSpan.FromSeconds(numberOfSeconds));
        }

        /// <summary>
        /// Waits for an element to be present and visible, then returns it
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <returns>IWebElement</returns>
        public static IWebElement WaitFindElement(this IWebDriver webDriver, By locator)
        {
            return webDriver.Wait().Until(drv => drv.FindElement(locator));
        }

        /// <summary>
        /// Waits for an element to be present and visible, then returns it with custom timeout
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="numberOfSeconds"></param>
        /// <returns>IWebElement</returns>
        public static IWebElement WaitFindElement(this IWebDriver webDriver, By locator, int numberOfSeconds)
        {
            return webDriver.Wait(numberOfSeconds).Until(drv => drv.FindElement(locator));
        }

        /// <summary>
        /// Waits for an element to be clickable and returns it with configurable timeout (default: StandardWaitingInSeconds)
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="numberOfSeconds">Timeout in seconds (default: 10)</param>
        /// <returns>IWebElement</returns>
        public static IWebElement WaitElementClickable(this IWebDriver webDriver, By locator, int numberOfSeconds = StandardWaitingInSeconds)
        {
            return webDriver.Wait(numberOfSeconds).Until(drv =>
            {
                var element = drv.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            });
        }


    }
}
