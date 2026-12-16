# Bugs found while testing PRAC-26

Found in the 2026-12-08 run — evidence: `TestRuns/PRAC-26/20261208-174905/` (report.md, screenshots, videos, console/network logs; copies renamed for Jira in `jira-attachments/`). Both still reproduce in `TestRuns/PRAC-26/20261209-revised/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-106](https://your-domain.atlassian.net/browse/PRAC-106) | [Shopping Cart: line "Total" for a quantity above 1 is lower than unit price × quantity and does not match the cart Total](BUG-01-line-total-undercounts-eco-tax.md) | Medium | P2 | To Do | PRAC-26 · `TC-01` PRAC-88 · `TC-05` PRAC-92 · `TC-06` PRAC-93 · `TC-10`, `TC-11` (no sub-tasks) · PRAC-3 `TC-10` PRAC-51 (merged duplicate PRAC-3 Draft BUG-03) |
| [PRAC-107](https://your-domain.atlassian.net/browse/PRAC-107) | [Header cart: cart icon always shows "0" and no "N item(s) - $total" summary is displayed](BUG-02-header-cart-count-always-zero.md) | Medium | P2 | To Do | PRAC-26 · `TC-03` PRAC-90 · `TC-12` (no sub-task) |

Not filed (open questions, see `TestCases/PRAC-26-test-cases.md`):
- `TC-05` — "Update" applies only its own line (Open question 4).
- `TC-07` / `TC-08` — quantity "0" or "abc" silently removes the line (Open questions 2 and 3).
- Cart page console error `$(...).observe is not a function` — possibly related to PRAC-107; not confirmed (same wording in PRAC-107 and `BugReports/README.md`).
