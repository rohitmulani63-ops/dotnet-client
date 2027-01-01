using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Appium.Net.Integration.Tests.helpers;
using NUnit.Framework;
using OpenQA.Selenium.Appium.Android;

namespace Appium.Net.Integration.Tests.CiCheck
{
    // Fork-only check: looks at the screenrecord process that runs on the device.
    [TestFixture]
    public class BugReportProof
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

        private static AndroidStartScreenRecordingOptions Options() =>
            AndroidStartScreenRecordingOptions.GetAndroidStartScreenRecordingOptions()
                .WithTimeLimit(TimeSpan.FromSeconds(20));

        [Test, Order(1)]
        public void WithoutBugReport() => Check("plain options", Options(), false);

        [Test, Order(2)]
        public void WithBugReport() => Check("EnableBugReport()", Options().EnableBugReport(), true);

        private void Check(string name, AndroidStartScreenRecordingOptions options, bool expected)
        {
            _driver.StartRecordingScreen(options);
            string[] recorders;
            string video;
            try
            {
                Thread.Sleep(2000);
                recorders = DeviceProcesses().Where(a => a.StartsWith("screenrecord ", StringComparison.Ordinal)).ToArray();
            }
            finally
            {
                video = _driver.StopRecordingScreen();
            }

            var flagged = recorders.Count(a => a.Split(' ').Contains("--bugreport"));
            TestContext.WriteLine(
                $"RESULT {name}: recorders={recorders.Length} with --bugreport={flagged} video returned={!string.IsNullOrEmpty(video)}");

            Assert.That(recorders, Has.Length.EqualTo(1), "one recorder runs on the device");
            Assert.That(flagged == 1, Is.EqualTo(expected), "--bugreport on the device");
        }

        private static string[] DeviceProcesses()
        {
            var start = new ProcessStartInfo("adb", "shell ps -A -o ARGS")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false
            };
            using var adb = Process.Start(start);
            var output = adb.StandardOutput.ReadToEnd();
            adb.WaitForExit();
            return output.Split('\n').Select(l => l.Trim()).ToArray();
        }
    }
}
