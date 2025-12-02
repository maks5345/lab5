using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading;

namespace Variant4Tests
{
    public class Tests
    {
        private IWebDriver? driver;
        private WebDriverWait? wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void AddRemoveElementsTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/add_remove_elements/");
            Thread.Sleep(1500);

            driver.FindElement(By.XPath("//button[text()='Add Element']")).Click();
            Assert.That(driver.FindElement(By.ClassName("added-manually")).Displayed, Is.True);
        }

        [Test]
        public void CheckboxesTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");
            Thread.Sleep(1500);

            var checkbox = driver.FindElements(By.CssSelector("input[type='checkbox']"))[0];
            checkbox.Click();
            Assert.That(checkbox.Selected, Is.True);
        }

        [Test]
        public void DropdownTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");
            Thread.Sleep(1500);

            var dropdown = new SelectElement(driver.FindElement(By.Id("dropdown")));
            dropdown.SelectByText("Option 2");
            Assert.That(dropdown.SelectedOption.Text, Is.EqualTo("Option 2"));
        }

        [Test]
        public void InputsTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/inputs");
            Thread.Sleep(1500);

            var input = driver.FindElement(By.TagName("input"));
            input.SendKeys("50");
            Assert.That(input.GetAttribute("value"), Is.EqualTo("50"));
        }

        [Test]
        public void StatusCodesTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/status_codes");
            Thread.Sleep(1500);

            driver.FindElement(By.LinkText("404")).Click();
            Thread.Sleep(1500);

            var text = driver.FindElement(By.CssSelector(".example p")).Text;
            Assert.That(text.Contains("404"), Is.True);
        }

        [Test]
        public void DragAndDropTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/drag_and_drop");
            Thread.Sleep(1500);

            var a = driver.FindElement(By.Id("column-a"));
            var b = driver.FindElement(By.Id("column-b"));

            new Actions(driver).DragAndDrop(a, b).Perform();
            Thread.Sleep(1500);

            Assert.That(b.FindElement(By.TagName("header")).Text, Is.EqualTo("A"));
        }

        [Test]
        public void ShiftingContentTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/shifting_content");
            Thread.Sleep(1500);

            driver.FindElement(By.LinkText("Example 1: Menu Element")).Click();
            var menuItems = driver.FindElements(By.CssSelector("ul li"));
            Assert.That(menuItems.Count > 0, Is.True);
        }

        [Test]
        public void GeolocationTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/geolocation");
            Thread.Sleep(1500);

            driver.FindElement(By.XPath("//button[text()='Where am I?']")).Click();
            Thread.Sleep(3000);

            var lat = driver.FindElement(By.Id("lat-value")).Text;
            Assert.That(lat, Is.Not.Empty);
        }

        [Test]
        public void JavaScriptErrorsTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_error");
            Thread.Sleep(1500);

            var logs = driver.Manage().Logs.GetLog("browser");
            bool errorFound = logs.Any(x => x.Message.Contains("Cannot read properties"));
            Assert.That(errorFound, Is.True);
        }

        [Test]
        public void ExitIntentTest()
        {
            Thread.Sleep(1500);
            driver!.Navigate().GoToUrl("https://the-internet.herokuapp.com/exit_intent");
            Thread.Sleep(1500);

            new Actions(driver).MoveByOffset(0, 0).Perform();
            Thread.Sleep(2000);

            var modal = driver.FindElement(By.Id("ouibounce-modal"));
            Assert.That(modal.Displayed, Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}
