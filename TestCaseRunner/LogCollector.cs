using System.Text.Json;
using System.Text.Json.Nodes;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools;

// Collects browser console errors/warnings, uncaught exceptions and failed network requests
// (HTTP >= 400 or no response) through the DevTools session - evidence for the "Console /
// Network Logs" section of a bug report. Chrome/Edge only; best effort like the recorder.
public sealed class LogCollector
{
    private const int MaxEntries = 500;

    private readonly DevToolsSession session;
    private readonly DateTime started = DateTime.Now;
    private readonly object gate = new();
    private readonly List<string> console = new();
    private readonly List<string> network = new();
    private readonly Dictionary<string, string> requestUrls = new();

    private LogCollector(DevToolsSession session)
    {
        this.session = session;
    }

    public int ConsoleCount { get { lock (gate) { return console.Count; } } }
    public int NetworkCount { get { lock (gate) { return network.Count; } } }

    public static LogCollector? TryStart(IWebDriver driver, out string? error)
    {
        error = null;
        if (driver is not IDevTools devTools)
        {
            error = "this browser has no DevTools support - logs need Chrome or Edge";
            return null;
        }

        try
        {
            var collector = new LogCollector(ScreenRecorder.OpenDevToolsSession(driver, devTools));
            collector.session.DevToolsEventReceived += collector.OnEvent;
            foreach (var domain in new[] { "Runtime", "Log", "Network" })
            {
                collector.session.SendCommand($"{domain}.enable", new JsonObject()).GetAwaiter().GetResult();
            }

            return collector;
        }
        catch (Exception e)
        {
            error = e.InnerException?.Message ?? e.Message;
            return null;
        }
    }

    // Stops collecting and writes the two log files.
    public void StopAndWrite(string consolePath, string networkPath)
    {
        session.DevToolsEventReceived -= OnEvent;
        lock (gate)
        {
            File.WriteAllLines(consolePath, console.Count > 0 ? console : new List<string> { "(no console errors or warnings)" });
            File.WriteAllLines(networkPath, network.Count > 0 ? network : new List<string> { "(no failed network requests)" });
        }
    }

    private void OnEvent(object? sender, DevToolsEventReceivedEventArgs e)
    {
        try
        {
            var data = e.EventData;
            switch (e.EventName)
            {
                case "consoleAPICalled":
                    string type = Str(data, "type");
                    if (type is "error" or "warning" or "assert")
                    {
                        var args = data.TryGetProperty("args", out var a) && a.ValueKind == JsonValueKind.Array
                            ? string.Join(" ", a.EnumerateArray().Select(ArgText))
                            : "";
                        AddConsole($"console.{type}: {args}");
                    }

                    break;
                case "exceptionThrown":
                    var details = data.GetProperty("exceptionDetails");
                    string description = details.TryGetProperty("exception", out var ex) ? Str(ex, "description") : "";
                    AddConsole($"uncaught exception: {(description.Length > 0 ? description.Split('\n')[0] : Str(details, "text"))} ({Str(details, "url")}:{Num(details, "lineNumber")})");
                    break;
                case "entryAdded":
                    var entry = data.GetProperty("entry");
                    string level = Str(entry, "level");
                    if (level is "error" or "warning")
                    {
                        AddConsole($"{level} [{Str(entry, "source")}]: {Str(entry, "text")}{(entry.TryGetProperty("url", out var u) ? $" ({u.GetString()})" : "")}");
                    }

                    break;
                case "requestWillBeSent":
                    lock (gate)
                    {
                        requestUrls[Str(data, "requestId")] = $"{Str(data.GetProperty("request"), "method")} {Str(data.GetProperty("request"), "url")}";
                    }

                    break;
                case "responseReceived":
                    var response = data.GetProperty("response");
                    int status = (int)Num(response, "status");
                    if (status >= 400)
                    {
                        AddNetwork($"HTTP {status} {Str(data, "type")} {Str(response, "url")}");
                    }

                    break;
                case "loadingFailed":
                    if (!(data.TryGetProperty("canceled", out var canceled) && canceled.GetBoolean()))
                    {
                        AddNetwork($"FAILED {Str(data, "errorText")} {Str(data, "type")} {RequestLine(Str(data, "requestId"))}");
                    }

                    break;
            }
        }
        catch (Exception)
        {
            // A malformed event must not break the run.
        }
    }

    private string RequestLine(string requestId)
    {
        lock (gate)
        {
            return requestUrls.TryGetValue(requestId, out var line) ? line : $"(request {requestId})";
        }
    }

    private void AddConsole(string text) => Add(console, text);

    private void AddNetwork(string text) => Add(network, text);

    private void Add(List<string> list, string text)
    {
        lock (gate)
        {
            if (list.Count < MaxEntries)
            {
                list.Add($"[{(DateTime.Now - started).TotalSeconds,6:0.0}s] {Shorten(text)}");
            }
        }
    }

    private static string ArgText(JsonElement arg) =>
        arg.TryGetProperty("value", out var v) ? v.ToString()
        : arg.TryGetProperty("description", out var d) ? d.GetString() ?? ""
        : Str(arg, "type");

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static double Num(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;

    private static string Shorten(string text)
    {
        text = text.Replace('\n', ' ').Replace('\r', ' ');
        return text.Length <= 400 ? text : text[..400] + "…";
    }
}
