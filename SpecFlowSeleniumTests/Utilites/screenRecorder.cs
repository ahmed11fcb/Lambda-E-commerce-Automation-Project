using System.Reflection;
using System.Text.Json.Nodes;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools;

// Records the browser viewport through the Chrome DevTools screencast and writes it as an
// MJPEG .avi. Chrome only sends a frame when the page changes, so a timer re-writes the
// latest frame at a fixed rate to keep the video in real time. Chrome/Edge only.
public sealed class ScreenRecorder : IDisposable
{
    private const int Fps = 4;
    private const int MaxWidth = 1280;
    private const int MaxHeight = 800;
    private const int JpegQuality = 60;

    private readonly DevToolsSession session;
    private readonly string path;
    private readonly object gate = new();
    private readonly CancellationTokenSource stopping = new();
    private byte[]? latestFrame;
    private MjpegAviWriter? writer;
    private Task? ticker;
    private bool stopped;

    private ScreenRecorder(DevToolsSession session, string path)
    {
        this.session = session;
        this.path = path;
    }

    // Returns null (with the reason in `error`) instead of throwing: a recording problem
    // must never fail the test it is recording.
    public static ScreenRecorder? TryStart(IWebDriver driver, string path, out string? error)
    {
        error = null;
        if (driver is not IDevTools devTools)
        {
            error = "this browser has no DevTools support - video recording needs Chrome or Edge";
            return null;
        }

        try
        {
            var recorder = new ScreenRecorder(OpenDevToolsSession(driver, devTools), path);
            recorder.Begin();
            return recorder;
        }
        catch (Exception e)
        {
            error = e.InnerException?.Message ?? e.Message;
            return null;
        }
    }

    // Selenium refuses a browser newer than the DevTools versions it ships (Selenium 4.49 knows
    // 151-153; this machine runs Chrome 158). The recorder only sends generic commands, so when
    // the browser is newer we pin the newest version Selenium knows - chosen up front, so there is
    // never a failed connection attempt against the test's browser.
    public static DevToolsSession OpenDevToolsSession(IWebDriver driver, IDevTools devTools)
    {
        int[]? supported = typeof(DevToolsDomains)
            .GetProperty("SupportedDevToolsVersions", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static)
            ?.GetValue(null) as int[];
        string? browserVersion = (driver as IHasCapabilities)?.Capabilities.GetCapability("browserVersion")?.ToString();

        if (supported is { Length: > 0 }
            && int.TryParse(browserVersion?.Split('.')[0], out int browserMajor)
            && browserMajor > supported.Max())
        {
            return devTools.GetDevToolsSession(new DevToolsOptions { ProtocolVersion = supported.Max() });
        }

        return devTools.GetDevToolsSession();
    }

    // Stops recording and returns the video path, or null if no frame was captured.
    public string? Stop()
    {
        if (stopped)
        {
            return writer?.FrameCount > 0 ? path : null;
        }

        stopped = true;
        stopping.Cancel();
        try
        {
            ticker?.Wait(TimeSpan.FromSeconds(2));
        }
        catch (AggregateException)
        {
        }

        session.DevToolsEventReceived -= OnEvent;
        try
        {
            session.SendCommand("Page.stopScreencast", new JsonObject()).Wait(TimeSpan.FromSeconds(2));
        }
        catch (Exception)
        {
            // The browser may already be gone; the frames we have are still valid.
        }

        lock (gate)
        {
            WriteLatestFrame();
            writer?.Dispose();
            return writer?.FrameCount > 0 ? path : null;
        }
    }

    public void Dispose()
    {
        Stop();
        stopping.Dispose();
    }

    private void Begin()
    {
        session.DevToolsEventReceived += OnEvent;
        session.SendCommand("Page.enable", new JsonObject()).GetAwaiter().GetResult();
        session.SendCommand("Page.startScreencast", new JsonObject
        {
            ["format"] = "jpeg",
            ["quality"] = JpegQuality,
            ["maxWidth"] = MaxWidth,
            ["maxHeight"] = MaxHeight,
            ["everyNthFrame"] = 1,
        }).GetAwaiter().GetResult();

        ticker = Task.Run(async () =>
        {
            while (!stopping.IsCancellationRequested)
            {
                await Task.Delay(1000 / Fps, stopping.Token).ContinueWith(_ => { });
                lock (gate)
                {
                    if (!stopped)
                    {
                        WriteLatestFrame();
                    }
                }
            }
        });
    }

    private void OnEvent(object? sender, DevToolsEventReceivedEventArgs e)
    {
        if (e.EventName != "screencastFrame")
        {
            return;
        }

        var frame = Convert.FromBase64String(e.EventData.GetProperty("data").GetString() ?? "");
        int frameSessionId = e.EventData.GetProperty("sessionId").GetInt32();
        lock (gate)
        {
            latestFrame = frame;
        }

        // Chrome stops sending frames until each one is acknowledged.
        session.SendCommand("Page.screencastFrameAck", new JsonObject { ["sessionId"] = frameSessionId })
            .ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
    }

    // Caller holds `gate`.
    private void WriteLatestFrame()
    {
        if (latestFrame == null || latestFrame.Length == 0)
        {
            return;
        }

        if (writer == null)
        {
            var (width, height) = MjpegAviWriter.JpegSize(latestFrame);
            writer = new MjpegAviWriter(path, width, height, Fps);
        }

        writer.AddFrame(latestFrame);
    }
}
