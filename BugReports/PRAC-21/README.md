# Bugs found while testing PRAC-21

Reproduced 2026-12-08 — evidence run: `TestRuns/PRAC-21/20261208-174905/` (report.md, screenshots, videos, console/network logs; Jira copies in `jira-attachments/`). Re-run against the revised cases: `TestRuns/PRAC-21/20261209-revised/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-103](https://your-domain.atlassian.net/browse/PRAC-103) | [Category listing: "Show" page-size dropdown defaults to 10 and offers no "15" option](BUG-01-show-default-10-no-15-option.md) | Medium | P3 | To Do | PRAC-21 · `TC-02` PRAC-67 · `TC-03` PRAC-68 · `TC-08` PRAC-73 |
| Draft BUG-02 | [Category listing: after browser Back from a sorted listing, the "Sort By" dropdown still shows the previous sort while the grid is unsorted](BUG-02-sort-dropdown-stale-after-back.md) | Low | P4 | Draft, not in Jira yet | PRAC-21 · `TC-28` (not yet published) · evidence `TestRuns/PRAC-21/20261217-bug-repro/` |

Not filed (observations):
- 3 brand-logo images return HTTP 404 on every page (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) — unrelated to sorting and pagination.
