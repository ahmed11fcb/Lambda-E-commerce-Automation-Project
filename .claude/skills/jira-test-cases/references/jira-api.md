# Jira MCP read recipes for project PRAC

Verified against `https://your-domain.atlassian.net` via `mcp-atlassian` on 2026-09-10. Always pass
`fields=` — unfiltered responses cost thousands of tokens.

## Backlog

```
jira_get_board_issues(board_id="67", jql="sprint is EMPTY ORDER BY Rank", limit=50,
  fields="summary,issuetype,status,priority")
```

Last check: 4 stories — PRAC-1 keyword search with category filtering, PRAC-2 faceted filtering by
price and attributes, PRAC-3 product option selection and stock validation, PRAC-4 submit product
review with star rating.

## One issue

```
jira_get_issue(issue_key="PRAC-1",
  fields="summary,description,labels,components,priority,status,issuelinks,subtasks")
```

No AC custom field (checked via `jira_get_create_fields` — nothing matching "accept"/"criteria").
`description` comes back as **Markdown** (server converts ADF):

```
As a shopper, I want to search for products using keywords and refine my search by category,
So that I can quickly find specific items available in the store without browsing through manual catalog lists.

Acceptance criteria:

| ID | Given | When | Then |
|---|---|---|---|
| AC-01 | The shopper is on any store page with the top header search bar | The shopper enters a valid keyword (e.g., "iMac") and clicks the "Search" button | The system navigates to the search results page showing matching products. |
```

Parse: lines starting with `|`, split on `|`, strip empty edge cells and whitespace, skip the
`|---|` divider; row 1 is the header. The leading paragraph is the `Feature:` description.

## JQL search

```
jira_search(jql="project = PRAC AND statusCategory != Done ORDER BY Rank",
  fields="summary,issuetype,status")
```

## Sprints

`jira_get_sprints_from_board(board_id="67", state="active")` — board 67 had **no active sprint** at
last check (empty result). For "this sprint", check first and say so rather than returning nothing.
Then `jira_get_sprint_issues(sprint_id="...")`.

## Existing test-case sub-tasks

`jira_get_issue(issue_key="PRAC-1", fields="summary,subtasks")` — keep fresh `TC-NN` numbering
aligned with what's already published. As of 2026-09-11 PRAC-1 has `PRAC-5`–`PRAC-8` (TC-01…TC-04).

## Writes

This skill is read-only. Write recipes and traps live in
`jira-publish-test-cases/references/jira-write-api.md`.
