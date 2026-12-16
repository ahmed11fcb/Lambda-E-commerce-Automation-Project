# Bug Report

**Bug ID:** [PRAC-95](https://your-domain.atlassian.net/browse/PRAC-95) (local draft BUG-02)

**Title:** Header search: category dropdown has no "All Categories" option to clear a selected category

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Low

**Priority:** P3 — one level above Low severity's usual P4 because the gap sits in the header search bar, a highly visible flow on every page.

**Related:** Story PRAC-1 · `TC-11` (PRAC-15) · depends on PRAC-94 (dropdown options are currently not visible at all)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300 (build 26300)
- **Browser / App Version:** Chrome 158.0.8127.108
- **Device / Screen Resolution:** Desktop, 1920×1200 display at 125% scaling — browser maximised, viewport 1536×770 CSS px
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The header category dropdown offers only the 8 specific categories; "All Categories" exists only as the button's initial label, not as a selectable option. Once a shopper picks a category there is no way back to an unrestricted search except reloading the page.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/ and wait for the page to finish loading.
2. In the header search bar, click the "All Categories" dropdown.
3. Observe the list of options (in the page source, since PRAC-94 hides the list on screen).

## Expected Result

- The list includes an "All Categories" option, and selecting it searches across every category (`AC-02`; `TC-11`, which traces to `AC-02`).

## Actual Result

- The dropdown contains exactly 8 options — Desktops, Laptops & Notebooks, Components, Tablets, Software, Phones & PDAs, Cameras, MP3 Players — and no "All Categories" option (0 matches).
- Note: confirmed from the page's DOM because PRAC-94 prevents the list from being seen; re-check visually once PRAC-94 is fixed.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-dropdown-open.png`, `BUG-02-recording.avi` (attached in Jira) — local: `TestRuns/PRAC-1/20261208-162820-bug-repro/jira-attachments/` (renamed copies of the files in `BUG-02/`)
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` — 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) on every page load — **unrelated** to this bug; no JavaScript errors or exceptions.
