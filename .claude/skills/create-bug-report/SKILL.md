---
name: create-bug-report
description: Write bug reports in the team template (Bug ID, Title, Reporter, Date, Severity, Priority, Environment, Description, Steps to Reproduce, Expected/Actual Result, Attachments & Logs) for defects found by testing, reproduce them with screenshot/video/console/network evidence, and (on approval) log them as Bugs in the PRAC Jira project linked to the story and test cases. Use when asked to report, log, file, raise or write up a bug/defect, or turn failed test cases or test-run findings into bug reports.
---

# Create bug reports

One defect → one report in `templates/bug-report.md`'s exact shape, saved locally and (after a yes)
created as a Jira **Bug** with evidence attached. Report only what was observed and reproduced.

## Sources of findings

| Source | Where the facts are |
|---|---|
| `execute-test-cases` run | `TestRuns/<KEY>/<stamp>/report.md` (+ Reviewer notes), per-case screenshots/video/logs |
| SpecFlow failure | `.trx` message + `bin/Debug/net10.0/TestEvidence/<run>/<NNN>-<scenario>/failure.png`, `recording.avi` |
| user description | ask for URL, steps, expected vs actual if missing |

**Is it a product bug?** A wrong locator, a timing flake or a mistaken check is a test problem, not a
bug — fix the test instead. Confirm with the screenshot (Read it) before filing.

## Workflow

### 1. Check for duplicates

`jira_search(jql="project = PRAC AND issuetype = Bug AND statusCategory != Done ORDER BY created DESC", fields="summary,status", limit=50)`
— an existing bug for the same symptom gets a comment with new evidence, not a new issue.

### 2. Reproduce with fresh evidence

One case per bug in a runner plan (see `execute-test-cases/references/plan-format.md`), checks phrased
as the expected behaviour so the report shows expected vs actual; `(context)` checks for supporting facts.
Run headed (`"headless": false`) to match a real desktop:

```bash
dotnet build TestCaseRunner/TestCaseRunner.csproj
dotnet run --project TestCaseRunner --no-build -- run --plan TestRuns/<KEY>/<stamp>-bug-repro/plan.json --out TestRuns/<KEY>/<stamp>-bug-repro
```

Per bug you get step screenshots, `final.png`, `recording.avi`, `console.log`, `network.log`; the
report's Browser row gives version + viewport. Read the decisive screenshot. A bug that does not
reproduce is **not filed** — report it as not reproducible. `"includeHidden": true` on a target only
counts/reads hidden DOM (evidence), never acts.

### 3. Fill the template

`BugReports/<KEY>/BUG-NN-<slug>.md`, every section, nothing left as a placeholder:

- **Title** — `<Component/Feature>: <specific symptom>` (e.g. `Header search: category dropdown options are not visible when opened`). No "bug"/"issue"/"not working".
- **Date** — today. **Bug ID** — `Draft BUG-NN` until Jira assigns a key. **Reporter** — read back from Jira after creation (display name only).
- **Severity** (impact): Critical = crash, data loss, security, or core flow blocked with no workaround · High = core feature broken, workaround hard/partial · Medium = feature partly broken, easy workaround · Low = cosmetic/minor usability.
- **Priority** (urgency, P1–P4) — usually tracks severity, raised for highly visible flows; justify any mismatch in one line.
- **Environment** — OS (`Get-CimInstance Win32_OperatingSystem`), browser version + viewport from the run, display resolution/scaling, environment name + URL (a public live site is Production).
- **Steps** — numbered, each one user action, exact inputs, starting from the URL; the last step says what to observe.
- **Expected** — cite the source (`AC-02`, `TC-07`). **Actual** — exact text/values seen; technical findings (DOM state, element on top) as a short second bullet.
- **Logs** — summarise only relevant entries; unrelated noise (e.g. a 404 image on every page) is named once as "unrelated" so readers don't chase it.
- Note dependencies between bugs ("blocked by BUG-01") and any verified workaround; say when something is unverified.

### 4. Show, get a yes, then create in Jira

Show the reports (title, severity/priority, links) and wait for a clear yes; approval covers the listed
bugs only. Create **one first**, re-read it, then the rest.

```
jira_create_issue(project_key="PRAC", issue_type="Bug", summary="<Title>",
  description="<report body from **Date** down, Markdown - Bug ID/Title/Reporter are Jira's own fields>",
  additional_fields='{"labels":["severity-high","priority-p2","search"]}')
jira_update_issue(issue_key="<BUG>", attachments="<abs paths: screenshot(s),recording.avi,console.log,network.log>", return_fields="key")
jira_create_issue_link(link_type="Relates", inward_issue_key="<BUG>", outward_issue_key="<story / TC sub-task / related bug>")
jira_get_issue(issue_key="<BUG>", fields="summary,reporter,labels,issuelinks,attachment")
```

Attach copies renamed `BUG-NN-<what>.<ext>` (every runner case produces `final.png`/`recording.avi`,
which are indistinguishable in Jira) and refer to those names in the report.

PRAC facts: the Bug create screen has **no Priority or Severity field** — Jira silently sets Priority
to its default (Medium); the real severity/priority live in the description and as `severity-*` /
`priority-p*` labels. Reporter is the API-token account (display name "User"). A Bug cannot be parented to a Story (parents are Epics) — link
with `Relates` (symmetric, so direction doesn't matter). Backtick every `AC-`/`TC-` id (Jira auto-links
bare ones into dead links). Never transition, assign or delete unless asked. Access/auth as in the other
PRAC skills (`mcp__mcp-atlassian__jira_*`, token via `JIRA_API_TOKEN`).

### 5. Sync back

Put the Jira key in **Bug ID** and the reporter's display name in **Reporter** in each local file, and
add a `BugReports/<KEY>/README.md` index: `| Bug ID | Title | Severity | Priority | Status | Related |`.

## Output

Table of bugs → Jira key → severity/priority → links; reproduction run folder; anything not filed
(not reproducible, duplicate, test problem) and why; unrelated observations offered as separate bugs.
