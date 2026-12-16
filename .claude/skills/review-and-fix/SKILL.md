---
name: review-and-fix
description: Review C# code in this SpecFlow + Selenium suite for formatting (extra spaces, blank lines, indentation), naming conventions (camelCase vs PascalCase, misspelt identifiers, file/class naming) and logic issues (discarded return values, unreachable matches, weak assertions, missing waits) — then apply the fixes. Use when asked to review, clean up, tidy, reformat, lint, check naming or style, or fix code quality in Pages/, StepDefinitions/, Hooks/, Drivers/ or Utilites/.
---

# Review and fix

Review the suite's C# against its own conventions, then **apply** fixes. Two passes — find
everything, then change things; never interleave (that's how a rename gets half-applied).

Read `references/conventions-checklist.md` first: rules, rename-safety matrix, examples.

## Scope

What the user named; otherwise `SpecFlowSeleniumTests/` `Pages/ StepDefinitions/ Hooks/ Drivers/ Utilites/`.
Never `Features/*.feature.cs` (generated), `bin/`, `obj/`. `screenRecorder.cs` / `mjpegAviWriter.cs`
are also compiled into `TestCaseRunner/` — a rename there must build both projects. **Read each file in full** — discarded
returns and missing `break`s are invisible in grep excerpts. Don't expand scope: mention serious
issues outside it, don't fix them.

## Pass 1 — find

Work the checklist in order (logic → naming → formatting → dead code); record file, line, problem.
Bucket each finding:

| Bucket | Examples | Handling |
|---|---|---|
| **Safe** | spacing, blank lines, unused `using`/local, private-member rename | fix directly |
| **Behaviour-changing** | discarded return value, missing `break`, added wait, throw instead of return null | **report first, fix only on a yes** |
| **Structural** | public API rename, file/folder rename, access-modifier change, singleton rework | **propose only** |

Why: a behaviour fix can flip a passing test. Making `SelectSpecificCategory` actually click its
option means the filter starts working, and a scenario that passed on an unfiltered page may fail —
good, but the user shouldn't meet it in an unexpected diff.

## Pass 2 — report, then fix

Show findings first:

| # | File:line | Category | Issue | Bucket |
|---|---|---|---|---|
| 1 | `homePage.cs:41` | Logic | `SelectSpecificCategory` discards the element it finds — never clicked | Behaviour |
| 2 | `basePage.cs:19` | Naming | parameter `Locator` should be `locator` | Safe |

Apply all **Safe** fixes; for **Behaviour** ones give a one-line risk each and apply only approved
ones; list **Structural** ones as recommendations. While fixing:

- Step text lives in the `.feature` line and the attribute string — change both together or it
  unbinds. Renaming only the C# method is always safe.
- Renaming a public page method: grep and update every caller in the same pass.
- Minimal fixes — no whole-file reformat, no restructuring beyond the ask.
- Never "improve" wording of test data, assertions or step text — that's content.

## Verify

```bash
dotnet build SpecFlowSeleniumTests/SpecFlowSeleniumTests.csproj
```

Always build after editing; if it was already failing before you started, say so.

Baseline (2026-12-09), full build: **16 warnings**, all nullable (`CS8618`, `CS8600`, `CS8603`), pre-existing. `checkoutPage.cs` `CS8600` is worth a look
(same null-returning loop pattern `homePage.cs` had); `webdriverfactory.cs` `CS8603` is the
unknown-browser path.
Compare counts **before vs after your change** — an incremental build that skips compilation shows
0 warnings, so the count swings 0 ↔ 16 regardless of your edit.

The build doesn't validate SpecFlow bindings; if you touched anything an attribute string depends
on, say the build proves nothing there. Run scenarios only if asked (real Chrome, live site).

## Output

- Files reviewed, and anything deliberately skipped
- Findings by bucket with file:line
- What you changed vs left for the user
- Build result and warning count before/after
- Out-of-scope findings, unfixed
