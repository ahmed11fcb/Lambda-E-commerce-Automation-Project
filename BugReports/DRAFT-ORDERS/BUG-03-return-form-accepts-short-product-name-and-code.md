# Bug Report

**Bug ID:** Draft BUG-03

**Title:** Return form: Product Name and Product Code of 1 or 2 characters are accepted although the messages require more than 3

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-21

**Severity:** Medium (the form's length check does not match its own message, so return requests with unusable product details such as "X" / "Y" reach the store; returns still work and the shopper is not blocked)

**Priority:** P3 (the return form is a secondary flow; needs a product decision on which side is wrong, the check or the message)

**Related:** Draft story "Request a return without signing in" (`Backlog/DRAFT-ORDERS-backlog.md`, Story 4; `AC-02` quotes the two messages) · `TestCases/DRAFT-ORDERS-4-test-cases.md` `TC-09`, `TC-10` (both fail) · `DRAFT-ORDERS-4` Open question 3 (whether exactly 3 characters is allowed) · the same form is reached signed in from an order's "Return Item" button (Story 3) · label `needs-product-decision`

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770 CSS px)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The product return form says "Product Name must be greater than 3 and less than 255 characters!" and "Product Model must be greater than 3 and less than 64 characters!", but it only refuses these fields when they are empty. A Product Name of "TV" or "X" and a Product Code of "P1" or "Y" are accepted and the thank-you page is shown. Either the check is missing its minimum length, or the message states a rule the store does not apply.

## Steps to Reproduce

1. Signed out, open https://ecommerce-playground.lambdatest.io/index.php?route=account/returns.add.
2. Enter Order ID "999999999".
3. Enter First Name "Qa".
4. Enter Last Name "Guest".
5. Enter E-Mail `qa.guest.return@example.com`.
6. Enter Product Name "TV".
7. Enter Product Code "Product 14" and leave Quantity at 1.
8. Choose Reason for Return "Dead On Arrival".
9. Click "Submit" and observe the page.
10. Repeat steps 1–9 with Product Name "iMac" and Product Code "P1", and observe the page.

## Expected Result

- Steps 9 and 10: the form stays open and shows "Product Name must be greater than 3 and less than 255 characters!" (step 9) or "Product Model must be greater than 3 and less than 64 characters!" (step 10) under the field (`TC-09`, `TC-10`). The messages are those in draft story 4 `AC-02` (empty submit); the minimum length is inferred from their text, and whether exactly 3 characters is allowed is `DRAFT-ORDERS-4` Open question 3.

## Actual Result

- Steps 9 and 10: the "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request." No field message is shown.
- 1 character is accepted too: Product Name "X" with Product Code "Y" in the same submission gives the thank-you page (case `BUG-03c`). Leaving both fields empty does show both messages (case `BUG-03d`), so the check runs but only refuses an empty value.
- First seen in the 2026-12-21 run (`TestRuns/DRAFT-ORDERS/20261221-run/ORDERS-4`, `TC-09`, `TC-10`). The 3-character boundary (exactly "greater than 3") was not tested; it waits on Open question 3.
- Each submission creates a return request in the store (Order ID 999999999, which no order has; see the not-filed "any Order ID accepted" note in `README.md`).

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - `BUG-03-product-name-tv-filled.png`: steps 2–8, the form with Product Name "TV" just before Submit.
  - `BUG-03-name-tv-thank-you.png`: step 9, the thank-you page.
  - `BUG-03-product-code-p1-filled.png`, `BUG-03-code-p1-thank-you.png`: step 10, the same with Product Code "P1".
  - `BUG-03-one-character-thank-you.png`: "X" / "Y" accepted (case `BUG-03c`).
  - `BUG-03-empty-fields-refused.png`: empty fields show both messages (case `BUG-03d`).
  - `BUG-03-recording.avi` (steps 1–9), `BUG-03-code-recording.avi` (step 10).
  - Local: `TestRuns/DRAFT-ORDERS/20261221-bug-repro-2/`.
- **Console / Network Logs:** `BUG-03-console.log`, `BUG-03-network.log` (case `BUG-03`). None relevant: the form post is not logged as an error. Unrelated: 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page.
