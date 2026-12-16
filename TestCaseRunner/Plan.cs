using System.Text.Json;
using System.Text.Json.Serialization;

// The JSON plan the execute-test-cases skill writes from a TestCases/<KEY>-test-cases.md file.
// Schema and examples: .claude/skills/execute-test-cases/references/plan-format.md
public class Plan
{
    public string? Story { get; set; }
    public string? Source { get; set; }
    public string Url { get; set; } = "";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; }
    public bool Video { get; set; } = true;
    // Console errors/warnings and failed network requests per case (Chrome/Edge).
    public bool Logs { get; set; } = true;
    public List<PlanCase> Cases { get; set; } = new();

    public static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static Plan Load(string path)
    {
        var plan = JsonSerializer.Deserialize<Plan>(File.ReadAllText(path), Json)
                   ?? throw new InvalidDataException("Plan file is empty.");
        if (string.IsNullOrWhiteSpace(plan.Url))
        {
            throw new InvalidDataException("Plan needs a \"url\".");
        }

        return plan;
    }
}

public class PlanCase
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Jira { get; set; }
    // Set when the case cannot be executed by the runner (real payment card, email inbox, ...).
    public string? ManualOnly { get; set; }
    public List<PlanStep> Steps { get; set; } = new();
    public List<PlanCheck> Checks { get; set; } = new();
}

public class PlanStep
{
    public string Text { get; set; } = "";
    public List<PlanAction> Actions { get; set; } = new();
}

public class PlanAction
{
    // goto | click | type | press | select | hover | scroll | waitFor | wait | back | refresh | screenshot
    public string Action { get; set; } = "";
    public Target? Target { get; set; }
    public string? Value { get; set; }
    public bool Append { get; set; }
}

public class PlanCheck
{
    // urlContains | titleContains | textContains | textNotContains | textEquals | visible | notVisible
    // | countAtLeast | countEquals | allTextContain | valueEquals
    public string Check { get; set; } = "";
    public Target? Target { get; set; }
    public string? Value { get; set; }
    public bool IgnoreCase { get; set; } = true;
    // The Expected Result line this check verifies, quoted into the report.
    public string? Expected { get; set; }
}

public class Target
{
    public string? Css { get; set; }
    public string? Xpath { get; set; }
    // Visible text, value, placeholder, aria-label or title of the element.
    public string? Text { get; set; }
    public string? Tag { get; set; }
    public bool Contains { get; set; }
    public int Index { get; set; }
    // Count/inspect elements even when not visible - for evidence about the page source only
    // (e.g. which options a hidden menu contains). Never use it to act on an element.
    public bool IncludeHidden { get; set; }

    public override string ToString() =>
        Css != null ? $"css={Css}" :
        Xpath != null ? $"xpath={Xpath}" :
        $"text{(Contains ? "~" : "=")}\"{Text}\"{(Tag != null ? $" ({Tag})" : "")}" + (Index > 0 ? $" #{Index}" : "")
        + (IncludeHidden ? " [incl. hidden]" : "");
}
