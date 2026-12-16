# Review checklist for this SpecFlow + Selenium suite

Ordered by damage, not ease of spotting — work top down. Examples are patterns seen in this suite,
**not a to-do list**; some may be fixed already. Verify against the current file.

## 1. Logic — wrong behaviour

The only category that can make a green suite meaningless. Read method bodies, not names.

- **Discarded return values** — highest-value thing to look for:
  ```csharp
  public void SelectSpecificCategory(string categoriesOption)
  {
      driver.FindElement(AllCategoriesButton).Click();
      GetSpecificOptionFromAllCategoriesDropDown(categoriesOption);  // result never clicked
  }
  ```
  The option is found, nothing selects it, and a weak assertion still passes.
- **Loops that keep scanning after a match** — `foreach` assigning `target` without `break` returns
  the *last* match, and `null` when none matches → `NullReferenceException` at the caller's `.Click()`.
- **Assertions that cannot fail** — `Assert.That(header, Does.Contain(searchTerm))` when the header
  echoes the search term proves nothing about results. Flag; don't tighten silently (it may start
  failing for real).
- **Swallowed failures** — `Console.WriteLine("this is not browser"); return null;` surfaces later as
  an unrelated `NullReferenceException`. Prefer throwing where the problem is known.
- **Missing waits** — bare `FindElement` right after a click/navigation where the file otherwise uses
  `wait.Until(...)`. Causes flakiness, so it survives review easily.

## 2. Naming

| Thing | Rule | Seen |
|---|---|---|
| Files | camelCase | `homePage.cs`, `searchResultsPage.cs` |
| Feature files | lowercase | `search.feature` |
| Classes | PascalCase, deliberately not matching file casing | `homePage.cs` → `HomePage` |
| Page / step classes | end in `Page` / `Steps` | `SearchResultsPage`, `HomePageSteps` |
| Methods | PascalCase | `GetSearchHeaderText()` |
| Parameters | camelCase | `EnterTextInElement(By Locator, ...)` — `Locator` is wrong |
| Locator fields | `private readonly By`, PascalCase | `SearchField` |
| Test-data consts | `private const`, `_` prefix | `_searchText` |
| Public properties | PascalCase | `environmentSetting` → should be `EnvironmentSetting` |
| Fields | camelCase | |

Misspelt identifiers count: `SeachHeader`, `WebDriveFactory`, `enviromentSetting`, `Utilites`.

Rename safety (matters more than the rule):

| Identifier | Rename? |
|---|---|
| `private` field, local, or `private` method | **safe** |
| public page-object method | only with every caller updated in the same edit |
| step-definition *method* name | safe — SpecFlow binds on the attribute text |
| Gherkin **step text** | **never casually** — attribute string and `.feature` line change together |
| file or folder name | **propose only** — touches csproj, loses history; `Utilites`, `enviromentSetting.cs` stay unless asked |

## 3. Formatting

- Missing space after a comma: `new WebDriverWait(this.driver,TimeSpan.FromSeconds(10))`
- Accessor spacing: `{get;}` → `{ get; }`
- Trailing whitespace; >1 consecutive blank line; blank line right after `{` or before `}`
- Empty constructor bodies: this suite writes them out with a blank line — leave them
- Indentation: 4 spaces in C#; Gherkin 2 for scenarios, 4 for steps
- Needless spaces in CSS selectors: `"ul[class *= 'horizontal']"` — legal but inconsistent

## 4. Dead and redundant code

- Unused `using` (`using System.Configuration;` where `Microsoft.Extensions.Configuration` is used)
- Assigned-but-unused locals: `var chromeOptions = new ChromeOptions();` then `return new ChromeDriver();`
- Public method duplicating a public property (`GetSettings()` returning `environmentSetting`) —
  removal is an API change: propose
- Commented-out code

## 5. Flag, don't silently change

- **Non-thread-safe singleton** (`ConfigManager.GetInstance()`, unguarded null check) — harmless while
  tests run serially, not urgent.
- **`public static IWebDriver driver`** on `Hooks` — whole suite depends on it; `Nullable` warns.
  Changing it is a refactor.
- **Serial execution is load-bearing** — `[BeforeScenario]` overwrites the static driver; never
  suggest parallelisation as a cleanup.
- **Public fields on `BasePage`** (`driver`, `wait`) — subclasses use them; `protected` is a judgement call.

## Never touch

`Features/*.feature.cs` (regenerated each build), `bin/`, `obj/`, and a `.feature`/binding text
pair unless changing both together.
