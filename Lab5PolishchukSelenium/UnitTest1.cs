using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers; 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab5PolishchukSelenium
{
   
    public class InternetHerokuAppTests
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;
        private const string BaseUrl = "https://the-internet.herokuapp.com/";

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [TearDown]
        public void TearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }

        // 1. Add/Remove Elements
        [Test]
        public void Test_AddRemoveElements()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "add_remove_elements/");

            IWebElement addButton = _driver.FindElement(By.XPath("//button[text()='Add Element']"));
            addButton.Click();

            IWebElement deleteButton = _driver.FindElement(By.ClassName("added-manually"));
            Assert.IsTrue(deleteButton.Displayed, "The Delete button did not appear");

            deleteButton.Click();

            var deleteButtons = _driver.FindElements(By.ClassName("added-manually"));
            Assert.AreEqual(0, deleteButtons.Count, "The Delete button did not disappear");
        }

        [Test]
        public void Test_Checkboxes()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "checkboxes");

            var checkboxes = _driver.FindElements(By.CssSelector("#checkboxes input"));

            if (!checkboxes[0].Selected)
            {
                checkboxes[0].Click();
            }
            Assert.IsTrue(checkboxes[0].Selected, "The First checbox have to be selected");

            if (checkboxes[1].Selected)
            {
                checkboxes[1].Click();
            }
            Assert.IsFalse(checkboxes[1].Selected, "The Second checbox haven't to be selected");
        }

        [Test]
        public void Test_Dropdown()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "dropdown");

            var dropdownElement = _driver.FindElement(By.Id("dropdown"));
            var selectElement = new SelectElement(dropdownElement);

            selectElement.SelectByText("Option 1");

            Assert.AreEqual("Option 1", selectElement.SelectedOption.Text);
        }

        [Test]
        public void Test_Inputs()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "inputs");

            IWebElement inputField = _driver.FindElement(By.TagName("input"));

            string numberToSend = "12345";
            inputField.SendKeys(numberToSend);

            string value = inputField.GetAttribute("value");
            Assert.AreEqual(numberToSend, value);
        }

        [Test]
        public void Test_StatusCodes()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "status_codes");

            _driver.FindElement(By.LinkText("200")).Click();

            var content = _driver.FindElement(By.TagName("body")).Text;
            Assert.IsTrue(content.Contains("This page returned a 200 status code"), "Incorect page status");
        }

        [Test]
        public void Test_DynamicControls()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "dynamic_controls");

            _driver.FindElement(By.CssSelector("#checkbox-example button")).Click();

            IWebElement message = _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("message")));

            Assert.AreEqual("It's gone!", message.Text);

            var checkbox = _driver.FindElements(By.Id("checkbox"));
            Assert.AreEqual(0, checkbox.Count);
        }

        [Test]
        public void Test_FileUpload()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "upload");

            string filePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "testfile.txt");
            File.WriteAllText(filePath, "This is test file");

            IWebElement fileInput = _driver.FindElement(By.Id("file-upload"));
            fileInput.SendKeys(filePath);

            _driver.FindElement(By.Id("file-submit")).Click();

            string headerText = _driver.FindElement(By.TagName("h3")).Text;
            Assert.AreEqual("File Uploaded!", headerText);
        }

        [Test]
        public void Test_JSAlerts()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "javascript_alerts");

            _driver.FindElement(By.XPath("//button[text()='Click for JS Confirm']")).Click();

            IAlert alert = _driver.SwitchTo().Alert();

            Assert.AreEqual("I am a JS Confirm", alert.Text);

            alert.Accept();

            string result = _driver.FindElement(By.Id("result")).Text;
            Assert.AreEqual("You clicked: Ok", result);
        }

        [Test]
        public void Test_MultipleWindows()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "windows");

            string originalWindow = _driver.CurrentWindowHandle;

            _driver.FindElement(By.LinkText("Click Here")).Click();

            _wait.Until(d => d.WindowHandles.Count > 1);

            foreach (string window in _driver.WindowHandles)
            {
                if (originalWindow != window)
                {
                    _driver.SwitchTo().Window(window);
                }
            }

            string newWindowText = _driver.FindElement(By.TagName("h3")).Text;
            Assert.AreEqual("New Window", newWindowText);

            _driver.Close();
            _driver.SwitchTo().Window(originalWindow);
            Assert.IsTrue(_driver.Title.Contains("The Internet"));
        }

        [Test]
        public void Test_NotificationMessages()
        {
            _driver.Navigate().GoToUrl(BaseUrl + "notification_message_rendered");

            _driver.FindElement(By.LinkText("Click here")).Click();

            IWebElement flashMessage = _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("flash")));

            string messageText = flashMessage.Text;

            bool isActionSuccessful = messageText.Contains("Action successful") || messageText.Contains("Action unsuccesful");

            Assert.IsTrue(isActionSuccessful, $"Received the expected message : {messageText}");
        }
    }
}