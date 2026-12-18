# Bug Report

**Bug ID:** Draft BUG-03

**Title:** Account: the "Order History" link opens a page headed "Orders" (heading, breadcrumb and tab title)

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** Low (wording mismatch only; the page works)

**Priority:** P4 (follows severity)

**Related:** Story PRAC-29 · `TC-12` (no sub-task) · `AC-01` · ⚠ needs a product decision: which label, "Order History" or "Orders", is canonical

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed run)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

The site labels the same page two ways: the account column's link reads "Order History", but the page it opens has the heading, breadcrumb and browser tab title "Orders". A shopper who clicks "Order History" lands on a page with a different name.

The page itself works: it lists the customer's orders ("You have not made any previous orders!" for a new account), so `AC-01` ("access my account and order history") is met. The report is only about the link and the page not matching. Which label is canonical is a product decision, so it is filed with `needs-product-decision`.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name "QA", Last Name "Runner", E-Mail `qa.runner.prac29.du7qdjp8c@example.com` (any unused address), Password "Qa!Runner2026x".
3. Switch on the Privacy Policy toggle.
4. Click "Continue".
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/logout.
6. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/login.
7. Enter E-Mail `qa.runner.prac29.du7qdjp8c@example.com` and Password "Qa!Runner2026x".
8. Click "Login". The My Account page opens.
9. In the right-hand account column, click "Order History".
10. Observe the page heading, the breadcrumb and the browser tab title.

## Expected Result

- The link label and the page it opens use the same name: either the page is titled "Order History" like its link, or the link reads "Orders" like the page. Which one is canonical is for product to decide.
- `AC-01` only requires access to the order history, and that is met. `TC-12` expected result 1 assumed the heading "Order History"; the test-case file marked that label as "needs a live check", so it is not treated as the spec here.

## Actual Result

- The link text is "Order History" (`#column-right a[href*='route=account/order']`), and it opens `?route=account/order&language=en-gb&customer_token=…`.
- That page's `<h1>` reads "Orders", the breadcrumb is "Account / Orders", and the browser tab title is "Orders".
- After a page refresh all three still read "Orders", and the Logout link is still shown, so the customer stays signed in (`TC-12` expected result 2 passes).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-03-my-account-order-history-link.png` (the "Order History" link in the account column), `BUG-03-orders-heading.png` (page opened from it), `BUG-03-orders-heading-after-refresh.png`, `BUG-03-recording.avi`. Local: `TestRuns/PRAC-29/20261217-bug-repro/`. Sources: `rerun-TC-12/TC-12/tc12-my-account.png.png`, `step-03.png`, `final.png`, `recording.avi`. The source name `tc12-my-account.png.png` has a doubled extension from the runner; its renamed copy is `BUG-03-my-account-order-history-link.png`. The first attempt, `TC-12/`, ended in Error on a wrong wait in the plan (the My Account heading is not an `<h1>`); that was a test problem. It was re-run in `rerun-TC-12/`.
- The same heading appears in the SpecFlow run 2026-12-17: `SpecFlowSeleniumTests/bin/Debug/net10.0/TestEvidence/20261217-113301/004-A-signed-in-customer-stays-signed-in-on-Order-History-after-/failure.png`. `Pages/loginPage.cs` already notes "that page's only <h1> reads \"Orders\"", verified 2026-12-16.
- **Console / Network Logs:** `BUG-03-console.log`, `BUG-03-network.log`. None relevant: they hold only the three brand-logo 404s (htc, hp, nikon) that appear on every page and are unrelated.
- Jira duplicate search was not done because the Jira connector was unavailable on 2026-12-17. No local report covers this symptom.
