---
name: jira-publish-test-cases
description: Publish already-reviewed test cases to the PRAC Jira project as sub-tasks linked to their user story, keeping the local TestCases/*.md file and Jira in sync. Use when asked to add/push/upload/create test cases in Jira, link test cases to a story, create sub-tasks for test cases, sync the test-case file with Jira, or comment the test-case table onto a ticket. Requires an existing reviewed test-case file — it never designs cases; the jira-test-cases skill does that.
---

# Publish test cases to Jira

Creates the cases the user **already reviewed** in `TestCases/<KEY>-test-cases.md` as sub-tasks
under their story. Write-only: no reading stories, designing cases or inventing coverage. No
reviewed file (or no cases in it) → stop and point to `jira-test-cases`.

## Guardrails (Jira writes are visible to the whole team)

1. **Confirm before the first write, every session** — target story, counts to create/update, exact
   summary lines. Approval doesn't carry across stories; approving the local file ≠ approving Jira.
2. **Never delete** (`jira_delete_issue` is out of scope). Sub-tasks missing from the file are
   reported, not removed.
3. **Create/update one first**, show its key and rendered description, then do the rest.
4. **The file is the source of truth** — never paraphrase or "improve" a case. If one looks wrong,
   say so and stop.

## Jira access

Site `https://your-domain.atlassian.net`, project `PRAC`, board `67`. Use the
`mcp__mcp-atlassian__jira_*` tools (`.mcp.json`) — never curl/raw REST; the server authenticates from
the `JIRA_USERNAME` / `JIRA_API_TOKEN` Windows user env vars. Unauthorized/forbidden → token expired:
user mints a new one at id.atlassian.com, `setx JIRA_API_TOKEN "..."` (User scope), restarts the
session. Never ask them to paste it in chat.

Calls, field shapes, project capabilities and traps: `references/jira-write-api.md`.

## Linking model

PRAC has no Test issue type and no "Tests" link type (details in the reference):

| Want | Do |
|---|---|
| default | **Sub-task** with `parent` = story. Parentage *is* the link — no `jira_create_issue_link`. |
| design recorded only | **One comment** on the story with the whole table |
| case outlives/spans stories (only if asked) | **Task** + `Relates` link to each story |

Never both sub-tasks and a comment for the same cases — pick one, say which.

## Workflow

### 1. Load the cases

Per case parse: `TC-NN`, Feature, Summary, Preconditions, numbered Steps, Expected Result, plus
priority/type/AC from Traceability. Carry the **Open questions** section forward: a blocked/undefined
case is published with that caveat in its description.

### 2. Reconcile with Jira

`jira_get_issue(issue_key="PRAC-1", fields="summary,subtasks")` — match by the **`TC-NN` summary
prefix** (why summaries are always `TC-01: <summary>`).

| Situation | Action |
|---|---|
| file case, no sub-task | create |
| matched, content differs | update |
| matched, identical | skip, count unchanged |
| sub-task with no file case | **report, change nothing** (renumbered or dropped?) |

Renumbering trap: if file `TC-04` ≠ Jira `TC-04`, matching by id rewrites the wrong issue. If a
matched pair's summaries differ by more than wording, show both and ask. PRAC-1 already has
`PRAC-5`–`PRAC-8` (TC-01…TC-04) — expect updates for those.

### 3. Show the plan, wait for a clear yes

| TC | Action | Existing key | Summary to set |
|---|---|---|---|
| TC-01 | update | PRAC-5 | `TC-01: Search by keyword returns matching products` |
| TC-05 | create | — | `TC-05: Empty results page offers the option to search in subcategories` |

Plus the orphan count and anything needing a decision.

### 4. Write

One first, show it, then the rest. Description, same stacked shape as the file:

```markdown
**Feature:** Product Search
**Priority:** P1 · **Type:** Happy path · **Covers:** `AC-01`

**Preconditions:** User is on the store home page and the header search bar is visible

**Steps:**

1. Enter "iMac" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The search results page opens
2. Every product tile shown has "iMac" in its name

---
Source of truth: `TestCases/PRAC-1-test-cases.md` (TC-01)
```

Add `Automated in SpecFlowSeleniumTests/Features/search.feature` + scenario name only if that
scenario exists in the repo — never claim coverage that isn't there.

### 5. Write the keys back (don't skip — it keeps both sides in sync)

In the local file add a `Jira` row to each case's field table and a `| TC | Jira |` column to the
index, so the next run reconciles instead of duplicating.

## Output

Table `TC` → Jira key → action (created / updated / unchanged); orphaned sub-tasks left alone;
whether the local file got the keys; any case not published and why. Offer `execute-test-cases`
to run the cases and attach evidence to these sub-tasks.
