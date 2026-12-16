# Bug Report

**Bug ID:** PRAC-98

**Title:** Product options: main product price does not change when a Size option with a surcharge or reduction is selected

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P2 — Medium because the cart still shows the price actually charged (easy workaround); P2 because the wrong price sits on the product page of the purchase flow, which every shopper sees.

**Related:** Story PRAC-3 · `TC-03` (PRAC-44), `TC-07` (PRAC-48), `TC-08` (PRAC-49), `TC-09` (PRAC-50) · see also PRAC-99 (option labels)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

On the product page, selecting a "Size" option that carries a surcharge (e.g. "Large (+$20.00)") or a reduction (e.g. "Small (-$15.20)") leaves the main price unchanged at the base $122.00. Shoppers cannot see what they will pay for the configuration they chose until they open the cart.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 (`Apple Cinema 30"`). Note the main price $122.00.
2. In "Available Options", select "Large (+$20.00)" in the required "Size" dropdown and wait 3 seconds.
3. Scroll to the main price and observe it.
4. Reload the page; the main price reads $122.00 again.
5. Select "Small (-$15.20)" in the "Size" dropdown and wait 3 seconds.
6. Scroll to the main price and observe it.

## Expected Result

- The displayed main product price updates dynamically to reflect the option (`AC-03`): after step 3 it reads **$142.00** ($122.00 + $20.00, `TC-03`); after step 6 it reads **$106.80** ($122.00 − $15.20, `TC-07`).
- Related expectations: `TC-08` (switching "Large (+$20.00)" → "Small (+$14.00)" gives $136.00) and `TC-09` (back to $122.00 on the placeholder).

## Actual Result

- The main price stays at "$122.00" after selecting "Large (+$20.00)" and after selecting "Small (-$15.20)"; the page shows no price change at all.
- The surcharge is applied only in the cart (Large → unit price $140.00 in the cart), so the product page under-states or over-states the price the shopper will pay.
- Reproduced in 3 runs (supplemental run, its re-run, and the bug-repro run). No console errors; no failed network requests.
- The cases were revised on 2026-12-09 to the live labels. In the revised run (`TestRuns/PRAC-3/20261209-revised/`) `TC-03` and `TC-07` fail on this bug (price stays $122.00), and `TC-08`/`TC-09` end in Error because their precondition price $142.00 is never reached.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-price-after-large-selected.png` (price $122.00 with Large selected), `BUG-01-option-selected.png`, `BUG-01-price-after-reduction-selected.png`, `BUG-01-recording.avi` — local: `TestRuns/PRAC-3/20261208-174905/bug-repro/BUG-01/`, `supplemental/SUP-03/`, `supplemental/SUP-07/`; copies in `TestRuns/PRAC-3/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` — no console errors, no failed requests (none relevant).
