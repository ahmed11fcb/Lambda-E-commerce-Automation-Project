# Bug Report

**Bug ID:** PRAC-100

**Title:** Product page: out-of-stock product shows no out-of-stock badge and its Add to Cart button is neither disabled nor flagged

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P3

**Related:** Story PRAC-3 · `TC-04` (PRAC-45) · `TC-05` (PRAC-46), with `TC-12` and `TC-13` (split from `TC-05` on 2026-12-14, not in Jira yet) for the button part, which depends on Open question 4

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

On an out-of-stock product (MacBook Air) the page does say "Availability: Out Of Stock", but only as plain text — it is not highlighted as a badge — and the "Add to Cart" button looks and works exactly as for an in-stock product. Clicking it shows "Success: You have added MacBook Air to your shopping cart!". The first highlighted stock warning appears only later, on the cart page (`***` marker). The button part relates to Open question 4 in `TestCases/PRAC-3-test-cases.md` (whether out of stock should block the purchase or allow a backorder is still the team's decision).

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=44 (`MacBook Air`).
2. Read the availability line under the product title.
3. Look at the "Add to Cart" button.
4. Click "Add to Cart" and observe the notification.
5. Open the shopping cart (index.php?route=checkout/cart) and observe the MacBook Air line and the alert above the cart.

## Expected Result

- The page displays an out-of-stock badge and disables or flags the primary purchase action (`AC-04`; `TC-04`: "Out Of Stock" rendered as a highlighted badge).
- Whether the product may still be added (backorder) or must be blocked completely (`TC-05`) is an open question for the team; either way the action should be flagged on the product page.

## Actual Result

- Availability is plain text "Availability: Out Of Stock" (no element with a badge style).
- "ADD TO CART" is enabled, red, labelled as usual; no "Buy now" control exists. Clicking it shows the green toast "Success: You have added MacBook Air to your shopping cart!".
- In the cart the line is "MacBook Air ***" with the alert "Products marked with *** are not available in the desired quantity or not in stock!" — the only stock warning.
- Reproduced in 3 runs. No failed network requests; the only console error is the cart-page `observe` TypeError noted under Logs.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-04-availability-plain-text.png`, `BUG-04-add-to-cart-success-toast.png`, `BUG-04-cart-flagged.png`, `BUG-04-recording.avi` — local: `TestRuns/PRAC-3/20261208-174905/TC-04/`, `TC-05/`, `bug-repro/BUG-04/`; copies in `TestRuns/PRAC-3/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-04-console.log`, `BUG-04-network.log` — no failed network requests. On the cart page the console logs `uncaught exception: TypeError: $(...).observe is not a function` (`index.php?route=checkout/cart`, line ~826-828) on every load; it does not appear to cause this symptom (possibly related to the header cart badge staying at 0), reported here for completeness.
