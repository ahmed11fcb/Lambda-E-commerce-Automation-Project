# CLAUDE.md

QA automation for the LambdaTest e-commerce playground (https://ecommerce-playground.lambdatest.io/),
driven from Jira project **PRAC** (https://your-domain.atlassian.net). User stories become reviewed
manual test cases, then SpecFlow scenarios, then runs with evidence, bug reports and an Allure report.

## Repository map

| Path | What it is |
|---|---|
| `SpecFlowSeleniumTests/` | The automated suite: SpecFlow 3.9.74 + NUnit 4.3.2 + Selenium 4.49, net10.0 |
| `TestCaseRunner/` | Console tool that executes the manual cases in a real browser (`run`, `inspect`) |
| `Backlog/DRAFT-<AREA>-backlog.md` | Draft Epics and Stories from exploration, kept here until they are created in Jira |
| `TestCases/<KEY>-test-cases.md` | Reviewed manual test cases per story: the source for feature files |
| `TestRuns/<KEY>/<stamp>/` | Evidence from manual-case runs (plan.json, screenshots, recordings, report.md) |
| `BugReports/<KEY>/BUG-NN-*.md` | Bug reports; `BugReports/README.md` maps them to Jira keys |
| `.claude/skills/` | One skill per workflow step (see "Working on a user story") |
| `.claude/agents/` | Read-only review subagents: `test-case-reviewer`, `story-coverage-reviewer`, `bug-report-reviewer` |
| `evals/` | Token-budget evals for the skills |

## Working on a user story from scratch

Follow these steps in order. Each step has a skill; use it rather than improvising.

| # | Step | Skill | Output |
|---|---|---|---|
| 0 | (No story yet) explore the site, create Epics/Stories | `explore-website-to-jira` | PRAC Epics + Stories |
| 1 | Read the story, design test cases | `jira-test-cases` | `TestCases/<KEY>-test-cases.md` |
| 2 | Publish the reviewed cases to Jira | `jira-publish-test-cases` | Sub-tasks linked to the story |
| 3 | Execute the cases manually on the live site | `execute-test-cases` | `TestRuns/<KEY>/<stamp>/` |
| 4 | Report every real failure | `create-bug-report` | `BugReports/<KEY>/`, then Jira Bugs |
| 5 | Write or extend the `.feature` file | `create-feature-files` | `SpecFlowSeleniumTests/Features/<area>.feature` |
| 6 | Write step definitions and page objects | `automate-test-cases` | `StepDefinitions/`, `Pages/` |
| 7 | Build, run, read the Allure report | (commands below) | `SpecFlowSeleniumTests/allure-report/` |
| 8 | Review the new C# code | `review-and-fix` | Formatting, naming and logic fixes |

After step 1 and step 4, review the output with the subagents in `.claude/agents/`:
- `test-case-reviewer` checks that the cases in `TestCases/*.md` are well written.
- `story-coverage-reviewer` checks that they fully cover the story. Give it one story key; it
  checks ACs, positive, negative, edge, boundary and non-functional coverage, and which cases are
  automated.
- `bug-report-reviewer` checks `BugReports/**/BUG-*.md`.

They only report; fixing is a separate step.

Rules for the whole flow:
- **Each test-case file has an "Open questions for the team" section.** Where an acceptance criterion
  is ambiguous, record it there. Never invent the expected behaviour.
- **When the site changes,** add a dated `## Revision YYYY-MM-DD` section to the test-case file
  rather than silently rewriting cases.
- **Keep ids in sync.** A scenario's tags are its story key and TC ids: `@PRAC-30 @TC-03`. The
  TC ids in the feature, the test-case file and the Jira sub-task must be the same.

## Jira and data rules (always)

**Jira writes need the user's approval.**
- Never create, update, comment on, link, transition, assign or delete a PRAC issue without
  explicit approval.
- Approval covers only the items named.
- Reads are fine.

**Conventions for Bug issues.** Bug issue type id is `10078`.
- There is no Priority field, so put these in labels:
  - `severity-<critical|high|medium|low>` (scale defined in the `create-bug-report` skill)
  - `priority-p<1-4>`
  - a feature label
  - `found-by-testing`
  - `needs-product-decision` where it applies
- Link each Bug to its story with "Relates".

**Formatting.** Put every `TC-xx` / `AC-xx` id in Jira text in backticks.

**Test data.** Use made-up data only: `@example.com` addresses and generated names. Never put a
real person's email or personal data in tests, Jira or reports.

## Build, run, report

Run from `SpecFlowSeleniumTests/`:

```bash
dotnet build SpecFlowSeleniumTests.csproj
dotnet test --filter "TestCategory=PRAC-30"                 # one story
dotnet test --filter "TestCategory=PRAC-30&TestCategory=TC-03"   # one case
dotnet test                                                  # everything (~45 min)
```

- **Build baseline:** 16 warnings, all nullable (`CS8618`/`CS8600`/`CS8603`), all pre-existing.
  An incremental build can show 0. More than 16 on a full build means a new warning.
- **A green build proves only that the code compiles.** Unbound steps ("No matching step
  definition") and `AmbiguousStepDefinitionException` show up only at run time.
- **Ask the user before running `dotnet test`.** It drives real Chrome against the live public site.
- **CI:** `.github/workflows/ci.yml` builds on every push and pull request, and fails above the warning
  baseline (`WARNING_BASELINE` there: keep it in step with the line above). The `test` job runs only
  when started by hand (`workflow_dispatch`): headless Chrome on Ubuntu, Allure report as an
  artifact. It fails on broken results only, never on failed ones.

### Allure report: generated automatically after every run

The report needs no manual step. The pieces:
- **Plugin.** `Allure.SpecFlow` 2.15.0, registered in `specflow.json` (`Allure.SpecFlowPlugin`) and
  configured in `allureConfig.json`.
  - `@PRAC-n` tags become issue links and are grouped by story.
  - Results go to `bin/Debug/net10.0/allure-results/`.
- **`Hooks/allureReportHooks.cs` runs once per run:**
  - `[BeforeTestRun]` empties `allure-results/`.
  - `[AfterTestRun]` copies the previous `allure-report/history` (for trends), then runs
    `npx -y allure-commandline@2.46.2 generate <results> --clean -o SpecFlowSeleniumTests/allure-report`.
- **Evidence.** `Hooks/hooks.cs` attaches each scenario's screenshot (`image/png`) and screen
  recording (`video/x-msvideo`) to its Allure result. They appear under the tear-down.
- **On/off switch.** `"AllureReport": true|false` in `testingEnv.json`. Generating the report needs
  Java 17+ and Node 20+.
- **Best effort.** A report failure is logged and never fails the run.

Opening `index.html` from disk shows a blank "Loading" page, so serve the report instead:
`npx allure-commandline@2.46.2 open SpecFlowSeleniumTests/allure-report`

How to read the statuses:

| Status | Meaning here |
|---|---|
| passed | The site meets the scenario |
| failed | The site disagrees with the AC: an assertion failed, or a `BlockedByBugException` says a filed bug removed a control (the message names the bug key). This is a finding, not a test to "fix" |
| skipped | `Assert.Ignore` on an open question: the expected behaviour isn't agreed yet (the message names the question) |
| broken | Anything else: an unbound step, a locator or timing problem, an environment error. **Broken always means the test or the environment needs attention** |

The mapping is set by `failExceptions` in `allureConfig.json` (NUnit assertions plus
`BlockedByBugException`). The plugin marks an `Assert.Ignore` inside a step as broken, so
`[AfterTestRun]` in `Hooks/allureReportHooks.cs` rewrites results whose error is NUnit's
`IgnoreException` to skipped before generating the report.
After a run, explain every broken result. Each one should lead to a test fix or an environment fix.

## Suite architecture

```
SpecFlowSeleniumTests/
  Features/         <area>.feature (lowercase). *.feature.cs is GENERATED: never edit
  StepDefinitions/  <area>Steps.cs: [Binding] classes
  Pages/            basePage.cs + <name>Page.cs: page objects
  Hooks/            hooks.cs (driver, evidence), allureReportHooks.cs (report)
  Drivers/          webdriverfactory.cs ("Chrome" | "FireFox", returns null otherwise)
  Utilites/         configManager.cs, enviromentSetting.cs, screenRecorder.cs, mjpegAviWriter.cs
                    (the folder name is misspelt on purpose: keep it)
  testingEnv.json   Browser, Url, Headless, Screenshot/Video (Always|OnFailure|Never), AllureReport.
                    An env var TestSettings__<Name> overrides any of them (CI sets Headless=true)
```

How a scenario runs:
- **`[BeforeScenario]`** builds a fresh driver, opens `testingEnv.json`'s `Url` and maximises the
  window (headless: a fixed 1920x1080 window instead). So every scenario starts on the home page
  in a new session: empty cart, signed out.
- **`[AfterScenario]`** saves the screenshot and recording, then quits the driver.
- **`Hooks.driver` is static,** so never enable parallel execution.
- **Scenarios are independent.** Never rely on state left by another scenario.
- **Config** comes from `ConfigManager.GetInstance().environmentSetting`. Never hard-code the site
  URL; build routes from it (`$"{baseUrl}/index.php?route=..."`).

Templates to copy: `.claude/skills/automate-test-cases/templates/` (`feature.template`,
`steps.template`, `page.template`).
Full reference: `.claude/skills/automate-test-cases/references/framework-architecture.md` and
`.claude/skills/create-feature-files/references/gherkin-conventions.md`.

### Feature files

- **One file per functional area,** for example `search.feature`, `wishlist.feature`. A new story
  for an existing area extends that area's file.
- **Header block:** `Feature:` followed by the story's As a / I want / So that, copied verbatim.
- **Every scenario is tagged** `@<JIRA-KEY> @<TC-ID>`. An outline carries every TC id it covers.
- **No `Background`.**
- **The first step is always** `Given user in any page of the website`. A `Given` never navigates.
- **One `When` per scenario** for the action under test, then `Then`/`And` for the outcomes.
- **Use a `Scenario Outline`** only when cases differ just by data.
- **Step text is an API.** Before writing a step, grep the existing bindings and reuse their text
  character for character:
  `grep -rn "\[Given\|\[When\|\[Then" SpecFlowSeleniumTests/StepDefinitions/`.
  Never reword a bound step; that unbinds it.

### Step definitions

```csharp
using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-30 - Wishlist (TestCases/PRAC-30-test-cases.md). Products: iMac (41), MacBook (43).
[Binding]
public class WishlistSteps
{
    private const string _emptyWishlistMessage = "Your wish list is empty.";   // fixed data
    private readonly string _email = $"qa.wishlist.{Guid.NewGuid():N}@example.com";

    private readonly WishlistPage wishlistPage;

    public WishlistSteps()
    {
        wishlistPage = new WishlistPage(Hooks.driver);
    }

    [When("user removes \"(.*)\" from the wishlist page")]
    public void UserRemovesFromTheWishlistPage(string product) { ... }
}
```

- **One `[Binding]` class per area,** in a file named `<area>Steps.cs`. Extend it; never add a second
  class for the same area.
- **No namespace.** Don't add `using NUnit.Framework` either: it is global.
- **Attributes:** use `[Given("...")]`, not `@"..."`. Quoted parameters use `\"(.*)\"`. The method
  name is the step text in PascalCase.
- **Comment at the top of the class:** the story key, the test-case file and the test data used.
- **Data:** fixed values are `private const _camelCase`. Per-example values are step parameters.
  Anything that must be unique (emails, accounts) gets a `Guid`.
- **Per-scenario state** goes in private fields: SpecFlow creates a new binding instance for each
  scenario. Don't use `ScenarioContext.Current`.
- **Assertions:** NUnit constraint style with a message, for example
  `Assert.That(actual, Does.Contain(expected), "why")`.
- **Steps call page objects only.** No `FindElement` in step classes.
- **Shared preconditions** reuse the existing steps. For example, `a registered customer account exists`
  (in `loginSteps.cs`) and `user is logged in to the website` (in `wishlistSteps.cs`) each register a
  fresh `@example.com` account through `RegisterPage.Register`.

### Page objects

- **One class per page or area:** `<name>Page.cs` → `public class <Name>Page : BasePage`. Extend
  existing pages before adding new ones.
- **Comment at the top:** what was verified on the live site and when, and which bugs affect it.
- **Locators** are `private readonly By PascalCase` fields at the top of the class.
  - Prefer CSS by id, `name` or `aria-label`. Use XPath only to match visible text.
  - Escape `'` in any name you put into an XPath.
  - For a row or item locator that depends on a name, use a `private static By RowLocator(string name)` helper.
- **Never invent a locator.** Confirm it on the live page (`TestCaseRunner inspect`, or a
  `TestRuns/*/plan.json` that passed). If it can't be confirmed yet, leave a `TODO(<JIRA-KEY>)`.
- **Methods:**
  - Actions return `void`.
  - Queries return what the assertion needs (`string`, `bool`, `int`, `IList<string>`).
  - Navigation methods wait for the target page before returning.
- **Waiting:**
  - Use `wait.Until(...)` (10 s, from `BasePage`) after every page change. Never `Thread.Sleep`.
  - After a click that navigates, wait for the URL or the new page's element, not just
    `readyState`, which can still be `complete` on the old page.
  - Wait for in-place reloads with staleness: `_ = oldRow.TagName` inside a try/catch.
  - Form posts can take more than 10 s, so use a separate 30 s `ajaxWait` that ignores
    `StaleElementReferenceException`.
  - A `bool` query must be able to return `false`. `wait.Until` on a bool throws instead, so
    don't use it inside an `Is...` method that an assertion checks for false.
- **Typing:** `BasePage.EnterTextInElement` does not clear the field. Use a clear-then-type helper.
- **A control a filed bug removed** fails fast with the key in the message, as a failure:
  `throw new BlockedByBugException("... (PRAC-105: listing tiles lost their action buttons).")`
  (`Utilites/blockedByBugException.cs`). Keep `NoSuchElementException` for a missing control that
  no filed bug explains; that stays broken.
- **An unsettled expectation (an open question)** gets a real binding plus
  `// TODO(<KEY> Open question N): ...` and `Assert.Ignore("Open question N: ...")`, which is
  reported as skipped. Don't use `Assert.Inconclusive`: Allure reports it as broken. Never
  assert an invented value.
- **Naming:** files are camelCase (`wishlistPage.cs`), classes PascalCase (`WishlistPage`). Leave
  existing misspellings (`Utilites`, `SeachHeader`) unless you are already editing that line.

## Live-site facts (redesigned store, verified 2026-12-09)

- **Smooth scrolling.** The theme sets `scroll-behavior: smooth`. Call
  `BasePage.ScrollIntoViewInstantly(element)` before clicking anything below the fold.
- **Alerts and toasts vanish after about 3 s.** They appear in `#alert`, `#notification-box-top`
  and `#notification-box-bottom`, so capture their text the moment they show.
  - Toast text spans lines; normalise whitespace before comparing.
  - A toast can cover the header icons, so retry the click on `ElementClickInterceptedException`.
- **Account pages need `customer_token`.** Use a link that carries it
  (`a[href*='route=account/wishlist'][href*='customer_token']`). The header Wish List link drops the
  token and logs the shopper out (PRAC-111).
- **Useful routes:**
  - Register: `index.php?route=account/register`
  - Login: `account/login`
  - Logout: `account/logout`
  - Cart: `checkout/cart`
  - Checkout: `checkout/checkout`
  - Product page: `product/product&product_id=N`
- **Products:**

  | Product | id | Price incl. tax | Ex tax |
  |---|---|---|---|
  | iMac | 41 | $170.00 | $140.00 |
  | MacBook | 43 | $602.00 | $500.00 |
  | Sony VAIO | 46 | $1,202.00 | $1,000.00 |

  MacBook (43) cannot be bought: checkout offers no payment method for it (verified 2026-12-16), so
  journeys that place an order use iMac.
- **Account routes.** Opening `index.php?route=account/account` directly (without `customer_token`)
  logs the shopper out, like the header links (PRAC-111). Opening `route=common/home` directly is safe.
  An account route opened *with* the session's `customer_token` keeps the shopper signed in. The returns
  list (`account/returns&customer_token=...`) can only be reached this way: no link with the token
  leads to it (verified 2026-12-21; `Pages/returnsPage.cs`).
- **Login form.** The login and forgotten-password e-mail inputs are plain text fields, not
  `type=email`, so the browser does not validate them.
- **Checkout (verified 2026-12-16).** One page with Guest/Register radios, address sections that each
  save with their own Continue button, a flat-rate shipping and a cash-on-delivery payment choice,
  then Confirm Order. The confirmation reads "Your order has been placed!". The `@E2E` scenarios
  (`Features/e2e.feature`) place real orders on the demo store.

- **Filed bugs that block automation.** Each one makes its scenarios fail on purpose;
  see `BugReports/README.md` for the full list.
  - PRAC-94: category dropdown
  - PRAC-97: no filter sidebar
  - PRAC-105: tiles lack compare and wishlist buttons
  - PRAC-107: no header cart summary
  - PRAC-108 / PRAC-109: no Telephone or Password Confirm on registration
  - PRAC-110: raw `text_success`
  - PRAC-111 / PRAC-112: wishlist logout

## Definition of done for automating a story

1. Every scenario in the feature binds to exactly one step definition.
2. The build passes at the warning baseline.
3. When the user approves a run, every result is explained:
   - passed;
   - failed on a filed bug or a real finding (report it with `create-bug-report`);
   - skipped on an open question named in the message;
   - no broken results left unexplained (each is a test or environment problem to fix).
4. Allure report regenerated and reviewed.
5. `review-and-fix` run on the new C# files.
6. New verified locators, site facts or bugs recorded here or in the skill references, if they
   apply beyond one story.
