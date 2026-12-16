# Bug Report

**Bug ID:** PRAC-101

**Title:** Product page: quantity field accepts non-numeric text such as "abc"

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Low

**Priority:** P4

**Related:** Story PRAC-3 · `TC-11` (PRAC-52) (inferred case, no AC behind it)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The quantity field on the product page is a plain text input, so letters can be typed into it and are kept. A shopper can enter an invalid quantity without any immediate feedback.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 (`Apple Cinema 30"`).
2. Select "Large (+$20.00)" in the "Size" dropdown.
3. Clear the quantity field (default "2").
4. Type "abc" into the quantity field and observe its value.

## Expected Result

- The field is numeric-only: the letters are rejected and the field stays empty (`TC-11`).

## Actual Result

- The field holds "abc" (input type is `text`, no numeric restriction).
- Not verified here: what happens if "Add to Cart" is then clicked (the case file notes the server does not validate quantity).
- Reproduced in 3 runs. No console errors; no failed network requests.
- `TC-11` was revised on 2026-12-09 to the live "Large (+$20.00)" option; in the revised run (`TestRuns/PRAC-3/20261209-revised/`) it fails on this bug (the field holds "abc").

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-05-quantity-abc.png`, `BUG-05-recording.avi` — local: `TestRuns/PRAC-3/20261208-174905/bug-repro/BUG-05/`, `supplemental/SUP-11/`; copies in `TestRuns/PRAC-3/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-05-console.log`, `BUG-05-network.log` — no console errors, no failed requests (none relevant).
