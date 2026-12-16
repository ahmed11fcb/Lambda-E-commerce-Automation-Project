# Bugs found while testing PRAC-1

Reproduced 2026-12-08 — evidence run: `TestRuns/PRAC-1/20261208-162820-bug-repro/` (report.md, screenshots, videos, console/network logs).

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-94](https://your-domain.atlassian.net/browse/PRAC-94) | [Header search: category dropdown options are not visible when the dropdown is opened](BUG-01-category-dropdown-options-hidden.md) | High | P2 | To Do | PRAC-1 · `TC-02` PRAC-6 · `TC-07` PRAC-11 · `TC-11` PRAC-15 |
| [PRAC-95](https://your-domain.atlassian.net/browse/PRAC-95) | [Header search: category dropdown has no "All Categories" option to clear a selected category](BUG-02-no-all-categories-option.md) | Low | P3 | To Do | PRAC-1 · `TC-11` PRAC-15 · depends on PRAC-94 |
| [PRAC-96](https://your-domain.atlassian.net/browse/PRAC-96) | [Header search: search term is cleared from the header search box on the results page](BUG-03-header-search-box-cleared.md) | Low | P3 | To Do | PRAC-1 · `TC-10` PRAC-14 |

Not filed (observations):
- 3 brand-logo images return HTTP 404 on every page (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) — cosmetic, unrelated to search.
- Results-page category filter: "iPhone" within Laptops & Notebooks still returns products — may be catalogue data; needs investigation before filing.
