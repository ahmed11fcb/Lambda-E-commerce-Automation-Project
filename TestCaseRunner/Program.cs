using System.Text;
using OpenQA.Selenium;

// dotnet run --project TestCaseRunner -- run     --plan <plan.json> --out <dir> [--case TC-01]
// dotnet run --project TestCaseRunner -- inspect --url <url> [--scope <css>] [--find <text>] [--headless]
// dotnet run --project TestCaseRunner -- inspect --plan <plan.json> --case TC-01 [--scope <css>] [--find <text>]
//   (inspect with --plan first performs that case's steps, to see the page the checks will run on)
try
{
    switch (args.FirstOrDefault())
    {
        case "run":
            return Runner.Run(Plan.Load(Required("--plan")), Required("--out"), Option("--case"));
        case "inspect":
            return Inspector.Inspect(Option("--url"), Option("--plan"), Option("--case"), Option("--scope"),
                Option("--find"), args.Contains("--headless"), Option("--shot"));
        default:
            Console.Error.WriteLine("Usage: run --plan <plan.json> --out <dir> [--case TC-01]\n"
                + "       inspect (--url <url> | --plan <plan.json> --case <id>) [--scope <css>] [--find <text>] [--headless] [--shot <png>]");
            return 2;
    }
}
catch (Exception e) when (e is ArgumentException or InvalidDataException or FileNotFoundException or System.Text.Json.JsonException)
{
    Console.Error.WriteLine($"error: {e.Message}");
    return 2;
}

string? Option(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}

string Required(string name) => Option(name) ?? throw new ArgumentException($"{name} is required.");

// Lists the visible interactive elements of a page, one compact line each, with a selector that
// is unique on the page - so the plan can use real locators instead of guessed ones.
public static class Inspector
{
    private const int MaxElements = 150;

    private const string Script = """
        const scope = arguments[0] ? document.querySelector(arguments[0]) : document.body;
        if (!scope) return 'scope not found';
        const sel = 'a,button,input,select,textarea,[role=button],[role=link],[role=tab],[role=menuitem],[onclick],label,h1,h2,h3,.alert,[class*=error],[class*=message]';
        const seen = new Set(); const out = [];
        const q = s => { try { return document.querySelectorAll(s).length === 1; } catch { return false; } };
        const esc = v => CSS.escape(v);
        function selector(e) {
          if (e.id && q('#' + esc(e.id))) return '#' + esc(e.id);
          const tag = e.tagName.toLowerCase();
          for (const a of ['name','data-testid','aria-label','placeholder','title','type']) {
            const v = e.getAttribute(a);
            if (v) { const s = `${tag}[${a}="${v.replace(/"/g,'\\"')}"]`; if (q(s)) return s; }
          }
          const href = e.getAttribute('href');
          if (href && href.length < 120) { const s = `${tag}[href="${href.replace(/"/g,'\\"')}"]`; if (q(s)) return s; }
          let path = [], n = e;
          while (n && n.nodeType === 1 && n !== document.body && path.length < 5) {
            let part = n.tagName.toLowerCase();
            if (n.id && q('#' + esc(n.id))) {
              path.unshift('#' + esc(n.id));
              const s = path.join(' > ');
              if (q(s)) return s;
              break;
            }
            const cls = [...n.classList].filter(c => !/^(active|show|open|hover|focus)/.test(c)).slice(0, 2);
            if (cls.length) part += '.' + cls.map(esc).join('.');
            const sib = n.parentElement ? [...n.parentElement.children].filter(c => c.tagName === n.tagName) : [];
            if (sib.length > 1) part += `:nth-of-type(${sib.indexOf(n) + 1})`;
            path.unshift(part);
            const s = path.join(' > ');
            if (q(s)) return s;
            n = n.parentElement;
          }
          return path.join(' > ') + '  (not unique)';
        }
        for (const e of scope.querySelectorAll(sel)) {
          if (seen.has(e)) continue; seen.add(e);
          const r = e.getBoundingClientRect(); const st = getComputedStyle(e);
          if ((r.width === 0 && r.height === 0) || st.visibility === 'hidden' || st.display === 'none') continue;
          const tag = e.tagName.toLowerCase();
          let kind = tag + (e.type && tag === 'input' ? `[${e.type}]` : '');
          let text = (e.innerText || e.value || e.getAttribute('aria-label') || e.getAttribute('placeholder') || e.getAttribute('title') || e.getAttribute('alt') || '').replace(/\s+/g,' ').trim().slice(0, 70);
          if (tag === 'select') text = 'options: ' + [...e.options].slice(0, 12).map(o => o.text.trim()).join(' | ');
          out.push(`${kind} | ${JSON.stringify(text)} | ${selector(e)}`);
        }
        return out.join('\n');
        """;

    public static int Inspect(string? url, string? planPath, string? caseId, string? scope, string? find, bool headless, string? shot)
    {
        Plan? plan = planPath != null ? Plan.Load(planPath) : null;
        url ??= plan?.Url ?? throw new ArgumentException("inspect needs --url, or --plan with --case.");

        using var browser = new Browser(plan?.Browser ?? "Chrome", headless || (plan?.Headless ?? false));
        browser.Driver.Navigate().GoToUrl(url);
        browser.WaitForReady();

        if (plan != null && caseId != null)
        {
            var planCase = plan.Cases.FirstOrDefault(c => c.Id.Equals(caseId, StringComparison.OrdinalIgnoreCase))
                           ?? throw new ArgumentException($"No case {caseId} in the plan.");
            var tmp = Path.Combine(Path.GetTempPath(), "testcaserunner-inspect");
            Directory.CreateDirectory(tmp);
            PerformSteps(browser, planCase, tmp, url);
        }

        var listing = ((IJavaScriptExecutor)browser.Driver).ExecuteScript(Script, scope ?? "")?.ToString() ?? "";
        var lines = listing.Split('\n', StringSplitOptions.RemoveEmptyEntries).AsEnumerable();
        if (find != null)
        {
            lines = lines.Where(l => l.Contains(find, StringComparison.OrdinalIgnoreCase));
        }

        var shown = lines.ToList();
        var output = new StringBuilder();
        output.AppendLine($"# {browser.Driver.Title} — {browser.Driver.Url}");
        output.AppendLine("# kind | text | css");
        foreach (var line in shown.Take(MaxElements))
        {
            output.AppendLine(line);
        }

        if (shown.Count > MaxElements)
        {
            output.AppendLine($"# … {shown.Count - MaxElements} more - narrow with --scope <css> or --find <text>");
        }

        Console.Write(output.ToString());
        if (shot != null)
        {
            browser.Screenshot(shot);
            Console.WriteLine($"# screenshot: {Path.GetFullPath(shot)}");
        }

        return 0;
    }

    // Replays a case's steps (stopping at the first that fails) so the listing shows the page the
    // case ends on - where its checks will run.
    private static void PerformSteps(Browser browser, PlanCase planCase, string scratchDir, string url)
    {
        foreach (var step in planCase.Steps)
        {
            foreach (var action in step.Actions)
            {
                try
                {
                    Runner.Perform(browser, action, scratchDir, url);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"! step \"{step.Text}\" failed: {e.Message.Split('\n')[0]}");
                    return;
                }
            }
        }
    }
}
