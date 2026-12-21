# Bugs for the draft Orders & Returns stories

Found while exploring Order History and Returns on 2026-12-18 and reproduced on 2026-12-21. The stories
are drafts in `Backlog/DRAFT-ORDERS-backlog.md` and not in Jira yet. Once they are created, link each bug to its
story with "Relates" (BUG-02 → Story 5, BUG-03 → Story 4) and rename this folder to the Epic's key, since the
bugs span several stories.

Evidence is in `TestRuns/DRAFT-ORDERS/20261221-bug-repro/` (cases `BUG-01`, `BUG-01b`, `BUG-02`) and
`TestRuns/DRAFT-ORDERS/20261221-bug-repro-2/` (cases `BUG-03`..`BUG-03d`, `BUG-04`): `report.md`, `plan.json`,
one folder per case, and the decisive files copied as `BUG-NN-*`. The run was headed
Chrome 159, viewport 1536×770, with made-up `@example.com` accounts.

Nothing here is in Jira yet: the Jira connector was unavailable, so the duplicate search in Jira was not
run. The check against `BugReports/` found PRAC-111.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| Draft BUG-02 | [My Account: no link to the customer's return requests in the "My Orders" section or the account sidebar](BUG-02-my-account-has-no-returns-link.md) | High | P3 | Draft (not in Jira) | Draft story 5 · `DRAFT-ORDERS-5` `TC-02` · PRAC-111 |
| Draft BUG-03 | [Return form: Product Name and Product Code of 1 or 2 characters are accepted although the messages require more than 3](BUG-03-return-form-accepts-short-product-name-and-code.md) | Medium | P3 | Draft (not in Jira) | Draft story 4 · `DRAFT-ORDERS-4` `TC-09`, `TC-10` |

Jira labels when filed: BUG-02 `severity-high`, `priority-p3`, `returns`, `found-by-testing`,
`needs-product-decision`, linked to Story 5 and to PRAC-111 with "Relates". BUG-03 `severity-medium`,
`priority-p3`, `returns`, `found-by-testing`, `needs-product-decision`, linked to Story 4 with "Relates".

**Not a new bug: footer "Returns" link signs the customer out.** It is the same defect as PRAC-111
(an account link without `customer_token` shows "Warning: Invalid token session. Please login again!" and
ends the session), which already covers a second link the same way. So it is drafted as a comment on
PRAC-111 with the new evidence: [PRAC-111-comment-footer-returns-link.md](PRAC-111-comment-footer-returns-link.md)
(evidence files `BUG-01-*`; the draft id BUG-01 is not reused). The header "My account" > "My Orders" link
(found in the 2026-12-21 run, `DRAFT-ORDERS-1` `TC-06`) does the same and is added to that comment (evidence
`BUG-04-*`; no separate bug). Posting it needs approval.

Not filed (from the same exploration, listed in the backlog file):
- **Guest returns accept any Order ID** ("999999999"). Needs a product decision first (`DRAFT-ORDERS-4` Open question 1).
- **Empty Quantity accepted on the guest return form.** Seen once, not reproduced on its own (`DRAFT-ORDERS-4` Open question 4).
