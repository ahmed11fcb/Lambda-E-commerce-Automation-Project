# Bug Report

**Bug ID:** PRAC-106

**Title:** Shopping Cart: line "Total" for a quantity above 1 is lower than unit price × quantity and does not match the cart Total

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium — the line "Total" column is wrong, but the cart's own "Total" row stays correct ($1,204.00 at 2 units), so the shopper can still read the right cart total.

**Priority:** P2 — tracks the severity: shown on the cart page for every line with a quantity above 1.

**Related:** Story PRAC-26 · `TC-01` (PRAC-88), `TC-05` (PRAC-92), `TC-06` (PRAC-93), `TC-10`, `TC-11` (no sub-tasks) · also Story PRAC-3 `TC-10` (PRAC-51) — merged duplicate, see the note below

**Note — merged duplicate:** the same under-count was found independently while testing PRAC-3 on a product with a Size option (`Apple Cinema 30"`): 2 × $134.00 shows a line total of $266.00, 2 × $140.00 shows $278.00, while the cart Total row is correct. That draft (PRAC-3 Draft BUG-03) is merged into this report; its evidence is in `TestRuns/PRAC-3/20261208-174905/jira-attachments/BUG-03-*`.

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-26/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

When a cart line's quantity is raised above 1, the line's "Total" column is computed with the per-unit Eco Tax ($2.00) added only once instead of once per unit, so the line total is less than "Unit Price" × quantity and disagrees with the cart's own "Total" row. Shoppers see two different prices for the same cart; the gap grows with quantity ($2.00 short at 2 units, $19,996.00 short at 9,999 units).

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=43 ("MacBook") in a fresh session.
2. Click "Add to Cart".
3. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart — the MacBook line shows quantity 1, Unit Price $602.00, Total $602.00.
4. Replace the MacBook quantity with `2`.
5. Click the "Update" (sync icon) control on that line.
6. Observe the line's "Total" column and the cart's totals table.

## Expected Result

- The line "Total" reads **$1,204.00** (Unit Price $602.00 × 2), matching the cart "Total" of $1,204.00 (`AC-01`, `TC-01` expected result 2; `TC-05`, `TC-06`).

## Actual Result

- The line "Total" reads **$1,202.00**, while Unit Price still reads $602.00 and the cart totals read Sub-Total $1,000.00, Eco Tax (-2.00) $4.00, VAT (20%) $200.00, Total **$1,204.00**.
- Same pattern at other quantities: at 100 units the line reads $60,002.00 instead of $60,200.00 (`TC-10`); at 9,999 units the line "Total" reads $5,999,402.00 instead of $6,019,398.00 (`TC-11`). Line total = (ex-tax price × qty) × 1.20 + $2.00, i.e. the fixed Eco Tax is added once per line rather than per unit, whereas the cart "Eco Tax" row correctly charges $2.00 per unit. At quantity 1 the figures agree ($602.00), which hides the defect.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-line-total-qty2.png` (cart after updating MacBook to quantity 2), `BUG-01-line-total-qty9999.png` (cart at quantity 9999), `BUG-01-recording.avi` — local: `TestRuns/PRAC-26/20261208-174905/jira-attachments/` (copied from `TC-01/` and `TC-11/`)
- **Console / Network Logs:** files `BUG-01-console.log`, `BUG-01-network.log` (same folder). None relevant: 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) on every page load, `TypeError: $(...).observe is not a function` on the cart page (see PRAC-107) and Bootstrap "more than one instance per element" tooltip warnings — all **unrelated** to this bug: the wrong line total is rendered server-side in the `cart.list` HTML.
