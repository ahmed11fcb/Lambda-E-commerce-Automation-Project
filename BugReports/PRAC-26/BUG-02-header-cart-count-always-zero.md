# Bug Report

**Bug ID:** PRAC-107

**Title:** Header cart: cart icon always shows "0" and no "N item(s) - $total" summary is displayed

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium — the header cart is wrong, but the cart page itself still lists the items and totals correctly, so opening the cart page is an easy workaround.

**Priority:** P2 — tracks the severity: the header cart is part of the shared site header, so every story that reads it is affected (see Related).

**Related:** Story PRAC-26 · `TC-03` (PRAC-90), `TC-12` (no sub-task) · likely affects every story that reads the header cart (add-to-cart / cart / checkout stories)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-26/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

The header's shopping-cart widget never reflects the cart: its badge reads "0" whether the cart holds 0, 1 or 2 units, and no "N item(s) - $total" summary is rendered anywhere in the header. Shoppers cannot see from the header that items are in the cart or what they cost, and the header cannot confirm a quantity update or removal.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=43 ("MacBook") in a fresh session.
2. Click "Add to Cart" (the toast reads "1 item(s) - $602.00").
3. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart and look at the cart icon at the top right of the header.
4. Replace the MacBook quantity with `2`.
5. Click "Update" and look at the header cart icon again.
6. Click "Remove" on the MacBook line and look at the header.

## Expected Result

- The header cart summary follows the cart: "1 item(s) - $602.00" with one unit, "2 item(s) - $1,204.00" after the update, "0 item(s) - $0.00" after the removal (`TC-12` expected results 1–2, `TC-03` expected result 3, `AC-01`/`AC-02`/`AC-03`).

## Actual Result

- The header shows only a cart icon with a badge reading **"0"** in every state (1 unit, 2 units, empty). The header text is "… Search 0 Shop by Category …" — no "item(s)" text exists in the header.
- Technical: the header markup is static — `<a href="…route=checkout/cart" title="Shopping Cart" class="pg-cart"><i class="fas fa-shopping-cart"></i><span>0</span></a>`. The cart page script refreshes the summary with `$('#cart').load('index.php?route=common/cart.info')`, and that endpoint does return "1 item(s) - $602.00", but the page has **no `#cart` element**, so the summary is never rendered. In addition the cart page throws `Uncaught TypeError: $(...).observe is not a function` at the `$('#shopping-cart').observe(...)` call, which appears to be the trigger for that refresh — possibly related; not confirmed.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-header-badge-zero-with-item.png` (cart holding MacBook, header badge "0"), `BUG-02-header-after-update-qty2.png` (2 units in cart, badge still "0"), `BUG-02-header-after-removal.png`, `BUG-02-recording.avi` — local: `TestRuns/PRAC-26/20261208-174905/jira-attachments/` (copied from `TC-12/`)
- **Console / Network Logs:** files `BUG-02-console.log`, `BUG-02-network.log` (same folder, copied from `TC-12/`). `BUG-02-console.log`: `uncaught exception: TypeError: $(...).observe is not a function` on the cart page (on load and again after the removal) — **possibly related; not confirmed**: it is thrown at the call that appears to trigger the header-cart refresh, but the missing `#cart` element alone already explains the symptom. Also 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page and Bootstrap "more than one instance per element" tooltip warnings — **unrelated**. `BUG-02-network.log`: only the 3 logo 404s.
