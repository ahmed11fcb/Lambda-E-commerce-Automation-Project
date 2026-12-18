# Bugs found while testing PRAC-29

Found 2026-12-08 — evidence run: `TestRuns/PRAC-29/20261208-174905/` (`TC-03/`, copies in `jira-attachments/`); still present in `TestRuns/PRAC-29/20261209-revised/TC-03/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-110](https://your-domain.atlassian.net/browse/PRAC-110) | [Forgotten Password: confirmation after a reset request shows the raw language key "text_success"](BUG-01-forgotten-password-success-shows-text-success.md) | Low | P3 | To Do | PRAC-29 · `TC-03` (no sub-task) |
| Draft BUG-02 | [Login: the Password field keeps the typed password after a failed login attempt](BUG-02-password-kept-after-failed-login.md) | Low | P4 ⚠ | Draft (not in Jira) | PRAC-29 · `TC-19` (no sub-task) · needs-product-decision (`TC-19` is inferred, no AC) |
| Draft BUG-03 | [Account: the "Order History" link opens a page headed "Orders" (heading, breadcrumb and tab title)](BUG-03-order-history-page-titled-orders.md) | Low | P4 ⚠ | Draft (not in Jira) | PRAC-29 · `TC-12` (no sub-task) · needs-product-decision (which label is canonical: "Order History" or "Orders") |

Draft BUG-02 and BUG-03 reproduced 2026-12-17 (headed Chrome 159) — evidence `TestRuns/PRAC-29/20261217-bug-repro/` (`BUG-02-*`, `BUG-03-*` copies; `TC-12` re-run in `rerun-TC-12/`). ⚠ = needs a product decision (label `needs-product-decision`). Jira duplicate search not yet done (connector unavailable).
