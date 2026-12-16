# Jira MCP write recipes for project PRAC

Verified against `https://your-domain.atlassian.net` via `mcp-atlassian`. Read recipes:
`jira-test-cases/references/jira-api.md`.

## Project capabilities

| | |
|---|---|
| Issue types | Subtask, Epic, Story, Bug, Task (`jira_get_create_fields`) |
| Link types | `Blocks`, `Cloners`, `Duplicate`, `Relates` (`jira_get_link_types`) |
| Test-management app | **none** — no Xray/Zephyr, no Test issue type, no "Tests" link |

So a sub-task's `parent` is the only first-class case → story link.

## Create a sub-task

```
jira_create_issue(
  project_key="PRAC",
  issue_type="Subtask",
  summary="TC-01: Search by keyword returns matching products",
  description="**Feature:** Product Search\n...",
  additional_fields='{"parent":"PRAC-1"}')
```

- `"Subtask"`, not `"Sub-task"` (rejected). Parent goes inside `additional_fields`, not top-level.
- `description` is Markdown (server converts to ADF).
- Sub-tasks inherit nothing (priority, components, labels) — set explicitly if they matter, else
  priority defaults to Medium: `'{"parent":"PRAC-1","priority":{"name":"High"}}'`.
- Batch label: `'{"parent":"PRAC-1","labels":["test-case"]}'`.
- Summary: one line, `TC-NN: ` prefix, no longer than the story's own summary style.

## Update a sub-task

```
jira_update_issue(
  issue_key="PRAC-5",
  fields='{"summary":"TC-01: ...","description":"..."}',
  return_fields="key,summary")
```

Always pass `return_fields` — the default `*all` returns the whole issue (thousands of tokens).

## Comment the table onto the story

Lightest option, when the user only wants the design recorded:

```
jira_add_comment(issue_key="PRAC-1",
  body="### Test cases\n\n| ID | Summary | Priority |\n|---|---|---|\n| TC-01 | ... | P1 |")
```

## Link a Task case to a story (only if the user wants a Task)

```
jira_create_issue_link(link_type="Relates", inward_issue_key="PRAC-20", outward_issue_key="PRAC-1")
```

`Relates` is symmetric, so order doesn't matter. Never pass `comment` on a link — use a separate
`jira_add_comment`.

## Read existing sub-tasks

- On a story (key, summary, status — enough to reconcile): `jira_get_issue(issue_key="PRAC-1", fields="summary,subtasks")`
- One case's body: `jira_get_issue(issue_key="PRAC-5", fields="summary,description,parent,priority")`
- All in project: `jira_search(jql="project = PRAC AND issuetype = Subtask AND summary ~ 'TC-' ORDER BY key", fields="summary,parent,status", limit=50)`

## Known state (2026-09-11)

| Key | Summary |
|---|---|
| PRAC-5 | TC-01: Keyword search without a category returns matching results |
| PRAC-6 | TC-02: Search with category filters to keyword + category |
| PRAC-7 | TC-03: Search with a keyword matching no products shows the empty-results message |
| PRAC-8 | TC-04: Empty search submission prompts the user to enter search criteria |

PRAC-5's description has a dead `[AC-01](https://your-domain.atlassian.net/browse/AC-01)` link from
auto-linkification — fix it on the next update pass.

## Traps

- **Auto-linkification:** Jira turns any bare `XXX-00` token into an issue link even if no such issue
  exists. Wrap every AC/TC id in backticks: `` `AC-01` ``, `` `TC-01` ``.
- **Tables in descriptions** render, but a long Steps cell is unreadable — use numbered lines, like
  the local file.
