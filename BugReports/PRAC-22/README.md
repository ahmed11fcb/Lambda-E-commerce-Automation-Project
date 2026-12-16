# Bugs found while testing PRAC-22

Reproduced 2026-12-08/09 — evidence run: `TestRuns/PRAC-22/20261208-174905/` (report.md, screenshots, videos, console/network logs; Jira copies in `jira-attachments/`). Re-run against the revised cases: `TestRuns/PRAC-22/20261209-revised/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104) | [Header: Compare icon linking to the product comparison page is missing](BUG-01-header-compare-icon-missing.md) | Medium | P3 | To Do | PRAC-22 · `TC-01` PRAC-76 · `TC-12` PRAC-87 |
| [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105) | [Product listing: product tiles have no "Compare this Product" / "Add to Wish List" action buttons](BUG-02-listing-tiles-missing-action-buttons.md) | Medium | P2 | To Do | PRAC-22 · `TC-03` PRAC-78 · `TC-07` PRAC-82 · `TC-08` PRAC-83 · `TC-09` PRAC-84 · PRAC-30 `TC-01`, `TC-14` |

Not filed (observations):
- 3 brand-logo images return HTTP 404 on every page (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) — unrelated to compare.
