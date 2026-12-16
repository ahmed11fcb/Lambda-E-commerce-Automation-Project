---
name: automate-test-cases
description: Implement the step definitions and page objects a SpecFlow .feature file needs in this Selenium C# suite — read the Gherkin in SpecFlowSeleniumTests/Features, write the [Binding] classes and page-object methods that make its scenarios run. Use when asked to automate test cases/scenarios, write step definitions, bind unbound steps, add page-object methods, or make a feature file run. The .feature file itself is written by create-feature-files.
---

# Implement the bindings a feature file needs

Input: a `.feature` file. Output: step definitions in `StepDefinitions/` and the page-object
methods they call in `Pages/`.

**Never write or reword Gherkin here** (that is `create-feature-files`). If a scenario is
wrong, say so and stop.

Read `references/framework-architecture.md` first — suite layout, `Hooks`, `BasePage`, naming,
build baseline. Rules that most often change what you write:

- **Every scenario already starts on the home page** (`[BeforeScenario]`). A `Given` confirms
  where we are; it never navigates.
- **`EnterTextInElement` does not clear the field** — typing twice appends. Use a clearing method.
- **Binding errors surface only at run time.** Unbound steps ("No matching step definition") and
  `AmbiguousStepDefinitionException` both pass `dotnet build`.

## Workflow

### 1. Inventory steps vs existing bindings

List every distinct step line in the feature, then the existing bindings:

```bash
grep -rn "\[Given\|\[When\|\[Then" SpecFlowSeleniumTests/StepDefinitions/
```

| Feature step vs binding | Action |
|---|---|
| exact text match | nothing — already runs |
| no match | implement it |
| *near* match (same meaning, different wording) | **stop and report** — a second binding throws `AmbiguousStepDefinitionException`; the fix is to reuse the existing text in the feature (`create-feature-files`' job) |

### 2. Write step definitions

Extend the existing `[Binding]` class for that page (`homePageSteps.cs` for search); no second
class for the same page. Use `templates/steps.template`; conventions are in the architecture
reference. Fixed data → `private const _name`; `Scenario Outline` placeholder → step parameter.

Scenarios the test-case file lists under *Open questions* get a real binding but no invented
assertion:

```csharp
// TODO(PRAC-1 Open question 1): an empty search shows "no product matches" instead of a
// prompt to enter criteria - confirm intended behavior with the team.
Assert.Ignore("Open question 1: an empty search shows \"no product matches\", not a prompt.");
```

(`Assert.Ignore` is reported as skipped in Allure. Don't use `Assert.Inconclusive`, which Allure
reports as broken.)

A control that a filed bug removed throws `BlockedByBugException` with the bug key in the message.
Allure reports it as failed through `failExceptions` in `allureConfig.json`.

### 3. Add page-object methods

Extend `HomePage` / `SearchResultsPage` / `BasePage` (`templates/page.template`). Actions return
`void`, queries return what the assertion needs, anything after a page transition uses
`wait.Until(...)`. Unknown locator → `TODO(<JIRA-KEY>)` placeholder, never an invented selector;
list every one in the summary.

### 4. Build

```bash
dotnet build SpecFlowSeleniumTests/SpecFlowSeleniumTests.csproj
```

Catches C# and Gherkin syntax errors and regenerates `Features/*.feature.cs` (never hand-edit).
It verifies **no** binding — a green build only proves it compiles.

### 5. Run (only with the user's OK — drives real Chrome against the live site)

```bash
dotnet test --filter "TestCategory=PRAC-1"
```

| Failure | Meaning |
|---|---|
| "No matching step definition" | a step is not bound |
| `AmbiguousStepDefinitionException` | your binding collides with an existing one |
| assertion failure / `BlockedByBugException` (Allure: failed) | site disagrees with the AC — a finding to report, not to make green |
| `IgnoreException` (Allure: skipped) | an open question, parked on purpose |
| `NoSuchElementException` (Allure: broken) | wrong locator or the page changed |

Each scenario's screenshot and recording are attached to its result (`.trx`, Test Explorer) and kept
under `bin/Debug/net10.0/TestEvidence/` — Read the `failure.png` before diagnosing a failure.

## Output

- Feature implemented; steps already bound vs newly written
- Near-duplicate steps you did **not** bind, and what should change instead
- Files created/modified (clickable paths)
- Everything parked at `Assert.Ignore` (and why) and every `TODO` left
- Build result; test results by failure kind if run — state plainly whether scenarios were run
  (a green build is not a passing test)
