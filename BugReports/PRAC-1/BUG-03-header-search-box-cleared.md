# Bug Report

**Bug ID:** [PRAC-96](https://your-domain.atlassian.net/browse/PRAC-96) (local draft BUG-03)

**Title:** Header search: search term is cleared from the header search box on the results page

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Low

**Priority:** P3 — one level above Low severity's usual P4 because it affects every search made from the header, a highly visible flow.

**Related:** Story PRAC-1 · `TC-10` (PRAC-14)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300 (build 26300)
- **Browser / App Version:** Chrome 158.0.8127.108
- **Device / Screen Resolution:** Desktop, 1920×1200 display at 125% scaling — browser maximised, viewport 1536×770 CSS px
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

After searching from the header, the results page shows the header search box empty (placeholder "Search For Products") instead of the term just searched. Shoppers lose the context of their search and must retype it to refine it from the header.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/.
2. Enter "iMac" in the header search box.
3. Click the "Search" button.
4. On the results page ("Search - iMac"), look at the header search box.

## Expected Result

- The header search box on the results page still contains "iMac" (`TC-10`). Note: `TC-10` is an inferred case — no acceptance criterion of PRAC-1 requires the term to be kept.

## Actual Result

- The header search box is empty and shows the placeholder "Search For Products" (value `""`).
- The search itself works: the page heading reads "Search - iMac" and the "Search Criteria" box in the page body contains "iMac" — only the header box loses the term.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-03-results-page.png`, `BUG-03-recording.avi` (attached in Jira) — local: `TestRuns/PRAC-1/20261208-162820-bug-repro/jira-attachments/` (renamed copies of the files in `BUG-03/`)
- **Console / Network Logs:** `BUG-03-console.log`, `BUG-03-network.log` — 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `nikon.png`, `hp.png`) on every page load — **unrelated** to this bug; no JavaScript errors or exceptions.
