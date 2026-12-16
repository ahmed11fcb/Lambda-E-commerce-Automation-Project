# Bug Report

**Bug ID:** PRAC-110

**Title:** Forgotten Password: confirmation after a reset request shows the raw language key "text_success"

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Low

**Priority:** P3

**Related:** Story PRAC-29 · `TC-03` (no sub-task)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-29/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

After a customer submits a password-reset request for a registered e-mail address, the store returns to the Login page with a green confirmation whose text is the untranslated language key "text_success". The customer is not told that a reset e-mail was sent or what to do next. Priority raised to P3 (above cosmetic) because this is the only feedback in the account-recovery flow.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name `QA`, Last Name `Runner`, a new generated E-Mail such as `qa.runner.prac29.r2rku234@example.com` (the pattern used in the 2026-12-08 run; generate a new address each time) and Password `Qa!Runner2026x`.
3. Switch on the "I have read and agree to the Privacy Policy" toggle.
4. Click "Continue".
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/logout to log out.
6. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/login.
7. Click the "Forgotten Password" link.
8. Enter the e-mail address registered in step 2 in the "E-Mail Address" field.
9. Click the "Continue" button.
10. Observe the alert shown on the Login page.

## Expected Result

- "The reset request is accepted and a plain-language confirmation is shown — not a raw key such as `text_success`" (`TC-03` expected result, revised 2026-12-14; covers `AC-03`). The exact confirmation wording (for example that a reset e-mail was sent) is still open — Open question 2 of `TestCases/PRAC-29-test-cases.md`.

## Actual Result

- The Login page shows a green success alert reading exactly **"text_success"**.
- Technical: `POST index.php?route=account/forgotten.confirm` returns `{"redirect": "…route=account/login"}`; the login page then renders `<div class="alert alert-success alert-dismissible">… text_success …</div>` — the language string for the forgotten-password success message is missing. Not verified: whether the reset e-mail itself is sent (no inbox available — manual-only).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-text-success-alert.png` (Login page after the reset request), `BUG-01-forgotten-form-filled.png`, `BUG-01-recording.avi` — local: `TestRuns/PRAC-29/20261208-174905/jira-attachments/` (copied from `TC-03/`)
- **Console / Network Logs:** files `BUG-01-console.log`, `BUG-01-network.log` (same folder, copied from `TC-03/`) — only 3 × HTTP 404 for brand logos (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) on every page load — **unrelated**; no JavaScript errors.
