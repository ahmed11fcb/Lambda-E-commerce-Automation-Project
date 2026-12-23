using Allure.Net.Commons;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace SpecFlowSeleniumTests.Hooks;

[Binding]
public class Hooks
{
    public static IWebDriver driver;

    // One folder per test run, one numbered sub-folder per scenario (outline examples share a title).
    private static readonly Lazy<string> runFolder = new(() => Path.Combine(
        TestContext.CurrentContext.WorkDirectory, "TestEvidence", DateTime.Now.ToString("yyyyMMdd-HHmmss")));
    private static int scenarioCounter;

    private readonly ScenarioContext scenarioContext;
    private ScreenRecorder? recorder;
    private string evidenceFolder = "";

    public Hooks(ScenarioContext scenarioContext)
    {
        this.scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void Setup()
    {
        var settings = ConfigManager.GetInstance().environmentSetting;

        driver = WebDriveFactory.GetBrowser(settings.Browser, settings.Headless);
        driver.Navigate().GoToUrl(settings.Url);
        if (!settings.Headless)
        {
            driver.Manage().Window.Maximize();
        }

        int number = Interlocked.Increment(ref scenarioCounter);
        evidenceFolder = Path.Combine(runFolder.Value, $"{number:D3}-{SafeName(scenarioContext.ScenarioInfo.Title)}");
        Directory.CreateDirectory(evidenceFolder);

        if (settings.Video != CaptureMode.Never)
        {
            recorder = ScreenRecorder.TryStart(driver, Path.Combine(evidenceFolder, "recording.avi"), out var error);
            if (recorder == null)
            {
                TestContext.Progress.WriteLine($"Video recording disabled: {error}");
            }
        }
    }

    [AfterScenario]
    public void Quit()
    {
        try
        {
            SaveEvidence();
        }
        catch (Exception e)
        {
            // Evidence is best effort - never let it hide the scenario's real result.
            TestContext.Progress.WriteLine($"Could not save test evidence: {e.Message}");
        }
        finally
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }

    private void SaveEvidence()
    {
        var settings = ConfigManager.GetInstance().environmentSetting;
        bool failed = scenarioContext.ScenarioExecutionStatus != ScenarioExecutionStatus.OK;

        if (ShouldKeep(settings.Screenshot, failed) && driver is ITakesScreenshot camera)
        {
            string screenshot = Path.Combine(evidenceFolder, failed ? "failure.png" : "final.png");
            camera.GetScreenshot().SaveAsFile(screenshot);
            TestContext.AddTestAttachment(screenshot, failed ? "Screenshot at failure" : "Final screenshot");
            AttachToAllure(failed ? "Screenshot at failure" : "Final screenshot", "image/png", screenshot);
        }

        string? video = recorder?.Stop();
        recorder?.Dispose();
        recorder = null;
        if (video != null)
        {
            if (ShouldKeep(settings.Video, failed))
            {
                TestContext.AddTestAttachment(video, "Screen recording of the scenario");
                AttachToAllure("Screen recording", "video/x-msvideo", video);
            }
            else
            {
                File.Delete(video);
            }
        }

        if (Directory.Exists(evidenceFolder) && !Directory.EnumerateFileSystemEntries(evidenceFolder).Any())
        {
            Directory.Delete(evidenceFolder);
        }
        else
        {
            TestContext.Progress.WriteLine($"Evidence: {evidenceFolder}");
        }
    }

    private static void AttachToAllure(string name, string mimeType, string path)
    {
        try
        {
            AllureApi.AddAttachment(name, mimeType, path);
        }
        catch (Exception e)
        {
            // No Allure lifecycle (e.g. run without the plugin) - the NUnit attachment is still there.
            TestContext.Progress.WriteLine($"Allure attachment skipped: {e.Message}");
        }
    }

    private static bool ShouldKeep(CaptureMode mode, bool failed)
    {
        return mode == CaptureMode.Always || (mode == CaptureMode.OnFailure && failed);
    }

    private static string SafeName(string title)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(title.Select(c => invalid.Contains(c) || c == ' ' ? '-' : c).ToArray());
        return safe.Length > 60 ? safe[..60] : safe;
    }
}
