using System;
using System.Text.RegularExpressions;
using System.Threading;
using Appium.Net.Integration.Tests.helpers;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Android.Enums;

namespace Appium.Net.Integration.Tests.CiCheck
{
    // Fork-only check: the ApiDemos page "KeyEventText" shows every key event it receives.
    [TestFixture]
    public class KeyPressProof
    {
        private AndroidDriver _driver;

        [OneTimeSetUp]
        public void BeforeAll()
        {
            var caps = Caps.GetAndroidUIAutomatorCaps(Apps.Get("androidApiDemos"));
            _driver = new AndroidDriver(AppiumServers.LocalServiceUri, caps, TimeSpan.FromSeconds(240));
        }

        [OneTimeTearDown]
        public void AfterAll()
        {
            _driver?.Quit();
            AppiumServers.StopLocalService();
        }

        [Test]
        public void ShortPress() =>
            Check("PressKeyCode(int)", () => _driver.PressKeyCode(AndroidKeyCode.Keycode_A), 1, 0);

        [Test]
        public void LongPress() =>
            Check("LongPressKeyCode(int)", () => _driver.LongPressKeyCode(AndroidKeyCode.Keycode_A), 2, 1);

        [Test]
        public void LongPressWithMetastate() =>
            Check("LongPressKeyCode(int, metastate)", () => _driver.LongPressKeyCode(
                AndroidKeyCode.Keycode_A, AndroidKeyMetastate.Meta_Shift_On), 2, 1);

        [Test]
        public void ShortPressKeyEvent() =>
            Check("PressKeyCode(KeyEvent)",
                () => _driver.PressKeyCode(new KeyEvent(AndroidKeyCode.Keycode_A)), 1, 0);

        [Test]
        public void LongPressKeyEvent() =>
            Check("LongPressKeyCode(KeyEvent)",
                () => _driver.LongPressKeyCode(new KeyEvent(AndroidKeyCode.Keycode_A)), 2, 1);

        private void Check(string name, Action press, int expectedDown, int expectedRepeat)
        {
            _driver.StartActivity("io.appium.android.apis/.text.KeyEventText", wait: true, stop: true);
            var box = FindBox();
            press();

            var text = string.Empty;
            for (var i = 0; i < 20; i++)
            {
                Thread.Sleep(500);
                text = box.Text ?? string.Empty;
                if (text.Contains("ACTION_UP"))
                {
                    break;
                }
            }

            var down = Regex.Matches(text, "action=ACTION_DOWN, keyCode=KEYCODE_A").Count;
            var up = Regex.Matches(text, "action=ACTION_UP, keyCode=KEYCODE_A").Count;
            var repeat = Regex.Matches(text, "repeatCount=1,").Count;
            TestContext.WriteLine($"RESULT {name}: down={down} repeat={repeat} up={up}");

            Assert.That(new[] { down, repeat, up }, Is.EqualTo(new[] { expectedDown, expectedRepeat, 1 }));
        }

        private IWebElement FindBox()
        {
            for (var i = 0; ; i++)
            {
                try
                {
                    return _driver.FindElement(MobileBy.Id("io.appium.android.apis:id/text"));
                }
                catch (NoSuchElementException) when (i < 20)
                {
                    Thread.Sleep(500);
                }
            }
        }
    }
}
