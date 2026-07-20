using OpenQA.Selenium;
using SeleniumAutomation.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumAutomation.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IWebDriver driver) : base(driver)
        {
        }

        #region constants
        public const string ButtonRecoveryPracticePhone = "RecoveryPracticePhone";
        public const string ButtonRecoveryPracticeEmail = "RecoveryPracticeEmail";
        #endregion

        #region Locators
        private readonly By HeaderBy = By.CssSelector("h1");
        private readonly By LogInLinkBy = By.LinkText("Log In");
        private readonly By ForgotPracticeCodeLinkBy = By.LinkText("Forgot practice code?");
        private readonly By RecoverPracticeCodeEmailBy = By.XPath("//input[contains(@id, 'TextBoxEmail')]");
        private readonly By RecoverPracticeCodePhoneBy = By.XPath("//input[contains(@id, 'TextBoxPhoneNumber')]");
        private readonly string RecoverPracticeCodePracticePhoneXpath = "//input[contains(@id, 'TextBoxPhoneNumber')]";

        private readonly By RecoverPracticeCodePhoneContinueBtnBy = By.XPath("//input[contains(@id, 'ButtonSubmitPhone')]");
        private readonly By RecoverPracticeCodeEmailContinueBtnBy = By.XPath("//input[contains(@id, 'ButtonSubmitEmail')]");


        #endregion

        #region Methods

        public void ClickButton(string buttonName)
        {
            Dictionary<string, By> buttonDictBy = new Dictionary<string, By>()
            {
                [ButtonRecoveryPracticePhone] = RecoverPracticeCodePhoneContinueBtnBy,
                [ButtonRecoveryPracticeEmail] = RecoverPracticeCodeEmailContinueBtnBy
            };

            if (!buttonDictBy.TryGetValue(buttonName, out By? buttonBy))
            {
                throw new ArgumentException($"Button '{buttonName}' not found in button dictionary.");
            }

            Driver.WaitElementClickable(buttonBy).Click();
        }

        public void ClickLink(string linkName)
        {
            Dictionary<string, By> linkDictBy = new Dictionary<string, By>()
            {
                ["LogIn"] = LogInLinkBy,
                ["ForgotPracticeCode"] = ForgotPracticeCodeLinkBy
            };
            if (!linkDictBy.TryGetValue(linkName, out By? linkBy))
            {
                throw new ArgumentException($"Link '{linkName}' not found in link dictionary.");
            }
            Driver.WaitElementClickable(linkBy).Click();
        }

        public void EnterData(string fieldName, string value)
        {
            switch (fieldName.ToLower())
            {
                case "email":
                    
                    break;
                case "phone": 
                    break;

            }
            Driver.WaitFindElement(RecoverPracticeCodeEmailBy).SendKeys(value);
        #endregion
        }
    }
}
