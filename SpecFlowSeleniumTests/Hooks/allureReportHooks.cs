using System.Diagnostics;
using System.Text.Json.Nodes;
using Allure.Net.Commons;
using TechTalk.SpecFlow;

namespace SpecFlowSeleniumTests.Hooks;

// Allure.SpecFlow writes one result file per scenario as it finishes (screenshot and video are
// attached in Hooks.Quit). These hooks start every run with an empty results folder and turn the
// results into an HTML report when the run ends: <project>/allure-report/index.html.
[Binding]
public class AllureReportHooks
{
    private const string AllureCli = "allure-commandline@2.46.2";
    private const string IgnoreExceptionType = "NUnit.Framework.IgnoreException";
    private static readonly TimeSpan GenerateTimeout = TimeSpan.FromMinutes(3);

    [BeforeTestRun(Order = -1000)]
    public static void CleanResults()
    {
        string results = AllureLifecycle.Instance.ResultsDirectory;
        if (Directory.Exists(results))
        {
            Directory.Delete(results, recursive: true);
        }
        Directory.CreateDirectory(results);
    }

    [AfterTestRun(Order = 1000)]
    public static void GenerateReport()
    {
        MarkOpenQuestionsSkipped(AllureLifecycle.Instance.ResultsDirectory);

        if (!ConfigManager.GetInstance().environmentSetting.AllureReport)
        {
            return;
        }

        string results = AllureLifecycle.Instance.ResultsDirectory;
        string report = Path.Combine(FindProjectDirectory(), "allure-report");
        try
        {
            // Carry the previous run's history over so the report shows trends.
            string history = Path.Combine(report, "history");
            if (Directory.Exists(history))
            {
                CopyDirectory(history, Path.Combine(results, "history"));
            }

            // npx is a .cmd script on Windows, so it needs cmd.exe there; elsewhere it runs directly.
            string npxArguments = $"-y {AllureCli} generate \"{results}\" --clean -o \"{report}\"";
            var start = new ProcessStartInfo
            {
                FileName = OperatingSystem.IsWindows() ? "cmd.exe" : "npx",
                Arguments = OperatingSystem.IsWindows() ? $"/c npx {npxArguments}" : npxArguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(GenerateTimeout))
            {
                process.Kill(entireProcessTree: true);
                TestContext.Progress.WriteLine($"Allure report not generated: timed out after {GenerateTimeout.TotalMinutes} min.");
                return;
            }

            TestContext.Progress.WriteLine(process.ExitCode == 0
                ? $"Allure report: {Path.Combine(report, "index.html")}  (view with: npx {AllureCli} open \"{report}\")"
                : $"Allure report not generated (exit {process.ExitCode}): {error.Result.Trim()} {output.Result.Trim()}");
        }
        catch (Exception e)
        {
            // Reporting is best effort - Java or Node may be missing on this machine.
            TestContext.Progress.WriteLine($"Allure report not generated: {e.Message}. Results are in {results}");
        }
    }

    // Open questions call Assert.Ignore inside a step. NUnit reports that as skipped, but the
    // Allure SpecFlow plugin marks the step and scenario broken, so rewrite those results to skipped.
    // Broken then means only a test or environment problem.
    private static void MarkOpenQuestionsSkipped(string results)
    {
        if (!Directory.Exists(results))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(results, "*-result.json"))
        {
            try
            {
                JsonNode? result = JsonNode.Parse(File.ReadAllText(file));
                if (result != null && MarkIgnoredSkipped(result))
                {
                    File.WriteAllText(file, result.ToJsonString());
                }
            }
            catch (Exception e)
            {
                TestContext.Progress.WriteLine($"Could not re-status {Path.GetFileName(file)}: {e.Message}");
            }
        }
    }

    // Marks this node and any of its steps skipped where the error is an IgnoreException.
    // Returns whether anything changed.
    private static bool MarkIgnoredSkipped(JsonNode node)
    {
        bool changed = false;
        if (node["steps"] is JsonArray steps)
        {
            foreach (JsonNode? step in steps)
            {
                changed |= step != null && MarkIgnoredSkipped(step);
            }
        }

        string? trace = node["statusDetails"]?["trace"]?.GetValue<string>();
        if ((string?)node["status"] == "broken" && trace != null && trace.StartsWith(IgnoreExceptionType))
        {
            node["status"] = "skipped";
            changed = true;
        }
        return changed;
    }

    private static string FindProjectDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !directory.EnumerateFiles("*.csproj").Any())
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? AppContext.BaseDirectory;
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (string file in Directory.GetFiles(source))
        {
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), overwrite: true);
        }
    }
}
