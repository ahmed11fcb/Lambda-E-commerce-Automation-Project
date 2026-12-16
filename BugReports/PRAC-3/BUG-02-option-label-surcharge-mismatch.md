# Bug Report

**Bug ID:** PRAC-99

**Title:** Product options: Size option labels show surcharges $2.00 higher than the amount charged in the cart

**Reporter:** User

**Date:** 2026-12-08

**Severity:** High

**Priority:** P2

**Related:** Story PRAC-3 · `TC-03` (PRAC-44), `TC-07` (PRAC-48), `TC-08` (PRAC-49), `TC-10` (PRAC-51) · PRAC-98

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The "Size" dropdown on `Apple Cinema 30"` advertises option prices that do not match what the cart charges: the two labels checked are each $2.00 above the real surcharge (e.g. "Large (+$20.00)" is charged +$18.00, "Small (+$14.00)" is charged +$12.00). Customers are shown wrong prices for the configuration they buy. Which side is wrong (label or charged amount) needs a developer check; the charged amounts match the option prices verified on 2026-09-11 in the test-case file.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 (`Apple Cinema 30"`, base price $122.00).
2. Open the "Size" dropdown and note the labels.
3. Select "Large (+$20.00)".
4. Click "Add to Cart" (default quantity 2).
5. Open the shopping cart (index.php?route=checkout/cart) and observe the line's Unit Price.
6. Open a new browser session and open the same product URL.
7. Select "Small (+$14.00)".
8. Click "Add to Cart" (default quantity 2).
9. Open the shopping cart (index.php?route=checkout/cart) and observe the line's Unit Price.

## Expected Result

- The surcharge shown in the option label is the surcharge charged (`AC-03`): after step 5 the unit price is **$142.00** ($122.00 + $20.00, the price `TC-03` expects for "Large (+$20.00)"); after step 9 it is **$136.00** ($122.00 + $14.00, as `TC-08` expects for "Small (+$14.00)").

## Actual Result

- The dropdown lists: "Small (-$15.20)", "Small (+$22.40)", "Small (+$14.00)", "Medium (-$30.80)", "Large (+$20.00)" (order varies between page loads).
- Cart unit price with "Large (+$20.00)": **$140.00** (= $122.00 + $18.00). With "Small (+$14.00)": **$134.00** (= $122.00 + $12.00). Each of the two labels checked is $2.00 higher than the amount charged.
- Reproduced in 3 runs. No failed network requests; the only console error is the cart-page `observe` TypeError noted under Logs.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-large-option-label.png` (Large (+$20.00) selected), `BUG-02-cart-unit-price-140.png` (cart unit price $140.00), `BUG-02-cart-small-unit-price-134.png`, `BUG-02-recording.avi` — local: `TestRuns/PRAC-3/20261208-174905/bug-repro/BUG-02/`, `supplemental/SUP-01/`, `supplemental/SUP-01b/`; copies in `TestRuns/PRAC-3/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` — no failed network requests. On the cart page the console logs `uncaught exception: TypeError: $(...).observe is not a function` (`index.php?route=checkout/cart`, line ~826-828) on every load; it does not appear to cause this symptom (possibly related to the header cart badge staying at 0), reported here for completeness.
