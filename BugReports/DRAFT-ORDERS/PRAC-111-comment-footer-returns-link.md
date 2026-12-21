# Draft comment for PRAC-111: the footer "Returns" link signs the customer out too

**Status:** Draft, not posted. Posting a comment on PRAC-111 is a Jira write and needs approval.

**Why a comment, not a new bug:** it is the same defect as PRAC-111: an account link without
`customer_token` that shows "Warning: Invalid token session. Please login again!" and ends the session.
PRAC-111 already covers a second link (the header "My Account" icon) as "same root cause, same report",
and it names the footer links as token-less. The `create-bug-report` rule is that a new symptom of an
existing bug goes on that bug as a comment. If the team still wants this tracked on its own, file it
separately and say why the PRAC-111 fix would not cover the footer link.

**Why it matters more for this link:** the footer "Returns" link is the only link to the returns list in
the store, because My Account has no Returns link (draft `BugReports/DRAFT-ORDERS/BUG-02`). Until PRAC-111
is fixed, a signed-in customer can't see their return requests at all. That may justify raising
PRAC-111's scope to every footer account link.

**Related:** draft story "Track my return requests" (`Backlog/DRAFT-ORDERS-backlog.md`, Story 5) ·
`TestCases/DRAFT-ORDERS-5-test-cases.md` `TC-01` (`AC-02`), which fails · `TC-04` (signed-out visitor gets the
login page without the warning), which passed on 2026-12-18.

---

## Comment text to post

Same defect, another link: the footer **"Returns"** link (Customer Service column) also signs a signed-in
customer out. Reproduced 2026-12-21, Chrome 159.0.8154.59 headed, Windows 11 Pro 10.0.26300, viewport
1536x770 at 125% scaling, https://ecommerce-playground.lambdatest.io/.

Steps:
1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name "Qa", Last Name "Returns", a fresh e-mail such as `qa.returns.1797850521.a@example.com` and Password "Qa-Returns-2026!".
3. Turn on the "I have read and agree to the Privacy Policy" switch.
4. Click "Continue". "Your Account Has Been Created!" is shown.
5. Click "Continue". The My Account page opens.
6. Scroll to the footer.
7. Click "Returns" in the "Customer Service" column.
8. Observe the page that opens.
9. Press the browser Back button.
10. Observe the page that opens.

Expected: step 8 opens the customer's returns list and they stay signed in (`TC-01`); step 10 shows My Account again.

Actual:
- Step 8: the "Account Login" page (`?route=account/login&language=en-gb`) with "Warning: Invalid token session. Please login again!".
- Step 10: the login page again; the session has ended. Reproduced with a second fresh account
  (`qa.returns.1797850521.c@example.com`, case `BUG-01b`). The address after Back was not captured; the page
  before the "Returns" click was My Account, whose address carries `customer_token`.
- The footer link is `index.php?route=account/returns` with no `customer_token`. My Account has no other
  link to the returns list, so there is no workaround for this page.

Attachments: `BUG-01-my-account-signed-in.png`, `BUG-01-footer-returns-link.png`,
`BUG-01-invalid-token-login-page.png`, `BUG-01-after-back-shows-login.png`, `BUG-01-recording.avi`,
`BUG-01-session-ended-recording.avi`. Console/network logs (`BUG-01-console.log`, `BUG-01-network.log`):
nothing relevant; the redirect isn't logged; 3 brand-logo 404s on every page are unrelated.

---

## Evidence (local)

`TestRuns/DRAFT-ORDERS/20261221-bug-repro/` (`report.md`, `plan.json`, cases `BUG-01` and `BUG-01b`, the
`BUG-01-*` copies). `BUG-01-invalid-token-login-page.png` is step 8; `BUG-01-after-back-shows-login.png` (from
`BUG-01b/back-to-my-account.png`) is step 10; `BUG-01-my-account-reload-shows-login.png` is the same page after a reload. First seen
2026-12-18: `TestRuns/DRAFT-ORDERS/20261218-explore/run-returns-link/X-01/03-returns-empty.png`.
