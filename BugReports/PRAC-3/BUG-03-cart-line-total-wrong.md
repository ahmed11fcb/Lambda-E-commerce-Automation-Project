> **Duplicate — do not file.** Merged into PRAC-106 [PRAC-26 BUG-01](../PRAC-26/BUG-01-line-total-undercounts-eco-tax.md) (same root cause: per-unit Eco Tax added once per line).

# Bug Report

**Bug ID:** Draft BUG-03

**Title:** Shopping cart: line Total is $2.00 less than quantity × unit price for a product with a selected option

**Reporter:** TBD (set on Jira creation)

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P3

**Related:** Story PRAC-3 · `TC-10` (PRAC-51) (cart view of the chosen option) · may also affect the cart story's cases

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

In the shopping cart, the Total column of a line does not equal Quantity × Unit Price: for 2 × $134.00 it shows $266.00, and for 2 × $140.00 it shows $278.00. The order Total row ($268.00 / $280.00) is right, so the cart contradicts itself and shoppers cannot trust the line amounts.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 (`Apple Cinema 30"`).
2. Select "Small (+$14.00)" in the "Size" dropdown.
3. Leave the quantity at its default 2 and click "Add to Cart".
4. Open the shopping cart (index.php?route=checkout/cart) and compare the line's Unit Price, Quantity and Total.

## Expected Result

- Line Total = Quantity × Unit Price = 2 × $134.00 = $268.00, consistent with the order Total row.
- Source: no PRAC-3 AC or case asserts the line total (`TC-10` checks only the "Size: Large" text). The expectation comes from the cart story PRAC-26 — `AC-01`, `TC-01` expected result 2, `TC-05`, `TC-06` — as cited in PRAC-106, into which this draft is merged.

## Actual Result

- Quantity 2, Unit Price $134.00, line Total **$266.00**; Sub-Total $220.00, Eco Tax $4.00, VAT (20%) $44.00, order Total $268.00.
- Same with "Large (+$20.00)": Unit Price $140.00, line Total **$278.00**, order Total $280.00.
- With MacBook Air at quantity 1 the line total equals the unit price ($1,202.00), so the gap was seen only on the quantity-2 option lines; not verified whether it depends on quantity, the option, or the per-unit Eco Tax ($2.00).
- Reproduced in 3 runs. No failed network requests; the only console error is the cart-page `observe` TypeError noted under Logs.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-03-cart-line-total-266.png`, `BUG-03-cart-line-total-278.png`, `BUG-03-recording.avi` — local: `TestRuns/PRAC-3/20261208-174905/bug-repro/BUG-03/`, `supplemental/SUP-01/`; copies in `TestRuns/PRAC-3/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-03-console.log`, `BUG-03-network.log` — no failed network requests. On the cart page the console logs `uncaught exception: TypeError: $(...).observe is not a function` (`index.php?route=checkout/cart`, line ~826-828) on every load; it does not appear to cause this symptom (possibly related to the header cart badge staying at 0), reported here for completeness.
