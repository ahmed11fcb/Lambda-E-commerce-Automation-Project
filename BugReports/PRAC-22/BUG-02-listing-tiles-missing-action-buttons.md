# Bug Report

**Bug ID:** PRAC-105

**Title:** Product listing: product tiles have no "Compare this Product" / "Add to Wish List" action buttons

**Reporter:** User

**Date:** 2026-12-09

**Severity:** Medium

**Priority:** P2

**Related:** Story PRAC-22 · `TC-03` (PRAC-78), `TC-07` (PRAC-82), `TC-08` (PRAC-83), `TC-09` (PRAC-84) · Story PRAC-30 `TC-01`, `TC-14` (no sub-task keys)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-22/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

Product tiles on listing pages show only image, name, price and description. The hover action bar with "Compare this Product" and "Add to Wish List" is gone, so shoppers must open each product page to compare or save it. Priority is P2 because it affects every listing page (category, search, home modules) and two stories.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&limit=100 ("Laptops").
2. Scroll to the "MacBook" tile and hover the mouse over it.
3. Observe the tile: look for the "Compare this Product" (arrows) and "Add to Wish List" (heart) controls.

## Expected Result

- Hovering a tile shows its action bar, including "Compare this Product" (`title="Compare this Product"`, verified on the live store 2026-09-11 per the PRAC-22 test data). Clicking it adds the product and raises the "Product Compare (N)" toast (`AC-02`, `TC-03`). PRAC-30 `AC-01` / `TC-01` likewise expect "Add to Wish List" from a listing page, and PRAC-30 `TC-14` (added 2026-12-14, not yet run) clicks it on the "Laptops" listing.

## Actual Result

- The hovered tile gets a light highlight only. No action buttons appear, so a shopper cannot add the product to the comparison list or the wish list from the listing.
- Technical: the test runner stopped `TC-03`, `TC-07`, `TC-08`, `TC-09` (PRAC-22) and `TC-01` (PRAC-30) with "No visible element" for the tile's Compare / Wish List control. The served HTML for the category page, the search results page (`route=product/search&search=iMac`) and the homepage has no `compare.add`, `wishlist.add` or `title="Compare this Product"` / `"Add to Wish List"` inside any `div.product-thumb`. Each tile is a `<form data-oc-toggle="ajax">` with hidden `product_id`/`quantity` and no buttons.
- Workaround (verified): both buttons still exist on the product detail page and work there. Compare: duplicate guard and 4-product cap behave as designed.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-macbook-tile-hovered-no-actions.png`, `BUG-02-recording.avi`. Local: `TestRuns/PRAC-22/20261208-174905/jira-attachments/` (source: `TestRuns/PRAC-22/20261208-174905/TC-03/`)
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log`. Only the 3 brand-logo HTTP 404s seen on every page: **unrelated**. No JavaScript errors.
