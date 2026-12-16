using System.Diagnostics;
using System.Text;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public static class Runner
{
    public static int Run(Plan plan, string outDir, string? onlyCase)
    {
        Directory.CreateDirectory(outDir);
        var run = new RunResult
        {
            Story = plan.Story,
            Source = plan.Source,
            Url = plan.Url,
            Started = DateTime.Now,
        };

        foreach (var planCase in plan.Cases.Where(c => onlyCase == null || c.Id.Equals(onlyCase, StringComparison.OrdinalIgnoreCase)))
        {
            var result = RunCase(plan, planCase, outDir, run);
            run.Cases.Add(result);
            Console.WriteLine($"{result.Id,-7} {result.Verdict,-8} {result.Note ?? $"{result.Checks.Count(c => c.Passed)}/{result.Checks.Count} checks"}");
        }

        run.Finished = DateTime.Now;
        var resultsPath = Path.Combine(outDir, "results.json");
        var reportPath = Path.Combine(outDir, "report.md");
        var reviewerNotes = "";
        if (onlyCase != null)
        {
            // A single-case re-run merges into the existing run instead of replacing it.
            MergeIntoPreviousRun(run, plan, resultsPath);
            if (File.Exists(reportPath))
            {
                var oldReport = File.ReadAllText(reportPath);
                var notesAt = oldReport.IndexOf("\n## Reviewer notes", StringComparison.Ordinal);
                if (notesAt >= 0)
                    reviewerNotes = oldReport[notesAt..];
            }
        }

        File.WriteAllText(resultsPath, JsonSerializer.Serialize(run, Plan.Json));
        File.WriteAllText(reportPath, Report.Build(run) + reviewerNotes);

        var counts = run.Cases.GroupBy(c => c.Verdict).Select(g => $"{g.Count()} {g.Key}");
        Console.WriteLine($"\n{string.Join(" · ", counts)}  ->  {Path.GetFullPath(Path.Combine(outDir, "report.md"))}");
        return run.Cases.All(c => c.Verdict is Verdict.Passed or Verdict.NotRun) ? 0 : 1;
    }

    private static void MergeIntoPreviousRun(RunResult run, Plan plan, string resultsPath)
    {
        if (!File.Exists(resultsPath))
            return;
        RunResult? previous;
        try { previous = JsonSerializer.Deserialize<RunResult>(File.ReadAllText(resultsPath), Plan.Json); }
        catch (JsonException) { return; }
        if (previous == null)
            return;

        var fresh = run.Cases.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
        var kept = previous.Cases.Where(c => !fresh.ContainsKey(c.Id)).ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
        run.Cases = plan.Cases
            .Select(p => fresh.GetValueOrDefault(p.Id) ?? kept.GetValueOrDefault(p.Id))
            .OfType<CaseResult>()
            .ToList();
        run.Started = previous.Started;
        run.Browser ??= previous.Browser;
    }

    private static CaseResult RunCase(Plan plan, PlanCase planCase, string outDir, RunResult run)
    {
        var result = new CaseResult { Id = planCase.Id, Title = planCase.Title, Jira = planCase.Jira };
        if (planCase.ManualOnly != null)
        {
            result.Verdict = Verdict.NotRun;
            result.Note = $"Manual only: {planCase.ManualOnly}";
            return result;
        }

        string caseDir = Path.Combine(outDir, Safe(planCase.Id));
        Directory.CreateDirectory(caseDir);
        var clock = Stopwatch.StartNew();
        Browser? browser = null;
        ScreenRecorder? recorder = null;
        LogCollector? logs = null;

        try
        {
            // A fresh browser per case keeps cases independent, as the test-design rules require.
            browser = new Browser(plan.Browser, plan.Headless);

            if (plan.Video)
            {
                recorder = ScreenRecorder.TryStart(browser.Driver, Path.Combine(caseDir, "recording.avi"), out var error);
                if (recorder == null)
                {
                    result.Note = $"No video: {error}";
                }
            }

            if (plan.Logs)
            {
                logs = LogCollector.TryStart(browser.Driver, out var logError);
                if (logs == null)
                {
                    result.Note = $"{result.Note}{(result.Note == null ? "" : "; ")}No logs: {logError}";
                }
            }

            browser.Driver.Navigate().GoToUrl(plan.Url);
            browser.WaitForReady();
            run.Browser ??= browser.DescribeWithViewport();

            for (int i = 0; i < planCase.Steps.Count; i++)
            {
                var step = planCase.Steps[i];
                var stepResult = new StepResult { Number = i + 1, Text = step.Text };
                result.Steps.Add(stepResult);
                try
                {
                    foreach (var action in step.Actions)
                    {
                        Perform(browser, action, caseDir, plan.Url);
                    }

                    stepResult.Status = "done";
                }
                catch (Exception e)
                {
                    stepResult.Status = "error";
                    stepResult.Error = FirstLine(e.Message);
                }

                stepResult.Screenshot = $"{Safe(planCase.Id)}/step-{i + 1:D2}.png";
                TryScreenshot(browser, Path.Combine(outDir, stepResult.Screenshot));
                if (stepResult.Status == "error")
                {
                    break;
                }
            }

            bool stepsOk = result.Steps.All(s => s.Status == "done");
            if (stepsOk)
            {
                foreach (var check in planCase.Checks)
                {
                    result.Checks.Add(Verify(browser, check));
                }
            }

            result.FinalScreenshot = $"{Safe(planCase.Id)}/final.png";
            TryScreenshot(browser, Path.Combine(outDir, result.FinalScreenshot));

            result.Verdict = !stepsOk ? Verdict.Error
                : result.Checks.All(c => c.Passed) ? Verdict.Passed
                : Verdict.Failed;
            if (!stepsOk)
            {
                result.Note = $"Step {result.Steps.Last().Number} could not be performed: {result.Steps.Last().Error}";
            }
        }
        catch (Exception e)
        {
            result.Verdict = Verdict.Error;
            result.Note = FirstLine(e.Message);
        }
        finally
        {
            if (logs != null)
            {
                try
                {
                    logs.StopAndWrite(Path.Combine(caseDir, "console.log"), Path.Combine(caseDir, "network.log"));
                    result.ConsoleLog = $"{Safe(planCase.Id)}/console.log";
                    result.NetworkLog = $"{Safe(planCase.Id)}/network.log";
                    result.ConsoleEntries = logs.ConsoleCount;
                    result.NetworkFailures = logs.NetworkCount;
                }
                catch (IOException)
                {
                }
            }

            string? video = recorder?.Stop();
            recorder?.Dispose();
            if (video != null)
            {
                result.Video = $"{Safe(planCase.Id)}/recording.avi";
            }

            browser?.Dispose();
            result.DurationSeconds = Math.Round(clock.Elapsed.TotalSeconds, 1);
        }

        return result;
    }

    internal static void Perform(Browser browser, PlanAction action, string caseDir, string baseUrl)
    {
        var driver = browser.Driver;
        IWebElement Element() => browser.Find(action.Target ?? throw new ArgumentException($"\"{action.Action}\" needs a target."));

        switch (action.Action.ToLowerInvariant())
        {
            case "goto":
                driver.Navigate().GoToUrl(new Uri(new Uri(baseUrl), action.Value ?? "/"));
                break;
            case "click":
                var clickable = Element();
                try
                {
                    clickable.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    // An overlay (sticky header, cookie bar) covers it; a real user would scroll and click.
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", clickable);
                }

                break;
            case "type":
                var field = Element();
                if (!action.Append)
                {
                    field.Clear();
                }

                field.SendKeys(action.Value ?? "");
                break;
            case "press":
                string keys = KeyFor(action.Value ?? "Enter");
                if (action.Target != null)
                {
                    Element().SendKeys(keys);
                }
                else
                {
                    browser.SendKeysToPage(keys);
                }

                break;
            case "select":
                var select = new SelectElement(Element());
                try
                {
                    select.SelectByText(action.Value ?? "");
                }
                catch (NoSuchElementException)
                {
                    select.SelectByText(action.Value ?? "", partialMatch: true);
                }

                break;
            case "hover":
                browser.Hover(Element());
                break;
            case "scroll":
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'})", Element());
                break;
            case "waitfor":
                browser.Find(action.Target ?? throw new ArgumentException("waitFor needs a target."),
                    TimeSpan.FromMilliseconds(int.TryParse(action.Value, out var ms) ? ms : 10_000));
                break;
            case "wait":
                Thread.Sleep(Math.Clamp(int.TryParse(action.Value, out var pause) ? pause : 1000, 0, 30_000));
                break;
            case "back":
                driver.Navigate().Back();
                break;
            case "refresh":
                driver.Navigate().Refresh();
                break;
            case "screenshot":
                browser.Screenshot(Path.Combine(caseDir, $"{Safe(action.Value ?? "extra")}.png"));
                break;
            default:
                throw new ArgumentException($"Unknown action \"{action.Action}\".");
        }

        browser.WaitForReady();
    }

    private static CheckResult Verify(Browser browser, PlanCheck check)
    {
        var result = new CheckResult { Check = check.Check, Target = check.Target?.ToString(), Value = check.Value, Expected = check.Expected };
        var comparison = check.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var driver = browser.Driver;
        string value = check.Value ?? "";

        string TextOf(IWebElement e) => Normalize(e.Text.Length > 0 ? e.Text : e.GetDomProperty("value") ?? "");
        string TargetText() => check.Target == null
            ? Normalize(driver.FindElement(By.TagName("body")).Text)
            : TextOf(browser.Find(check.Target));

        try
        {
            switch (check.Check.ToLowerInvariant())
            {
                case "urlcontains":
                    // Compare decoded too: the browser reports "route=product%2Fsearch" for "route=product/search".
                    result.Actual = Uri.UnescapeDataString(driver.Url);
                    result.Passed = driver.Url.Contains(value, comparison) || result.Actual.Contains(value, comparison);
                    break;
                case "titlecontains":
                    result.Actual = driver.Title;
                    result.Passed = driver.Title.Contains(value, comparison);
                    break;
                case "textcontains":
                    result.Actual = TargetText();
                    result.Passed = result.Actual.Contains(Normalize(value), comparison);
                    if (result.Passed)
                    {
                        result.Actual = Around(result.Actual, Normalize(value), comparison);
                    }

                    break;
                case "textnotcontains":
                    result.Actual = TargetText();
                    result.Passed = !result.Actual.Contains(Normalize(value), comparison);
                    break;
                case "textequals":
                    result.Actual = TargetText();
                    result.Passed = string.Equals(result.Actual, Normalize(value), comparison);
                    break;
                case "valueequals":
                    result.Actual = browser.Find(Need(check)).GetDomProperty("value") ?? "";
                    result.Passed = string.Equals(result.Actual, value, comparison);
                    break;
                case "visible":
                    browser.Find(Need(check));
                    result.Actual = "visible";
                    result.Passed = true;
                    break;
                case "notvisible":
                    var deadline = DateTime.Now.AddSeconds(3);
                    int shown;
                    while ((shown = browser.FindAll(Need(check)).Count) > 0 && DateTime.Now < deadline)
                    {
                        Thread.Sleep(250);
                    }

                    result.Actual = shown == 0 ? "not visible" : $"{shown} visible";
                    result.Passed = shown == 0;
                    break;
                case "countatleast":
                case "countequals":
                    int expected = int.Parse(value);
                    if (expected > 0)
                    {
                        TryFind(browser, Need(check));
                    }

                    int count = browser.FindAll(Need(check)).Count;
                    result.Actual = count.ToString();
                    result.Passed = check.Check.Equals("countEquals", StringComparison.OrdinalIgnoreCase) ? count == expected : count >= expected;
                    break;
                case "alltextcontain":
                    TryFind(browser, Need(check));
                    var texts = browser.FindAll(Need(check)).Select(TextOf).ToList();
                    var misses = texts.Where(t => !t.Contains(Normalize(value), comparison)).ToList();
                    result.Passed = texts.Count > 0 && misses.Count == 0;
                    result.Actual = texts.Count == 0 ? "no matching elements"
                        : misses.Count == 0 ? $"all {texts.Count} contain it"
                        : $"{misses.Count} of {texts.Count} do not, e.g. \"{Shorten(misses[0], 80)}\"";
                    break;
                default:
                    throw new ArgumentException($"Unknown check \"{check.Check}\".");
            }
        }
        catch (Exception e)
        {
            result.Passed = false;
            result.Actual = FirstLine(e.Message);
        }

        result.Actual = Shorten(result.Actual ?? "", 300);
        return result;
    }

    private static Target Need(PlanCheck check) => check.Target ?? throw new ArgumentException($"\"{check.Check}\" needs a target.");

    private static void TryFind(Browser browser, Target target)
    {
        try
        {
            browser.Find(target);
        }
        catch (NoSuchElementException)
        {
        }
    }

    private static void TryScreenshot(Browser browser, string path)
    {
        try
        {
            browser.Screenshot(path);
        }
        catch (WebDriverException)
        {
        }
    }

    private static string KeyFor(string name) => name.ToLowerInvariant() switch
    {
        "enter" => Keys.Enter,
        "tab" => Keys.Tab,
        "escape" or "esc" => Keys.Escape,
        "backspace" => Keys.Backspace,
        "arrowdown" or "down" => Keys.ArrowDown,
        "arrowup" or "up" => Keys.ArrowUp,
        "space" => Keys.Space,
        _ => name,
    };

    private static string Normalize(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    // The matched text with a little context, instead of the start of a long page.
    private static string Around(string text, string match, StringComparison comparison)
    {
        int at = text.IndexOf(match, comparison);
        if (at < 0 || text.Length <= match.Length + 80)
        {
            return text;
        }

        int start = Math.Max(0, at - 40);
        int end = Math.Min(text.Length, at + match.Length + 40);
        return (start > 0 ? "…" : "") + text[start..end] + (end < text.Length ? "…" : "");
    }

    private static string Shorten(string text, int max) => text.Length <= max ? text : text[..max] + "…";

    private static string FirstLine(string message) => Shorten(message.Split('\n')[0].Trim(), 300);

    public static string Safe(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return new string(name.Select(c => invalid.Contains(c) || c == ' ' ? '-' : c).ToArray());
    }
}

public static class Verdict
{
    public const string Passed = "Passed";
    public const string Failed = "Failed";
    public const string Error = "Error";
    public const string NotRun = "NotRun";
}

public class RunResult
{
    public string? Story { get; set; }
    public string? Source { get; set; }
    public string Url { get; set; } = "";
    public string? Browser { get; set; }
    public DateTime Started { get; set; }
    public DateTime Finished { get; set; }
    public List<CaseResult> Cases { get; set; } = new();
}

public class CaseResult
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Jira { get; set; }
    public string Verdict { get; set; } = global::Verdict.Error;
    public string? Note { get; set; }
    public double DurationSeconds { get; set; }
    public List<StepResult> Steps { get; set; } = new();
    public List<CheckResult> Checks { get; set; } = new();
    public string? FinalScreenshot { get; set; }
    public string? Video { get; set; }
    public string? ConsoleLog { get; set; }
    public string? NetworkLog { get; set; }
    public int ConsoleEntries { get; set; }
    public int NetworkFailures { get; set; }
}

public class StepResult
{
    public int Number { get; set; }
    public string Text { get; set; } = "";
    public string Status { get; set; } = "not run";
    public string? Error { get; set; }
    public string? Screenshot { get; set; }
}

public class CheckResult
{
    public string Check { get; set; } = "";
    public string? Target { get; set; }
    public string? Value { get; set; }
    public string? Expected { get; set; }
    public string? Actual { get; set; }
    public bool Passed { get; set; }
}

public static class Report
{
    public static string Build(RunResult run)
    {
        var md = new StringBuilder();
        string Icon(string verdict) => verdict switch
        {
            Verdict.Passed => "✅ Passed",
            Verdict.Failed => "❌ Failed",
            Verdict.NotRun => "⏭ Not run",
            _ => "⚠️ Error",
        };
        string Cell(string? text) => (text ?? "").Replace("|", "\\|").Replace("\n", " ");

        md.AppendLine($"# Test execution — {run.Story ?? "test cases"}\n");
        md.AppendLine("| | |\n|---|---|");
        if (run.Source != null)
        {
            md.AppendLine($"| Source | `{run.Source}` |");
        }

        md.AppendLine($"| Site | {run.Url} |");
        md.AppendLine($"| Browser | {run.Browser ?? "-"} |");
        md.AppendLine($"| Executed | {run.Started:yyyy-MM-dd HH:mm} ({(run.Finished - run.Started).TotalMinutes:0.0} min) |");
        md.AppendLine($"| Result | {string.Join(" · ", run.Cases.GroupBy(c => c.Verdict).Select(g => $"{g.Count()} {Icon(g.Key)}"))} |\n");

        md.AppendLine("## Summary\n");
        md.AppendLine("| ID | Jira | Verdict | Checks | Evidence |\n|---|---|---|---|---|");
        foreach (var c in run.Cases)
        {
            var evidence = new List<string>();
            if (c.Video != null)
            {
                evidence.Add($"[video]({c.Video})");
            }

            if (c.FinalScreenshot != null)
            {
                evidence.Add($"[final]({c.FinalScreenshot})");
            }

            string checks = c.Checks.Count == 0 ? "-" : $"{c.Checks.Count(x => x.Passed)}/{c.Checks.Count}";
            md.AppendLine($"| {c.Id} | {c.Jira ?? "-"} | {Icon(c.Verdict)} | {checks} | {string.Join(" · ", evidence)} |");
        }

        foreach (var c in run.Cases)
        {
            md.AppendLine($"\n## {c.Id} — {Cell(c.Title)}\n");
            md.AppendLine($"**Verdict:** {Icon(c.Verdict)} · {c.DurationSeconds:0.0}s" + (c.Note != null ? $" · {Cell(c.Note)}" : ""));
            if (c.ConsoleLog != null)
            {
                md.AppendLine($"\n**Logs:** [console]({c.ConsoleLog}) — {c.ConsoleEntries} errors/warnings · [network]({c.NetworkLog}) — {c.NetworkFailures} failed requests");
            }
            if (c.Steps.Count > 0)
            {
                md.AppendLine("\n| # | Step | Result | Screenshot |\n|---|---|---|---|");
                foreach (var s in c.Steps)
                {
                    string status = s.Status == "error" ? $"⚠️ {Cell(s.Error)}" : s.Status;
                    md.AppendLine($"| {s.Number} | {Cell(s.Text)} | {status} | {(s.Screenshot != null ? $"[step {s.Number}]({s.Screenshot})" : "-")} |");
                }
            }

            if (c.Checks.Count > 0)
            {
                md.AppendLine("\n| Expected | Check | Actual | Result |\n|---|---|---|---|");
                foreach (var k in c.Checks)
                {
                    md.AppendLine($"| {Cell(k.Expected)} | `{k.Check}` {Cell(k.Target)} {(k.Value != null ? $"\"{Cell(k.Value)}\"" : "")} | {Cell(k.Actual)} | {(k.Passed ? "✅" : "❌")} |");
                }
            }
        }

        return md.ToString();
    }
}
