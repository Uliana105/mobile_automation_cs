using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Service.Exceptions;
using OpenQA.Selenium.Interactions;
using System;

namespace mobile_cs;

public class Tests
{
    AppiumOptions capabilities = new AppiumOptions();
    AppiumDriver driver;

    [SetUp]
    public void Setup()
    {
    
        capabilities.PlatformName = "Android";
                capabilities.PlatformVersion = "15.0"; // Your emulator's version
                capabilities.DeviceName = "Medium Phone"; // Emulator device name
                capabilities.App = Path.GetFullPath(@"../../../") + $"app/android.wdio.native.app.v1.0.8.apk"; // Path to APK
                capabilities.AutomationName = "UiAutomator2";
                capabilities.AddAdditionalAppiumOption("autoAcceptAlerts", true);
                capabilities.AddAdditionalAppiumOption("noReset", true);
                capabilities.AddAdditionalAppiumOption("newCommandTimeout", 0);

                // Initialize Android driver
                driver = new AndroidDriver(new Uri(Constants.AppiumServerUri), capabilities);
    }

    [Test]
    public void FillInForms()
    {
        driver.FindElement(MobileBy.AccessibilityId("Forms")).Click();
        Thread.Sleep(2000);

        driver.FindElement(MobileBy.AccessibilityId("text-input")).SendKeys("test");
        Assert.That(driver.FindElement(MobileBy.AccessibilityId("input-text-result")).Text, Is.EqualTo("test"));

        string swithch_text = driver.FindElement(MobileBy.AccessibilityId("switch-text")).Text;
        Assert.That(swithch_text, Is.EqualTo("Click to turn the switch ON"));

        driver.FindElement(MobileBy.AccessibilityId("switch")).Click();

        swithch_text = driver.FindElement(MobileBy.AccessibilityId("switch-text")).Text;
        Assert.That(swithch_text, Is.EqualTo("Click to turn the switch OFF"));

        driver.FindElement(MobileBy.AccessibilityId("Dropdown")).Click();
        driver.FindElement(MobileBy.XPath("//android.widget.CheckedTextView[contains(@text, 'Appium is awesome')]")).Click();
    }

    [Test]
    public void CompletePuzzle()
    {
        driver.FindElement(MobileBy.AccessibilityId("Drag")).Click();
        Thread.Sleep(2000);

    }

    [TearDown]
    public void TearDown()
    {
        driver.Dispose();
    }

    public void DragAndDropModern(AndroidDriver driver, WebElement source, WebElement target)
{
    var actions = new Actions(driver);
    actions
        .MoveToElement(source)
        .ClickAndHold()
        .MoveToElement(target)
        .Release()
        .Perform();
}
}
