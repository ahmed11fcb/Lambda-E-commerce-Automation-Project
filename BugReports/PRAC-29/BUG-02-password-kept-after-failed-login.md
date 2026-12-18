# Bug Report

**Bug ID:** Draft BUG-02

**Title:** Login: the Password field keeps the typed password after a failed login attempt

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** Low (minor security/usability issue; the password stays masked)

**Priority:** P4 (follows severity; the expectation is an inferred case, pending a product decision)

**Related:** Story PRAC-29 · `TC-19` (no sub-task) · ⚠ needs a product decision: `TC-19` is an `inferred` case (no acceptance criterion requires the field to be cleared)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed run)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

After a login attempt fails, the Login page shows the "Warning: No match for E-Mail Address and/or Password." alert but leaves the wrong password in the masked Password field. Anyone who uses the browser next can resubmit it or read it out of the field (for example with developer tools); the customer also has to clear the field by hand before retyping.

No acceptance criterion of PRAC-29 asks for the field to be cleared. `TC-19` was inferred as a security/state check (Traceability in `TestCases/PRAC-29-test-cases.md`), so the team must decide whether this is a defect or accepted behaviour; it is filed with `needs-product-decision`.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/login.
2. In "Returning Customer", enter `notregistered.du7qdjp8@example.com` (any unregistered address) in the "E-Mail Address" field.
3. Enter "WrongPassword123!" in the "Password" field.
4. Click the "Login" button.
5. When the "Warning: No match for E-Mail Address and/or Password." alert appears, observe the "Password" field.

## Expected Result

- The "Password" field is empty after the failed attempt (`TC-19` expected result). The basis is an inferred case, not an AC; see Description.

## Actual Result

- The alert "Warning: No match for E-Mail Address and/or Password." is shown and the customer stays on `route=account/login`, but the "Password" field still holds the typed value: its `value` reads "WrongPassword123!" (17 masked dots on screen). Reproduced with an unregistered address (`TC-19`) and with a freshly registered address `qa.runner.prac29.du7qdjp8@example.com` (`TC-19-registered`).
- Technical (inferred, not verified): the login is submitted by AJAX, so the page is not reloaded and the form fields keep their values; nothing resets `#form-login #input-password` after the error response.
- The E-Mail field also keeps its value, which `TC-09` expects.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-password-kept-registered-email.png`, `BUG-02-password-kept-unregistered-email.png`, `BUG-02-recording.avi` — local: `TestRuns/PRAC-29/20261217-bug-repro/` (sources: `TC-19/step-05.png`, `TC-19-registered/step-05.png`, `TC-19-registered/recording.avi`). Also seen in the SpecFlow run 2026-12-17 (`SpecFlowSeleniumTests/bin/Debug/net10.0/TestEvidence/20261217-113301/020-The-password-field-is-emptied-after-a-failed-login-attempt/failure.png`).
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` — none relevant; only the three brand-logo 404s (htc, hp, nikon) seen on every page, which are unrelated.
- Jira duplicate search not done: the Jira connector was unavailable on 2026-12-17. No local report covers this symptom.
