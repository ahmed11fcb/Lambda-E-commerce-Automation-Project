# Bug Report

**Bug ID:** Draft BUG-02

**Title:** My Account: no link to the customer's return requests in the "My Orders" section or the account sidebar

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-21

**Severity:** High (the returns list can't be reached at all and there is no workaround; not Critical, because ordering and sending returns still work)

**Priority:** P3 (lower than the severity because it needs a product decision first: the draft acceptance criterion behind it is marked "Needs verification", and the link may have been removed on purpose)

**Related:** Draft story "Track my return requests" (`Backlog/DRAFT-ORDERS-backlog.md`, Story 5) · `TestCases/DRAFT-ORDERS-5-test-cases.md` `TC-02` (`AC-01`) · together with PRAC-111 (the footer "Returns" link, the only other way in, signs the customer out; drafted as a comment on PRAC-111) there is no way for a signed-in customer to reach the returns list · label `needs-product-decision`

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770 CSS px)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The My Account page offers no link to the customer's return requests: the "My Orders" section has only "View your order history" and "Your Transactions", and the sidebar has no Returns entry. Customers who send a return (from an order's "Return Item" button, which works: `TestRuns/DRAFT-ORDERS/20261218-explore/run-order-and-return/X-01/10-return-submitted.png`) have no way to see it or its status afterwards.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name "Qa", Last Name "Returns", a fresh e-mail such as `qa.returns.1797850521.b@example.com` and Password "Qa-Returns-2026!".
3. Turn on the "I have read and agree to the Privacy Policy" switch.
4. Click "Continue". "Your Account Has Been Created!" is shown.
5. Click "Continue". The My Account page opens.
6. Scroll down through the "My Account" and "My Orders" sections and the sidebar, and look for a link to returns.

## Expected Result

- My Account offers a link to the customer's returns list that keeps them signed in (draft story 5 `AC-01`, `TC-02`). The wording and place are not agreed yet (`DRAFT-ORDERS-5` Open question 1).

## Actual Result

- "My Orders" shows only "View your order history" and "Your Transactions". The sidebar lists My Account, Edit Account, Password, Address Book, Wish List, Notification, Order History, Transactions, Newsletter and Logout. No link points to the returns list (run check: 0 links to `route=account/returns` with `customer_token` on the page; 2 such links each for Order History and Transactions).
- The only link to returns on the page is the footer "Returns", which signs the customer out (same defect as PRAC-111; see `PRAC-111-comment-footer-returns-link.md` in this folder).
- Checked only for a new account with no returns (as `TC-02`'s precondition). On 2026-12-18 the My Account page of an account that had sent a return also had no Returns link (`run-order-and-return`, after the return; the sidebar in `10-return-submitted.png`).
- Workaround: none from the storefront.

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - `BUG-02-my-account-top.png`: step 5, the top of My Account (from case `BUG-02/my-account-top.png`).
  - `BUG-02-my-orders-and-sidebar.png`: step 6, the "My Orders" section and the full sidebar (from case `BUG-02/my-orders-and-sidebar.png`).
  - `BUG-02-recording.avi`: steps 1–6 (case `BUG-02`).
  - Local: `TestRuns/DRAFT-ORDERS/20261221-bug-repro/`. First seen on 2026-12-18: `TestRuns/DRAFT-ORDERS/20261218-explore/run-returns-link/X-01/03a-account-sidebar.png`.
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` (case `BUG-02`). None relevant. Unrelated: 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page.
