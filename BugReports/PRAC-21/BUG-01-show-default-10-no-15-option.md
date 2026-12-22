# Bug Report

**Bug ID:** PRAC-103

**Title:** Category listing: "Show" page-size dropdown defaults to 10 and offers no "15" option

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P3

**Related:** Story PRAC-21 · `TC-02` (PRAC-67), `TC-03` (PRAC-68), `TC-08` (PRAC-73) · also fails `TC-22`, `TC-23`, `TC-24`, `TC-25` (pagination built on 10 per page: 8 pages, not 5; SpecFlow run 2026-12-21)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-21/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

The page-size ("Show") dropdown on category listings now defaults to 10 products and its options are 10 | 25 | 50 | 75 | 100 — the "15" default required by the story is gone. The default listing therefore paginates as 8 pages instead of 5, and a shopper cannot choose 15 per page.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18 ("Laptops") and wait for the page to load.
2. Look at the value shown in the "Show" dropdown next to "Sort By".
3. Open the "Show" dropdown and read its options.
4. Click page number "3" in the pagination control below the grid.
5. Observe the result summary beside the pagination control.

## Expected Result

- "Show" defaults to 15 (`TC-08` precondition) and offers 15 among its options, so "Items Per Page" can be changed from 15 to 50 (`AC-02`, `TC-02`); with 15 per page the 75-product listing has 5 pages and page 3 reads "Showing 31 to 45 of 75 (5 Pages)" (`TC-03`).

## Actual Result

- "Show" displays "10"; its options are "10", "25", "50", "75", "100" — the Show dropdown has no "15" option, so a shopper cannot pick 15 per page.
- Technical: the test runner's attempt to select "15" (`TC-02`, `TC-08` precondition) stopped with `Cannot locate element with text: 15`.
- Page 1 reads "Showing 1 to 10 of 75 (8 Pages)" with page links 1–8; after clicking "3" the summary reads "Showing 21 to 30 of 75 (8 Pages)".
- Other page sizes work: "50" gives "Showing 51 to 75 of 75 (2 Pages)" on page 2 (`TC-07`, `TC-10` passed). Workaround: pick another page size.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-show-dropdown-10.png` (category page on load, "Show" = 10), `BUG-01-page3.png` (page 3 after the click; the summary text is below the fold and quoted from the run report), `BUG-01-select-15-error.png` (`TC-02` precondition: selecting "15" fails, "Show" = 10), `BUG-01-recording.avi` — local: `TestRuns/PRAC-21/20261208-174905/jira-attachments/` (copied from `TestRuns/PRAC-21/20261208-174905/TC-03/` and `TC-02/`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` — none relevant: 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) on every page load — **unrelated**; no JavaScript errors.
