# Bug Report

**Bug ID:** PRAC-97

**Title:** Category listing: product filter sidebar (Price, Availability, Manufacturer) is missing from category pages

**Reporter:** User

**Date:** 2026-12-08

**Severity:** High

**Priority:** P2

**Related:** Story PRAC-2 · `TC-01` (PRAC-31), `TC-02` (PRAC-32), `TC-03` (PRAC-33), `TC-04` (PRAC-34), `TC-05` (PRAC-35), `TC-06` (PRAC-36), `TC-07` (PRAC-37), `TC-08` (PRAC-38), `TC-09` (PRAC-39), `TC-10` (PRAC-40), `TC-11` (PRAC-41)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-2/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

The "Laptops" category page (`path=18`, called "Laptops & Notebooks" in the story) no longer shows the left filter sidebar at all — there is no price range slider/inputs, no "In stock" / "Out Of Stock" availability checkboxes and no manufacturer checkboxes. Shoppers cannot narrow a 75-product listing by price, availability or brand, so the whole faceted-filtering feature of PRAC-2 is unavailable from the UI.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18 ("Laptops") on a desktop browser (viewport wider than 992 px) and wait for the page to load.
2. Look at the left column below the category list.
3. Scroll down the page to its footer.
4. Observe whether a filter sidebar (Price, Availability, Manufacturer) appears.

## Expected Result

- A "Filter" sidebar is shown on the category page with a Price range (slider + min/max inputs), Availability ("In stock", "Out Of Stock") and Manufacturer (e.g. "Apple", "Hewlett-Packard") filters; checking "In stock" reloads the grid with only matching products. Sources — Price and Availability: `AC-01`, `AC-02` (`TC-01`, `TC-02`); Manufacturer: `TC-09`, `TC-11` (inferred, no AC).

## Actual Result

- The left column only contains the category list ("Desktops (75)", "Laptops (75)", "- Macs (75)", "- Windows (75)", "Components (75)" … "MP3 Players (75)"). No Price, Availability or Manufacturer filter is rendered anywhere on the page, so "In stock" cannot be checked.
- Run result: in the 2026-12-08 run, 10 of the 11 PRAC-2 cases ended in Error at their first filter interaction because no filter control exists; `TC-01` first errored on a 60 s WebDriver timeout (shared machine) and, re-run alone (`rerun-TC-01/`), ended in the same Error. The 2026-12-09 re-run (`TestRuns/PRAC-2/20261209-revised/`) gave the same 11 Errors.
- Technical: the runner reports `No visible element for xpath=//div[@id='mz-filter-0']//…//label[normalize-space()='In stock'] after 10s` (`TC-02`). The DOM holds no `#mz-filter-0` / `#mz-filter-1` module and no `input[name^='mz_fp']` (checked including hidden elements); the Tablets category (`path=57`) has no filter checkboxes either. The filter back end still answers a hand-typed URL — `…&path=18&mz_fp=500-1000&limit=100` returns "Showing 1 to 7 of 7 (1 Pages)" — so only the sidebar UI is missing (observed by direct URL probe, not a user-reachable workaround).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-in-stock-step.png` (state when "In stock" should be checked — no sidebar), `BUG-01-category-page.png` (category page on load), `BUG-01-recording.avi` — local: `TestRuns/PRAC-2/20261208-174905/jira-attachments/` (copied from `TestRuns/PRAC-2/20261208-174905/TC-02/`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` — none relevant: 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) on every page load and 2 × `net::ERR_CONNECTION_CLOSED` for Font Awesome webfonts from cdnjs — **unrelated**; no JavaScript errors.
