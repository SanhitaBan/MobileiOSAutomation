

using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Support.UI;
using System;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Appium.Interactions;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System.IO;
using System.Xml.Linq;
using OpenQA.Selenium.Appium.Enums;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Appium.MultiTouch;

namespace Mobile_iOS_Automation
{

    [TestFixture]
    public class BaseClass
    {

        

         public required IOSDriver _driver;
        public required WebDriverWait _wait;

        [SetUp]
        public void SetUp()
        {
            Console.WriteLine("Inside One Time Setup method");

            //extent = ExtentReportHelp.CreateReport();
           

        /*
            var options = new AppiumOptions
            {
                PlatformName = "ios",
                PlatformVersion = "18.0",
                AutomationName = "XCUITest"
            };

     

            options.AddAdditionalAppiumOption("appium:udid", "00008101-000855882E20001E");

            options.AddAdditionalAppiumOption("appium:app", "org.gtefinancial.mobile");
            options.AddAdditionalAppiumOption("appium:xcodeSigningId", "iPhone Developer");
           options.AddAdditionalAppiumOption("appium:xcodeOrgId", "4ZXJ3XH28P");
            //options.AddAdditionalAppiumOption("appium:newCommandTimeout", 3600); //3600

             var options = new AppiumOptions();
            options.PlatformName = "iOS";
            options.PlatformVersion = "18.0";
        */


  

            var options = new AppiumOptions
{
    PlatformName = "iOS",
    PlatformVersion = "18.0",
    AutomationName = "XCUITest",
    App = "org.gtefinancial.mobile"
};
         
            options.AddAdditionalAppiumOption("appium:udid", "00008101-000855882E20001E");
           
            options.AddAdditionalAppiumOption("appium:xcodeSigningId", "iPhone Developer");
            options.AddAdditionalAppiumOption("appium:xcodeOrgId", "4ZXJ3XH28P");
            //options.AddAdditionalAppiumOption("appium:newCommandTimeout", 3600); //3600
             var serverUri = new Uri("http://127.0.0.1:4723");
            Console.WriteLine(serverUri);
             _driver = new IOSDriver(serverUri,options);
            
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
     
        Console.WriteLine("End of Setup");
        }


        [Test]
        public void Test()
        {
             Console.WriteLine("Inside Test");

             try
    {
        
        // Wait for the element to be visible using iOS Class Chain strategy
        //var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
       // IOSElement imageElement = _wait.Until(ExpectedConditions.ElementIsVisible(MobileBy.IosClassChain("**/XCUIElementTypeOther[`name == \"GTE Mobile\"`]/XCUIElementTypeOther[1]/XCUIElementTypeImage") ));
        
        //_wait.Until(ExpectedConditions.ElementIsVisible(MobileBy.IosClassChain("**/XCUIElementTypeOther[`name == \"GTE Mobile\"`]/XCUIElementTypeOther[1]/XCUIElementTypeImage"))).Click();
        // Click the located element
       // imageElement.Click();

        // Optional logging for debugging
        Console.WriteLine("Clicked on the element using iOS Class Chain.");
    }
    catch (WebDriverTimeoutException ex)
    {
        Console.WriteLine("Element not found within the timeout period: " + ex.Message);
    }
    catch (NoSuchElementException ex)
    {
        Console.WriteLine("Element not found: " + ex.Message);
    }

        }

        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("Inside One Time Teardown method");
           // extent.Flush();
            _driver.Quit();
          Console.WriteLine("End of Teardown");
        }

        
       

    }
}
