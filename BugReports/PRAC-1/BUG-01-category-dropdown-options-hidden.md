# Bug Report

**Bug ID:** [PRAC-94](https://your-domain.atlassian.net/browse/PRAC-94) (local draft BUG-01)

**Title:** Header search: category dropdown options are not visible when the dropdown is opened

**Reporter:** User

**Date:** 2026-12-08

**Severity:** High

**Priority:** P2

**Related:** Story PRAC-1 · `TC-02` (PRAC-6), `TC-07` (PRAC-11), `TC-11` (PRAC-15) · blocks verification of PRAC-95

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300 (build 26300)
- **Browser / App Version:** Chrome 158.0.8127.108
- **Device / Screen Resolution:** Desktop, 1920×1200 display at 125% scaling — browser maximised, viewport 1536×770 CSS px
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

Clicking the "All Categories" dropdown in the header search bar opens it, but its category options render behind the navigation bar and banner, so nothing appears and no category can be chosen. Shoppers cannot narrow a header search by category, which is the core of `AC-02` of PRAC-1.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/ on a desktop browser and wait for the page to finish loading.
2. In the header search bar, click the "All Categories" dropdown.
3. Observe the area below the dropdown and try to select "Laptops & Notebooks".

## Expected Result

- A list of categories (Desktops, Laptops & Notebooks, Components, …) appears below the dropdown and the shopper can select one to restrict the search (`AC-02`, `TC-02`).

## Actual Result

- Nothing appears. The page stays unchanged and no category can be selected; clicking where "Laptops & Notebooks" should be lands on the "Home" navigation link instead.
- Technical: the button reports `aria-expanded="true"` and the menu `ul.dropdown-menu.show` contains all 8 options with `display: block; visibility: visible`, but at each option's position `document.elementFromPoint` returns the nav link `a.pg-nav-link` — the menu is stacked underneath the navigation bar / hero banner (z-index/overflow).
- Partial workaround: the "Search Criteria" category select on the results page does apply a category (URL gets `category_id=18`). Not verified: a search for "iPhone" in Laptops & Notebooks there still returned products — needs investigation against the catalogue.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-dropdown-open.png` (state after clicking the dropdown), `BUG-01-recording.avi` (attached in Jira) — local: `TestRuns/PRAC-1/20261208-162820-bug-repro/jira-attachments/` (renamed copies of the files in `BUG-01/`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` — 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) on every page load — **unrelated** to this bug; no JavaScript errors or exceptions.
