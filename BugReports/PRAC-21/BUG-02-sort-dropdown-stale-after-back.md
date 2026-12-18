# Bug Report

**Bug ID:** Draft BUG-02

**Title:** Category listing: after browser Back from a sorted listing, the "Sort By" dropdown still shows the previous sort while the grid is unsorted

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** Low (a control shows the wrong state; the grid itself is correct)

**Priority:** P4 (follows severity)

**Related:** Story PRAC-21 · `TC-28` (not yet published) · `AC-01` · Open question 2 (each sort choice is a full page navigation)

## Environment

- **OS & Version:** Microsoft Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

After sorting a category listing and pressing the browser Back button, the product grid returns to its unsorted order but the "Sort By" dropdown keeps showing the sort that was just left. The control misreports the order the shopper is looking at. (Not verified: whether re-selecting the shown sort then still triggers a navigation, since the dropdown's value would not change.)

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18 (Laptops). "Sort By" shows "Default"; the first five tiles are HTC Touch HD, Palm Treo Pro, Canon EOS 5D, Nikon D300, iPod Touch.
2. Select "Name (A - Z)" in the "Sort By" dropdown (the page reloads and the grid starts with several "Apple Cinema 30"" tiles).
3. Click the browser Back button (the page reloads).
4. Observe the first five tiles and the "Sort By" dropdown.

## Expected Result

- The grid shows the unsorted order noted in step 1 and the "Sort By" dropdown shows "Default", matching that grid order (`TC-28`, `AC-01`).

## Actual Result

- The grid is back to the unsorted order: HTC Touch HD, Palm Treo Pro, Canon EOS 5D, Nikon D300, iPod Touch, on `index.php?route=product/category&path=18` (correct).
- The "Sort By" dropdown shows "Name (A - Z)" (selected option of `#input-sort`), not "Default".
- Reproduced 2026-12-17 in a headed run and in the 2026-12-17 SpecFlow run (scenario "Going back after sorting shows the unsorted grid and the matching dropdown": expected "Default", but was "Name (A - Z)").
- Likely cause (not verified): the browser restores the `<select>`'s last value when the page comes back from history, and the page does not re-sync it to the URL (for example `autocomplete="off"` on the select, or resetting it on `pageshow`). Whether the "Show" dropdown behaves the same way was not checked.
- Workaround: none verified (a page reload was not tried).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-before-sort-default.png` (step 1), `BUG-02-after-sort-name-a-z.png` (step 2), `BUG-02-after-back-dropdown-name-a-z.png` (step 4: unsorted grid, dropdown "Name (A - Z)"), `BUG-02-recording.avi` — local: `TestRuns/PRAC-21/20261217-bug-repro/` (runner case `TC-28`; see `report.md`)
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` — none relevant. The only entries are the three brand-logo 404s (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) seen on every page, which are unrelated.
