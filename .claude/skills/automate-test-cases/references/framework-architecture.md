# Architecture of this SpecFlow + Selenium suite

Derived from the code. Match it exactly — a new file that breaks the pattern is worse than one
following an imperfect one.

## Layout

```
SpecFlowSeleniumTests/
  Features/          search.feature          <- Gherkin. *.feature.cs is GENERATED, never edit
  StepDefinitions/   homePageSteps.cs        <- [Binding] classes
  Pages/             basePage.cs, homePage.cs, searchResultsPage.cs
  Hooks/             hooks.cs                <- BeforeScenario/AfterScenario, static driver
  Drivers/           webdriverfactory.cs
  Utilites/          configManager.cs, enviromentSetting.cs, screenRecorder.cs, mjpegAviWriter.cs
                     <- folder is misspelt, keep it; the two recorder files are shared with TestCaseRunner/
  testingEnv.json    <- Browser, Url, Screenshot, Video; copied to output
```

## Stack

`net10.0`, NUnit 4.3.2, SpecFlow.NUnit 3.9.74, Selenium 4.49, `SpecFlow.Tools.MsBuild.Generation`.
csproj: `ImplicitUsings`, `Nullable enable`, global `<Using Include="NUnit.Framework" />`.

## How a scenario runs

`Hooks` owns a **static** driver. `[BeforeScenario]` builds a fresh driver, navigates to
`testingEnv.json`'s Url, maximises; `[AfterScenario]` does `driver.Quit()` + `Dispose()`. So:

1. Every scenario starts on the home page — the `Given` constructs the page object and asserts
   the URL; never write a "navigate to the store" step.
2. Scenarios are independent (fresh browser) — never depend on another scenario's state.
3. The hook overwrites the static field per scenario — **never enable parallel execution**.

**Evidence (since 2026-12-08).** `Hooks` takes `ScenarioContext` by constructor injection. Before
each scenario it starts `ScreenRecorder` (Chrome DevTools screencast → MJPEG `.avi`); after it, it
saves `final.png` / `failure.png` (failure = status not OK, including Ignore (open questions) and undefined
steps) and attaches both via `TestContext.AddTestAttachment` — they appear in the `.trx` and Test
Explorer. Files: `bin/Debug/net10.0/TestEvidence/<run stamp>/<NNN>-<scenario title>/`. Controlled by
`Screenshot` / `Video` in `testingEnv.json`: `Always` | `OnFailure` | `Never`. Evidence is best
effort — a capture error is logged, never fails the scenario, and the driver is always quit.
Selenium 4.49 ships DevTools 151–153; for a newer Chrome the recorder pins 153 (generic commands
only), so don't "fix" that. Never add per-step `Thread.Sleep`s for the video.

Config: `ConfigManager.GetInstance().environmentSetting` (singleton reading `testingEnv.json` from
the working directory). Currently Chrome against `https://ecommerce-playground.lambdatest.io/`.
Never hard-code a URL in a step.

`WebDriveFactory.GetBrowser(string)` handles only `"Chrome"` and `"FireFox"` (capital F) and
**returns `null`** otherwise — a typo'd browser surfaces as a `NullReferenceException` in the hook.

## BasePage

Supplies `driver`, a 10-second `WebDriverWait wait`, `ClickOnElement(By)` and
`EnterTextInElement(By, string)`. The trap:

```csharp
public void EnterTextInElement(By Locator, string text)
{
    driver.FindElement(Locator).SendKeys(text);   // no Clear()
}
```

Two searches in one session append ("iMac" then "Mac" → "iMacMac"). For "same results as TC-01"
cases: prefer one action per scenario and assert against known expected content; if two searches
are truly needed, navigate home between them or add a clear-then-type page method.

## Naming

- Files camelCase (`homePage.cs`, `homePageSteps.cs`); feature files lowercase (`search.feature`).
- Classes PascalCase, deliberately not matching file casing (`homePage.cs` → `HomePage`).
- Page classes end in `Page`; step classes in `Steps`.

## Feature ↔ binding contract

Gherkin rules live in `create-feature-files/references/gherkin-conventions.md`. On the C# side:

- Step text in the `.feature` and in the `[Given]`/`[When]`/`[Then]` attribute must match
  **character for character**.
- Tags map to NUnit `TestCategory`: `@PRAC-1` → `dotnet test --filter "TestCategory=PRAC-1"`.
- The generated code-behind passes step text as a plain string
  (`testRunner.Given("user in any page of the website", ...)`), so unbound and ambiguous steps
  both compile and fail only at run time. Before writing any binding, grep `StepDefinitions/` for
  the text and near-duplicates ("user searches for a product" vs "user search for product").
  Extend the existing class; never a second `[Binding]` class for the same page.

## Step definitions

```csharp
using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

[Binding]
public class HomePageSteps
{
    private const string _specificCategoryData = "Laptops";
    private const string _searchText = "Dell";
    HomePage homePage;
    SearchResultsPage searchResultsPage;

    [Given("user in any page of the website")]
    public void UserInAnyPageOnTheWebsite()
    {
        homePage = new HomePage(Hooks.driver);

        Assert.That(Hooks.driver.Url, Does.Contain("ecommerce-playground.lambdatest"));
    }
}
```

- No namespace; no `using NUnit.Framework` (global).
- `[Binding]` on the class; `[Given("...")]`, not `[Given(@"...")]`.
- Method name = PascalCase restatement of the step text.
- Page objects are fields, constructed from `Hooks.driver` in the step that first needs them.
- Fixed data: `private const` prefixed `_`. Per-example data: step parameter via `Scenario Outline`.
- Assertions in NUnit constraint style: `Assert.That(actual, Does.Contain(expected))`.

## Page objects

```csharp
using OpenQA.Selenium;

public class SearchResultsPage : BasePage
{
    private readonly By SeachHeader = By.XPath("//h1[contains(text(),'Search')]");

    public SearchResultsPage(IWebDriver driver) : base(driver) { }

    public string GetSearchHeaderText()
    {
        return wait.Until(d => d.FindElement(SeachHeader)).Text;
    }
}
```

- Extend `BasePage`; extend existing page classes rather than adding a parallel one.
- Locators: `private readonly By`, PascalCase, at the top. Leave existing typos (`SeachHeader`)
  unless editing that line anyway.
- Prefer CSS; XPath where text matching is needed.
- Actions return `void`; queries return what the assertion needs (`string`, `bool`, `IList<...>`).
- `wait.Until(...)` for anything after a page transition/async load — a bare `FindElement` right
  after a click is a flake.

## Build baseline

Full build as of 2026-12-09: succeeds with **16 warnings**, all nullable (`CS8618`, `CS8600`,
`CS8603`) across `hooks.cs`, the step classes, `checkoutPage.cs`, `configManager.cs`,
`enviromentSetting.cs`, `webdriverfactory.cs`. All pre-existing. (Until 2026-12-08 there were also
2 × `NU1903` for transitive `Newtonsoft.Json` 9.0.1; Allure.SpecFlow pulls 13.x, which removed them.)

An **incremental** build that skips C# compilation reports 0 warnings; editing a `.feature`
forces recompilation and the count jumps 0 → 16 with nothing wrong. Compare like with
like, or build twice.

## Allure report

`Allure.SpecFlow` 2.15.0 (registered in `specflow.json`, configured in `allureConfig.json`) writes
one result per scenario to `bin/Debug/net10.0/allure-results/` as it finishes: Gherkin steps,
status, `@PRAC-n` tag → Jira issue link, other tags as labels, and the screenshot + recording
(attached in `Hooks.Quit`, shown under the scenario's tear-down). `Hooks/allureReportHooks.cs`
empties the results folder at `[BeforeTestRun]` and at `[AfterTestRun]` runs
`npx allure-commandline generate` into `SpecFlowSeleniumTests/allure-report/` (keeps history for
trends; needs Java + Node; best effort, never fails the run; `"AllureReport": false` in
`testingEnv.json` turns it off). View it with
`npx allure-commandline@2.46.2 open SpecFlowSeleniumTests/allure-report` — opening `index.html`
directly from disk shows a blank "Loading" page.

`dotnet test` drives real Chrome against the live public site — slow, depends on the site and its
catalogue; run only when the user asks.
