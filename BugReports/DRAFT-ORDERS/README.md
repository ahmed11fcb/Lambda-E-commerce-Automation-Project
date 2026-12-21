# Bugs for the draft Orders & Returns stories

Found while exploring Order History and Returns on 2026-12-18 and reproduced on 2026-12-21. The stories
are drafts in `Backlog/DRAFT-ORDERS-backlog.md` and not in Jira yet; once "Track my return requests"
(Story 5) is created, link the bug to it with "Relates" and rename this folder to its key.

Evidence is in `TestRuns/DRAFT-ORDERS/20261221-bug-repro/`: `report.md`, `plan.json`, one folder per case
(`BUG-01`, `BUG-01b`, `BUG-02`), and the decisive files copied as `BUG-NN-*`. The run was headed
Chrome 159, viewport 1536×770, with made-up `qa.returns.<n>@example.com` accounts.

Nothing here is in Jira yet: the Jira connector was unavailable, so the duplicate search in Jira was not
run. The check against `BugReports/` found PRAC-111.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| Draft BUG-02 | [My Account: no link to the customer's return requests in the "My Orders" section or the account sidebar](BUG-02-my-account-has-no-returns-link.md) | High | P3 | Draft (not in Jira) | Draft story 5 · `DRAFT-ORDERS-5` `TC-02` · PRAC-111 |

Jira labels for BUG-02 when it is filed: `severity-high`, `priority-p3`, `returns`, `found-by-testing`,
`needs-product-decision`; link it to Story 5 and to PRAC-111 with "Relates".

**Not a new bug: footer "Returns" link signs the customer out.** It is the same defect as PRAC-111
(an account link without `customer_token` shows "Warning: Invalid token session. Please login again!" and
ends the session), which already covers a second link the same way. So it is drafted as a comment on
PRAC-111 with the new evidence: [PRAC-111-comment-footer-returns-link.md](PRAC-111-comment-footer-returns-link.md)
(evidence files `BUG-01-*`; the draft id BUG-01 is not reused). Posting it needs approval.

Not filed (from the same exploration, listed in the backlog file):
- **Guest returns accept any Order ID** ("999999999"). Needs a product decision first (`DRAFT-ORDERS-4` Open question 1).
- **Empty Quantity accepted on the guest return form.** Seen once, not reproduced on its own (`DRAFT-ORDERS-4` Open question 4).
