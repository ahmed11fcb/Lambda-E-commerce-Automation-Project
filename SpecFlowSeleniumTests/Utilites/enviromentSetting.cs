public class EnvironmentSetting
{
    public string Browser { get; set; }
    public string Url { get; set; }

    // Evidence attached to every scenario's test result: Always, OnFailure or Never.
    public CaptureMode Screenshot { get; set; } = CaptureMode.Always;
    public CaptureMode Video { get; set; } = CaptureMode.Always;

    // Build the HTML Allure report (needs Java + Node/npx) when the test run ends.
    public bool AllureReport { get; set; } = true;
}

public enum CaptureMode
{
    Always,
    OnFailure,
    Never
}
