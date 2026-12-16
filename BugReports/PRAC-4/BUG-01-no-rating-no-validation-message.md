# Bug Report

**Bug ID:** PRAC-102

**Title:** Product reviews: submitting the review form without a star rating shows no validation message

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P2 — Medium because selecting a rating is an easy workaround; P2 because the shopper gets no feedback at all on a public form and `AC-03` explicitly requires a warning.

**Related:** Story PRAC-4 · `TC-03` (PRAC-55), `TC-13` (PRAC-65)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the reproduction run's Browser row; headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

When a customer clicks "Continue" on the review form without choosing a star rating, nothing visible happens: no warning asks for a rating, no success message appears, and the form stays as it was. The customer gets no feedback on why the review was not posted, which is exactly the case `AC-03` of PRAC-4 requires an explicit warning for. When other fields are also invalid, their warnings are suppressed too, so the form gives no feedback at all.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 (`Apple Cinema 30"`).
2. Click the "Write a review" link under the product title (opens the "Reviews" tab with the review form).
3. Enter "QA Bot" in "Your Name".
4. Enter "Automated test review. Please ignore this entry." in "Your Review".
5. Leave all five rating radio buttons (Bad … Good) unselected.
6. Click "Continue" and observe the form and the top-right alert area.

## Expected Result

- A validation warning asking the customer to select a rating is displayed, and the review is not submitted (`AC-03`; `TC-03` expects "Warning: Please select a review rating!").
- When the name and review text are invalid as well (empty name, text "x", no rating), `TC-13` expects exactly one alert, reading "Warning: Please select a review rating!". Its wording and the one-message precedence are not yet confirmed for the redesigned per-field form (Open question 3 in `TestCases/PRAC-4-test-cases.md`), but some warning must be shown either way.

## Actual Result

- No message of any kind appears — no rating warning, no success alert, no field highlight. The form is unchanged; screenshots taken ~0.3 s and ~1 s after the click and at 3 s show the same state.
- With an empty name, text "x" and no rating, no warning appears either, although the same empty name or short text with a rating selected do produce field warnings ("Review Name must be between 3 and 25 characters!", "Review Text must be between 25 and 1000 characters!").
- Technical: an empty `#error-rating` container exists under the rating row; the page contains no element with "rating" warning text after submit. No console errors; no failed (HTTP ≥ 400) requests. Not verified: whether the review is stored server-side.
- Workaround: select a rating before clicking "Continue".
- Reproduced in 3 runs (initial run, re-run of `TC-03`/`TC-13`, and a quick-capture repro).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-no-rating-after-submit.png` (state 3 s after "Continue"), `BUG-01-no-rating-0.3s-after-click.png` (quick capture), `BUG-01-all-invalid-no-message.png` (`TC-13` state), `BUG-01-recording.avi` — local: `TestRuns/PRAC-4/20261208-174905/TC-03/`, `TC-13/`, `bug-repro-quick-capture/Q1/`; copies in `TestRuns/PRAC-4/20261208-174905/jira-attachments/`
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log` — no console errors or warnings, no failed network requests (none relevant).
