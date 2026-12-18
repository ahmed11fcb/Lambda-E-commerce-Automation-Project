# Bugs found while testing PRAC-30

Reproduced 2026-12-08/09 — evidence run: `TestRuns/PRAC-30/20261208-174905/` (report.md, `rerun-TC-13/`, screenshots, videos, console/network logs, `jira-attachments/`). Both bugs re-confirmed by the SpecFlow run 2026-12-14 (`wishlist.feature`, Chrome 158 headless).

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111) | [Header: "Wish List" icon logs a signed-in shopper out with "Invalid token session"](BUG-01-header-wishlist-link-logs-shopper-out.md) | High | P1 | To Do | PRAC-30 · `TC-03`, `TC-08` (no sub-task keys) · same root cause as PRAC-112 |
| [PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112) | [Wishlist: removing an item logs the shopper out and renders the login page's markup inside the list](BUG-02-wishlist-remove-logs-out-and-breaks-list.md) | High | P2 | To Do | PRAC-30 · `TC-13` (primary), `TC-05`, `TC-06` (no sub-task keys) · same root cause as PRAC-111 |
| Draft BUG-03 | [Wishlist: products saved by one account are added to the next account that logs in on the same browser](BUG-03-previous-account-wishlist-merged-into-next-login.md) | High | P1 | Draft (not in Jira) | PRAC-30 · `TC-20` (no sub-task) · related `TC-21` |

Draft BUG-03 reproduced 2026-12-17 (headed Chrome 159, twice plus persistence and separate-browser control) — evidence `TestRuns/PRAC-30/20261217-bug-repro/` (`BUG-03-*` copies). Jira duplicate search not yet done (connector unavailable).

Not filed (observations):
- Listing tiles have no "Add to Wish List" control (`TC-01`, `TC-14`) — already filed under PRAC-22 as [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105); not filed twice.
- The header heart icon shows no Wishlist count (`TC-06`, `TC-14`–`TC-16`) — open question 4 in `TestCases/PRAC-30-test-cases.md`, awaiting a PO decision.
- 3 brand-logo images return HTTP 404 on every page — unrelated to the wishlist.
- `TC-17` (removing iMac when iMac and MacBook are saved leaves MacBook missing): same symptom as PRAC-112 (the list area is replaced by the nav fragment and a spinner after Remove) — reproduced 2026-12-17 in `TestRuns/PRAC-30/20261217-bug-repro/TC-17/`; not filed again.
