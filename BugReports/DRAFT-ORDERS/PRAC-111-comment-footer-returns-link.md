# Draft comment for PRAC-111: the footer "Returns" and header "My Orders" links sign the customer out too

**Status:** Draft, not posted. Updated 2026-12-21 with a second link (header "My Orders", found in the Orders & Returns run). Posting a comment on PRAC-111 is a Jira write and needs approval.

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
login page without the warning), which passed on 2026-12-18 · `TestCases/DRAFT-ORDERS-1-test-cases.md` `TC-06`
(header "My Orders" while signed in), which failed in the 2026-12-21 run (`TestRuns/DRAFT-ORDERS/20261221-run/ORDERS-1`).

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

Expected: step 8 opens the customer's returns list and they stay signed in (draft story "Track my return requests" `TC-01`); step 10 shows My Account again.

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

**Also the header "My account" > "My Orders" link.** Reproduced 2026-12-21, same environment, fresh account
`qa.orders.1797853509.hdr@example.com` (case `BUG-04`).

Steps:
1. Do steps 1–5 above with any fresh account (the run used First Name "Qa", Last Name "Orders", Password "Qa-Orders-2026!"). The My Account page opens, signed in.
2. Open https://ecommerce-playground.lambdatest.io/index.php?route=common/home.
3. Hover "My account" in the header. The menu shows Login, Register, My Orders, Wishlist.
4. Click "My Orders" and observe the page.

Expected: the customer's order history opens and they stay signed in (draft story "View my order history" `TC-06`).

Actual: the "Account Login" page with "Warning: Invalid token session. Please login again!", the same warning as the
"Returns" link. The menu link's address is `index.php?route=account/order`, with no `customer_token` (read from the live
menu on 2026-12-21). Not verified for this link: whether the session has ended (the run did not reopen My Account afterwards). My Account's own "View your order history" link (which carries `customer_token`) is a
workaround for this one.

Attachments: `BUG-04-my-account-signed-in.png`, `BUG-04-header-my-orders-menu.png`,
`BUG-04-invalid-token-login-page.png`, `BUG-04-recording.avi`, `BUG-04-console.log`, `BUG-04-network.log`
(nothing relevant; the same 3 unrelated brand-logo 404s, repeated on each page load).

---

## Evidence (local)

Header "My Orders": `TestRuns/DRAFT-ORDERS/20261221-bug-repro-2/` (case `BUG-04` and the `BUG-04-*` copies;
`BUG-04-invalid-token-login-page.png` is step 4). First seen in `TestRuns/DRAFT-ORDERS/20261221-run/ORDERS-1/TC-06/`.

Footer "Returns": `TestRuns/DRAFT-ORDERS/20261221-bug-repro/` (`report.md`, `plan.json`, cases `BUG-01` and `BUG-01b`, the
`BUG-01-*` copies). `BUG-01-invalid-token-login-page.png` is step 8; `BUG-01-after-back-shows-login.png` (from
`BUG-01b/back-to-my-account.png`) is step 10; `BUG-01-my-account-reload-shows-login.png` is the same page after a reload. First seen
2026-12-18: `TestRuns/DRAFT-ORDERS/20261218-explore/run-returns-link/X-01/03-returns-empty.png`.
