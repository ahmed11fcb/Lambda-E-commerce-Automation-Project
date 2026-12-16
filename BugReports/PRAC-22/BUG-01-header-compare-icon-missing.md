# Bug Report

**Bug ID:** PRAC-104

**Title:** Header: Compare icon linking to the product comparison page is missing

**Reporter:** User

**Date:** 2026-12-09

**Severity:** Medium

**Priority:** P3

**Related:** Story PRAC-22 · `TC-01` (PRAC-76), `TC-12` (PRAC-87)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-22/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The store header no longer has a Compare icon. Shoppers have no one-click way from any page to their comparison list. The test data verified on 2026-09-11 records it as `aria-label="Compare"` linking to `route=product/compare`.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/ and wait for the page to load.
2. Look at the icon group at the right of the header search bar (next to the heart, user and cart icons).
3. Observe that there's no Compare icon to click.

## Expected Result

- The header shows a Compare icon. Clicking it opens the "Product Comparison" page (`AC-01`, `TC-01`, `TC-12`; case-file Open question 1 records the icon as present).

## Actual Result

- The header icon group holds only "Wish List" (heart), "My Account" (user) and "Shopping Cart" (cart, count 0). There is no Compare icon, so a shopper cannot open the comparison list from the header.
- Technical: the test runner stopped `TC-01` and `TC-12` with "No visible element" for `header a[aria-label='Compare']` / `a[title='Compare']`. The served header HTML (`div.pg-hdr-icons`) has exactly three links: `account/wishlist`, `account/account`, `checkout/cart`. No element on the page has `aria-label`/`title` "Compare".
- Workaround (verified): the compare page is still reachable via the Mega-nav "AddOns > Compare Products" dropdown link, or via the "Product Compare (N)" button in the toast shown after adding a product.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-header-without-compare-icon.png`, `BUG-01-recording.avi`. Local: `TestRuns/PRAC-22/20261208-174905/jira-attachments/` (source: `TestRuns/PRAC-22/20261208-174905/TC-01/`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log`. Only 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) that occur on every page: **unrelated**. No JavaScript errors.
