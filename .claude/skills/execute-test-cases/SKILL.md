---
name: execute-test-cases
description: Execute the reviewed manual test cases in TestCases/<KEY>-test-cases.md against a given website URL in a real browser, capturing a screenshot after every step and a screen recording per case, then report Passed/Failed per case and (on approval) attach the evidence to the cases' Jira sub-tasks. Use when asked to execute, run or perform test cases on a site, do a test run/execution, collect test evidence, or attach screenshots/recordings to test cases. Not for the SpecFlow suite (dotnet test) and never designs cases — jira-test-cases does that.
---

# Execute test cases on a website

Turns each reviewed case into a JSON plan, runs it with `TestCaseRunner/` (Selenium, fresh browser
per case), and produces evidence: `step-NN.png` after every step, `final.png`, `recording.avi`
(MJPEG, plays in VLC/Films & TV), `console.log` / `network.log` (console errors, HTTP >= 400),
`results.json`, `report.md` (Browser row includes version + viewport).

**Input is required:** `TestCases/<KEY>-test-cases.md` and a site URL. No file → stop, point to
`jira-test-cases`. No URL → ask (suggest the `Url` in `SpecFlowSeleniumTests/testingEnv.json`).
The case file is the source of truth: never reword a step or soften an Expected Result to get a
pass. Never edit the case file.

## Workflow

### 1. Load the cases

Read the file: each case's ID, Jira key, Preconditions, Steps, Expected Result, plus the **Test
data** table and **Open questions**. Run all cases unless the user named some. A case needing what
the runner can't do (real payment, email inbox, CAPTCHA, admin console) → `manualOnly` with the reason.

### 2. Find real locators — never guess

1. Reuse locators from `SpecFlowSeleniumTests/Pages/*.cs` (grep the element name) when the page matches.
2. Otherwise inspect the live page (keep output small with `--scope`/`--find`):
   ```bash
   dotnet build TestCaseRunner/TestCaseRunner.csproj
   dotnet run --project TestCaseRunner --no-build -- inspect --url <url> --scope header --find search --headless
   # page a case ends on (replays its steps first):
   dotnet run --project TestCaseRunner --no-build -- inspect --plan <plan.json> --case TC-01 --scope "#content" --headless
   ```
   Add `--shot <png>` and Read the image when the listing alone is ambiguous.

### 3. Write the plan

`TestRuns/<KEY>/<yyyyMMdd-HHmmss>/plan.json` — schema, actions, checks and an example in
`references/plan-format.md`. Rules:
- One plan step per case step, `text` copied verbatim; Preconditions become a first step
  `"Precondition: <text>"` (no step at all if the start page already satisfies it).
- Every numbered Expected Result gets ≥1 check, with `expected` quoting that line. Don't add checks
  the case doesn't ask for.
- Expected Result not machine-checkable (layout, image, colour) → no check; judge it from the
  screenshots in step 5.
- Default `headless: true`; `false` if the user wants to watch.

### 4. Run

```bash
dotnet run --project TestCaseRunner --no-build -- run --plan TestRuns/<KEY>/<stamp>/plan.json --out TestRuns/<KEY>/<stamp>
```

Prints one line per case. Re-run one case into the same folder with `--case TC-03`: it replaces only that case in
`results.json`/`report.md` and keeps the `## Reviewer notes` section.

### 5. Review every non-pass

| Verdict | Meaning | Do |
|---|---|---|
| **Error** | a step couldn't be performed | Read the step screenshot. Wrong locator/plan → inspect, fix the plan, re-run that case (max 2 tries). Element really missing on the site → keep Error and report it as a finding. |
| **Failed** | performed, a check failed | Read `final.png`; confirm the check was right. A real mismatch is a **finding** — never change `value` to make it pass. A check you wrote wrong → fix and re-run, say so. |
| **NotRun** | `manualOnly` | list with the reason |

For visual Expected Results, Read the screenshot and state your judgement. Append a
`## Reviewer notes` section to `report.md`: overridden/visual verdicts with reasons, findings,
plan fixes made, cases under *Open questions* (a failure there may be expected behaviour, not a defect).

### 6. Attach evidence to Jira (only after a clear yes)

Show first: which sub-tasks get which files and the comment text. Approval covers this run only.
Per case with a Jira key, using `mcp__mcp-atlassian__jira_update_issue`:

```
jira_update_issue(issue_key="PRAC-5",
  attachments="<abs>/TC-01/final.png,<abs>/TC-01/recording.avi",
  comment="**Execution** 2026-12-08 · Chrome 158 · https://ecommerce-playground.lambdatest.io/\n**Result:** ✅ Passed (3/3 checks) — `TC-01`\nEvidence attached: final.png, recording.avi",
  return_fields="key")
```

- Absolute paths (the MCP server reads them locally). Failed/Error → also attach the step screenshot
  where it went wrong and quote the failing check's expected vs actual.
- Backtick every `TC-`/`AC-` id (Jira auto-links bare ones). Never transition status, delete, or
  create Bugs unless asked — offer a Bug for each real finding instead.
- Access: site `https://your-domain.atlassian.net`, project `PRAC`; auth comes from the
  `JIRA_USERNAME`/`JIRA_API_TOKEN` env vars. Unauthorized → user mints a token at id.atlassian.com,
  `setx JIRA_API_TOKEN "..."`, restarts the session. Upload rejected for size → attach screenshots only, say so.

## Output

- Run folder (clickable `report.md`), site, browser, counts per verdict
- Table: ID → verdict → key evidence → one-line reason for every non-pass
- Findings (real site vs Expected Result mismatches), plan fixes, visual judgements
- Jira: what was attached where, or that nothing was written
- Offer `create-bug-report` for each real finding (don't start it unprompted)
