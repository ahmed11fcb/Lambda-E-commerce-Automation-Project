# AI-assisted QA automation: LambdaTest e-commerce playground

[![CI](https://github.com/ahmed11fcb/Lambda-E-commerce-Automation-Project/actions/workflows/ci.yml/badge.svg)](https://github.com/ahmed11fcb/Lambda-E-commerce-Automation-Project/actions/workflows/ci.yml)

An end-to-end QA project for a public e-commerce demo store
([ecommerce-playground.lambdatest.io](https://ecommerce-playground.lambdatest.io/)). It goes from
user stories in Jira to an automated regression suite, with evidence, bug reports and an Allure
report.

The work was done with **Claude Code** as an AI pair-tester. The project defines a set of
**skills** (one per QA step), **review subagents**, a **Jira MCP server** and a shared
[`CLAUDE.md`](CLAUDE.md), so every story is handled the same way. Every write to Jira and every
run against the live site was approved by a person first.

| | |
|---|---|
| User stories covered | 20: 11 in Jira (search, filtering, sorting, product options, reviews, compare, cart, checkout, registration, login, wishlist), 5 drafted for Orders & Returns and 4 for Specials ([`Backlog/`](Backlog/)) |
| Manual test cases designed | 369, plus 3 end-to-end shopper journeys |
| Automated scenarios (SpecFlow, incl. outline examples) | 320, across 16 stories and the 3 journeys |
| Defects found and written up | 30: 19 filed in Jira, 11 drafted and waiting to be filed |
| Last full run (2026-12-22) | 150 passed · 122 failed · 48 skipped · **0 broken** |

The failures are defects in the site, not in the tests: each one traces to a bug report in
[`BugReports/`](BugReports/). Every skipped scenario waits on an open question for the product
team. A broken result would mean a test problem, and there are none (see
[Reading the results](#reading-the-results)). The 4 Specials stories have test cases but are
not automated yet.

---

## The workflow

A story goes through the same steps every time. Each step is a Claude Code skill, and the output
of one step is the input of the next.

```mermaid
flowchart LR
    A[Explore site] -->|explore-website-to-jira| B[Jira epics + stories]
    B -->|jira-test-cases| C[TestCases/*.md]
    C -.->|test-case-reviewer + story-coverage-reviewer| C
    C -->|jira-publish-test-cases| D[Jira sub-tasks]
    C -->|execute-test-cases| E[TestRuns/ evidence]
    E -->|create-bug-report| F[BugReports/ + Jira bugs]
    F -.->|bug-report-reviewer| F
    C -->|create-feature-files| G[.feature files]
    G -->|automate-test-cases| H[Steps + page objects]
    H --> I[dotnet test]
    I --> J[Allure report]
    H -->|review-and-fix| H
```

| # | Step | Skill | Output |
|---|---|---|---|
| 0 | Explore the site like a tester and draft a backlog | `explore-website-to-jira` | Jira epics and stories |
| 1 | Read a story and design test cases | `jira-test-cases` | `TestCases/<KEY>-test-cases.md` |
| 2 | Publish the reviewed cases | `jira-publish-test-cases` | Jira sub-tasks linked to the story |
| 3 | Execute the cases in a real browser | `execute-test-cases` | `TestRuns/<KEY>/<stamp>/` (screenshot per step, recording per case, report) |
| 4 | Write up every real failure | `create-bug-report` | `BugReports/<KEY>/BUG-NN-*.md`, then Jira bugs |
| 5 | Turn the cases into Gherkin | `create-feature-files` | `SpecFlowSeleniumTests/Features/<area>.feature` |
| 6 | Implement step definitions and page objects | `automate-test-cases` | `StepDefinitions/`, `Pages/` |
| 7 | Build, run, read the Allure report | (commands below) | `SpecFlowSeleniumTests/allure-report/` |
| 8 | Review the new C# code | `review-and-fix` | Formatting, naming and logic fixes |

Rules that apply to every step:

- **Never invent expected behaviour.** Where an acceptance criterion is ambiguous, it goes into the
  test-case file's *Open questions for the team* section. The matching scenario is skipped with the
  question in its message; it doesn't assert a guessed value.
- **The site changed during the project.** A redesign removed controls that several stories rely on.
  Instead of silently rewriting cases, each test-case file got a dated `## Revision` section, and
  removed controls were filed as bugs.
- **IDs stay in sync.** A scenario's tags (`@PRAC-30 @TC-03`) match the test-case file and its Jira
  sub-task.

---

## How AI was used

### Claude Code

[Claude Code](https://docs.anthropic.com/en/docs/claude-code) ran in the VS Code extension and did
the hands-on work:
- read Jira;
- designed test cases;
- drove a browser to find real locators;
- wrote the C# and Gherkin;
- ran the suite and explained the results.

A person reviewed each step and approved every outward-facing action.

### Skills (`.claude/skills/`)

A skill is a packaged set of instructions for one kind of task. Claude Code loads it when the task
matches. It turns "write some test cases" into a repeatable procedure with templates, conventions
and guardrails. This project has eight:

| Skill | What it does | Notable guardrails |
|---|---|---|
| `explore-website-to-jira` | Explores the site like a manual tester and drafts one epic per feature area and one story per capability, in As a / I want / So that + Given/When/Then form | Shows the full plan and waits for a clear yes before creating anything |
| `jira-test-cases` | Reads a story and designs test cases (ID, summary, preconditions, steps, expected result) with AC traceability | Design only; ambiguous ACs become open questions |
| `jira-publish-test-cases` | Publishes reviewed cases as Jira sub-tasks and writes the keys back into the Markdown file | Reconciles with Jira first; no duplicates; needs approval |
| `execute-test-cases` | Builds a JSON plan from the cases, runs it in Chrome with `TestCaseRunner`, and saves a screenshot per step and a recording per case | Locators must be confirmed on the live page, never guessed; every non-pass is reviewed |
| `create-bug-report` | Reproduces a failure with fresh evidence and writes it in the team template (severity, priority, environment, steps, expected/actual) | Checks for duplicates; Jira bug only after approval |
| `create-feature-files` | Writes SpecFlow Gherkin from the reviewed cases | Reuses existing step text character for character; no `Background`; one `When` per scenario |
| `automate-test-cases` | Writes the `[Binding]` classes and page-object methods a feature needs | Never invents a locator; no near-duplicate step bindings |
| `review-and-fix` | Reviews C# for formatting, naming and logic issues (missing waits, weak assertions), then fixes them | Verifies the build and the warning baseline afterwards |

Each skill has its own `references/` or `templates/` folder (test-design guidance, Gherkin
conventions, framework architecture, bug template).

### Subagents (`.claude/agents/`)

Subagents are separate Claude instances with their own context and a restricted tool set.

- **Review subagents:**
  - **`test-case-reviewer`** checks a `TestCases/*.md` file against the `jira-test-cases` skill,
    its test-design reference and `CLAUDE.md`.
  - **`story-coverage-reviewer`** audits one story's coverage. It reads the acceptance criteria
    from Jira (read-only) and returns a matrix of which cases cover each AC: positive, negative,
    edge and boundary, and which are automated. It also checks non-functional aspects where the
    story makes them relevant (security, usability, accessibility, compatibility, performance),
    and lists the highest-risk missing cases with test data.
  - **`bug-report-reviewer`** checks bug reports against the template. It confirms that every
    cited evidence file and TC id exists.

  All three are **read-only**: they get `Read`, `Grep` and `Glob`, and the coverage reviewer also
  gets two Jira *read* tools. They return a verdict with "Must fix" and
  "Nice to have" findings, each citing the rule it breaks; fixing is a separate step. Several run in
  parallel when reviewing many files.
- **General-purpose subagents** were spawned for independent work in parallel. Examples: running the
  cases of different stories at the same time, and updating feature files and bindings for several
  areas at once.

### MCP: Jira integration

Jira access goes through the open-source
[`mcp-atlassian`](https://github.com/sooperset/mcp-atlassian) Model Context Protocol server,
configured in [`.mcp.json`](.mcp.json). With it, Claude Code reads stories and creates or updates
issues, sub-tasks and links. The Jira address and credentials come from environment variables (`JIRA_URL`,
`JIRA_USERNAME`, `JIRA_API_TOKEN`); none are stored in the repo.

### Project memory: `CLAUDE.md`

[`CLAUDE.md`](CLAUDE.md) is loaded into every Claude Code session. It is the single source of
conventions:
- the repository map and the story workflow;
- Jira and test-data rules;
- suite architecture;
- naming, locator and waiting rules for page objects;
- verified facts about the live site;
- a definition of done.

It keeps work from different sessions and subagents consistent.

### Hooks and evals

A `Stop` hook in [`.claude/settings.json`](.claude/settings.json) runs
[`evals/skill_token_eval.py`](evals/skill_token_eval.py) after each Claude Code turn. The script
reads the session transcripts and attributes token usage and cost to each skill and user story. It
writes a ledger and checks it against per-skill budgets in
[`evals/token_budgets.json`](evals/token_budgets.json). This shows what each step of the workflow
costs and which skills need tightening.

### Human in the loop

| Action | Policy |
|---|---|
| Any Jira create, update, link or comment | Explicit approval; approval covers only the items named |
| Running the suite against the live site | Asked for every time |
| Test data | Made-up only (`@example.com` addresses, generated names) |
| Open questions | Recorded for the team, never answered by the AI |

---

## Tech stack

| Area | Tools |
|---|---|
| Language / runtime | C#, .NET 10 |
| BDD | SpecFlow 3.9.74 (Gherkin) |
| Test runner | NUnit 4.3.2 |
| Browser automation | Selenium WebDriver 4.49, Chrome |
| Reporting | Allure (Allure.SpecFlow 2.15.0, allure-commandline 2.46.2) |
| Evidence | Screenshots and MJPEG `.avi` screen recordings per scenario (Chrome DevTools screencast) |
| Test management | Jira Cloud (stories, test-case sub-tasks, bugs) |
| CI | GitHub Actions: build and warning check on every push; headless runs on demand |
| AI | Claude Code: skills, subagents, MCP, hooks |

---

## Repository layout

```
CLAUDE.md                     Conventions loaded into every Claude Code session
.github/workflows/ci.yml      Build on every push; headless test run started by hand
.claude/
  skills/<name>/SKILL.md      One skill per workflow step (+ references/, templates/)
  agents/*.md                 Read-only review subagents
  settings.json               Stop hook that runs the token eval
.mcp.json                     Jira MCP server (URL and credentials from env vars)
TestCases/<KEY>-test-cases.md Reviewed manual test cases per story
TestRuns/<KEY>/<stamp>/       Manual-run evidence: plan.json, screenshots, report.md
BugReports/<KEY>/BUG-NN-*.md  Bug reports; BugReports/README.md maps them to Jira
TestCaseRunner/               Console tool: runs a JSON test plan in Chrome, or inspects a page for locators
SpecFlowSeleniumTests/        The automated suite
  Features/                   <area>.feature (Gherkin)
  StepDefinitions/            <area>Steps.cs ([Binding] classes)
  Pages/                      Page objects (BasePage + one class per page)
  Hooks/                      Driver lifecycle, evidence capture, Allure report generation
  Drivers/                    WebDriver factory (Chrome / Firefox)
  Utilites/                   Config, screen recorder, BlockedByBugException
  testingEnv.json             Browser, URL, evidence and report switches
evals/                        Token-usage eval for the skills
```

---

## Running the suite

**Prerequisites:**
- .NET 10 SDK
- Google Chrome
- Node 20+ and Java 17+ (only for the Allure report)

```bash
cd SpecFlowSeleniumTests
dotnet build SpecFlowSeleniumTests.csproj
dotnet test --filter "TestCategory=PRAC-30"                        # one story
dotnet test --filter "TestCategory=PRAC-30&TestCategory=TC-03"     # one case
dotnet test                                                         # everything (~45 min)
```

The tests run against the live public site, so results can change when the site changes.

**Configuration** is in [`SpecFlowSeleniumTests/testingEnv.json`](SpecFlowSeleniumTests/testingEnv.json):
browser, base URL, headless mode, when to keep screenshots and recordings
(`Always | OnFailure | Never`), and whether to generate the Allure report. An environment variable
named `TestSettings__<Name>` overrides any of them, for example `TestSettings__Headless=true`.

**CI:** [`.github/workflows/ci.yml`](.github/workflows/ci.yml) builds the suite on every push and
pull request, and fails if the build has more warnings than the baseline. To run scenarios, start
the workflow from the Actions tab with a `dotnet test` filter (default `TestCategory=PRAC-29`; empty
runs everything). It runs headless Chrome on Ubuntu, writes the pass/fail/skip/broken counts to the
run summary, and uploads the Allure report as an artifact. Failed scenarios don't fail the job,
because they are site defects. A broken result does, because it means the test needs fixing.

**Allure report:** it is generated automatically when a run ends, into
`SpecFlowSeleniumTests/allure-report/`. Opening `index.html` from disk shows a blank page, so serve
it instead:

```bash
npx allure-commandline@2.46.2 open SpecFlowSeleniumTests/allure-report
```

Each scenario's screenshot and screen recording are attached to its result. `@PRAC-n` tags become
issue links, and scenarios are grouped by story.

**Using the AI workflow:** open the repo in Claude Code. Set `JIRA_URL`, `JIRA_USERNAME` and
`JIRA_API_TOKEN` for your own Jira instance. Then replace the `your-domain.atlassian.net`
placeholder in `CLAUDE.md` and `allureConfig.json` so issue links point to it. Then
ask for a step, for example "design test cases for PRAC-30". The matching skill loads on its own.

---

## Reading the results

The Allure statuses are mapped so that each colour has one meaning:

| Status | Meaning | How the code produces it |
|---|---|---|
| **passed** | The site meets the acceptance criteria | — |
| **failed** | The site is wrong: an assertion failed, or a filed bug removed a control the story needs | NUnit assertion, or `BlockedByBugException` with the bug key in the message (listed under `failExceptions` in `allureConfig.json`) |
| **skipped** | An open question the product team hasn't answered | `Assert.Ignore("Open question N: ...")`, re-statused by `Hooks/allureReportHooks.cs` |
| **broken** | A test or environment problem: locator, timing, unbound step | Any other exception |

So **broken always means the test needs attention**, and failed means the product does.

### Defects found

Some of the defects behind the failures (full list with severity and priority in
[`BugReports/README.md`](BugReports/README.md)):

- **Registration and account:**
  - The registration form lacks the Telephone and Password Confirm fields the story requires.
  - Opening the wishlist from the header logs a signed-in shopper out.
  - A password reset shows the raw language key `text_success`.
- **Product pages:**
  - Choosing a different size doesn't update the price.
  - An out-of-stock product can still be added to the cart.
  - The quantity field accepts letters.
- **Cart:**
  - The line total undercounts for quantities above 1.
  - The header cart summary always shows 0.
- **Listings and search:**
  - Category pages lost their filter sidebar.
  - Product tiles lost their compare and wishlist buttons.
  - The search category dropdown's options are hidden.

Jira links in this repo use the placeholder `your-domain.atlassian.net` in place of the private Jira
instance used during the project. The Markdown reports contain the full details.

---

## What isn't in the repository

To keep the repo small and free of machine-specific data, `.gitignore` excludes:
- build output;
- the generated Allure report and `.trx` files;
- SpecFlow's generated `*.feature.cs` (rebuilt on every build);
- screen recordings (about 1.2 GB; the recordings behind each bug are attached to its Jira issue);
- raw console logs;
- the token-usage ledgers built from local session transcripts.

Screenshots, plans and run reports are kept as evidence.
