# Bug Report

**Bug ID:** PRAC-109

**Title:** Account registration: Register Account form has no Password Confirm field, so a mistyped password is not caught

**Reporter:** User

**Date:** 2026-12-08

**Severity:** Medium

**Priority:** P2

**Related:** Story PRAC-28 · `TC-10`, `TC-11` (test Password Confirm itself); `TC-01` to `TC-09`, `TC-12` to `TC-15` and the new `TC-17` to `TC-21` also fill it (`TC-03` and `TC-08` were the runs blocked at the Password Confirm step; no Jira sub-tasks exist) · related: PRAC-108 (Telephone missing from the same form)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-28/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/

## Description

The Register Account form asks for the password only once and has no Password Confirm field. A visitor who mistypes a password still gets an account, but then cannot log in with the password they meant to set. `AC-01` requires a Password Confirm field.

Priority P2 with Severity Medium: registration still works, but every new account is created without the confirmation `AC-01` asks for, on the store's main sign-up flow, so it should be fixed with PRAC-108 rather than left for later.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Scroll to the "Your Password" section.
3. Look for a "Password Confirm" field below "Password".

## Expected Result

- The "Your Password" section has both Password and Password Confirm inputs. The visitor fills in both (`AC-01`, `TC-01` step 6). A mismatch blocks registration (`TC-11`) and an empty Password Confirm is flagged as required (`TC-10`).

## Actual Result

- The "Your Password" section contains only "Password". It is followed directly by Newsletter (Subscribe toggle), the Privacy Policy toggle and "Continue".
- Technical: `#content form` contains exactly one `input[type=password]` (`#input-password`). No element has the label or placeholder "Password Confirm", and the runner's lookup times out after 10 s on every attempt.
- Submitting with a single password succeeds: "Your Account Has Been Created!" is shown (exploratory probe), so the password is never confirmed.
- Workaround: "Forgotten Password" can recover an account with a mistyped password. This was not verified, because it needs a real inbox.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-register-form-no-password-confirm.png` (whole form, decisive), `BUG-02-TC-08-password-confirm-missing.png`, `BUG-02-repro-form.png`, `BUG-02-account-created-without-password-confirm.png`, `BUG-02-TC-08-recording.avi`, `BUG-02-repro-recording.avi`. Local: `TestRuns/PRAC-28/20261208-174905/jira-attachments/` (sources: `TestRuns/PRAC-28/20261208-174905/TC-16/final.png`, `TestRuns/PRAC-28/20261208-174905/TC-08/`, `TestRuns/PRAC-28/20261208-174905/repro/BUG-02/`, `TestRuns/PRAC-28/20261208-174905/probe/P-01/final.png`)
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log`. No console errors or warnings and no failed network requests, so nothing relevant.
