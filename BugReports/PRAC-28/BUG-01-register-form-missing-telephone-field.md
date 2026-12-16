# Bug Report

**Bug ID:** PRAC-108

**Title:** Account registration: Register Account form has no Telephone field, so phone number and country-code validation are missing

**Reporter:** User

**Date:** 2026-12-08

**Severity:** High

**Priority:** P2

**Related:** Story PRAC-28 · `TC-03`, `TC-08` (test Telephone itself); `TC-01`, `TC-02`, `TC-04` to `TC-07`, `TC-09` to `TC-15` and the new `TC-17` to `TC-21` also fill it and are blocked at the Telephone step (no Jira sub-tasks exist) · related: PRAC-109 (Password Confirm missing from the same form)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-28/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/

## Description

The Register Account form has no Telephone field. New customers cannot enter a phone number, and the "Enter valid phone number with country code!" validation required by `AC-03` cannot happen. The `AC-01` registration flow (First Name, Last Name, E-Mail, Telephone, Password, Password Confirm) cannot be completed as specified.

Severity High (PRAC-109 is Medium): here the store collects no phone number at all and the `AC-03` check cannot run, whereas PRAC-109 only drops a second entry of a value the visitor still types once.

This looks like a regression from a form/platform change (the form now uses OpenCart 4 markup: toggle switches, a "Continue" button). This is not verified with the team. The test-data table in `TestCases/PRAC-28-test-cases.md` recorded the field and the `AC-03` message as confirmed on the live form when the cases were written; since the 2026-12-09 revision it says that no longer holds.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register (or My account → Register).
2. Look at the "Your Personal Details" section and scroll down to the "Continue" button.
3. Look for a "Telephone" field anywhere on the form.

## Expected Result

- The form has a Telephone input. The visitor fills it in as part of registration (`AC-01`, `TC-01` step 4).
- A telephone value without a country code (e.g. "07911123456") shows "Enter valid phone number with country code!" on submit (`AC-03`, `TC-03`).

## Actual Result

- There is no Telephone field. The form shows only: Your Personal Details (First Name, Last Name, E-Mail), Your Password (Password), Newsletter (Subscribe toggle), the "I have read and agree to the Privacy Policy" toggle and a "Continue" button.
- Technical: `#content form` holds exactly 4 text-type inputs (`#input-firstname`, `#input-lastname`, `#input-email`, `#input-password`). No element has the label, placeholder or name "Telephone". The runner's "Telephone" lookup times out after 10 s on every attempt (3 runs plus the repro).
- Submitting the form without a telephone succeeds: "Your Account Has Been Created!" is shown (exploratory probe). Accounts are created with no phone number at all.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-register-form-no-telephone.png` (whole form, no Telephone, decisive), `BUG-01-TC-01-step-04-telephone-missing.png`, `BUG-01-repro-form.png`, `BUG-01-account-created-without-telephone.png`, `BUG-01-TC-01-recording.avi`, `BUG-01-repro-recording.avi`. Local: `TestRuns/PRAC-28/20261208-174905/jira-attachments/` (sources: `TestRuns/PRAC-28/20261208-174905/TC-16/final.png`, `TestRuns/PRAC-28/20261208-174905/TC-01/`, `TestRuns/PRAC-28/20261208-174905/repro/BUG-01/`, `TestRuns/PRAC-28/20261208-174905/probe/P-01/final.png`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log`. No console errors or warnings and no failed network requests, so nothing relevant.
