# Bugs found while testing PRAC-2

Found in the 2026-12-08 run — evidence: `TestRuns/PRAC-2/20261208-174905/` (report.md with Reviewer notes, `jira-attachments/` for the files attached in Jira); same result in `TestRuns/PRAC-2/20261209-revised/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-97](https://your-domain.atlassian.net/browse/PRAC-97) | [Category listing: product filter sidebar (Price, Availability, Manufacturer) is missing from category pages](BUG-01-filter-sidebar-missing.md) | High | P2 | To Do | PRAC-2 · `TC-01` PRAC-31 … `TC-11` PRAC-41 |

Not filed (observations):
- The "Laptops" category heading differs from the page title, which still reads "Laptops & Notebooks" — noted in the run's Reviewer notes; not tested by any expected result.
- 3 brand-logo images return HTTP 404 on every page (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) — unrelated to filtering.
