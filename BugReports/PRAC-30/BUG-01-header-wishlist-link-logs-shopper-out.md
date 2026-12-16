# Bug Report

**Bug ID:** PRAC-111

**Title:** Header: "Wish List" icon logs a signed-in shopper out with "Invalid token session"

**Reporter:** User

**Date:** 2026-12-09

**Severity:** High

**Priority:** P1

**Related:** Story PRAC-30 · `TC-03`, `TC-08` (no sub-task keys) · same root cause as PRAC-112 (PRAC-30)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-30/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

A signed-in shopper who clicks the heart (Wish List) icon in the header gets the login page and "Warning: Invalid token session. Please login again!" instead of their wishlist, and is logged out. The wishlist can't be reached from the header, and the shopper loses their session (P1: the header is on every page). The header "My Account" (user) icon has the same token-less link and logs the shopper out the same way; it is in scope of this report as the same root cause, not filed separately.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name "Qa", Last Name "Runner", a fresh e-mail such as `qa.runner.prac30.x@example.com` and Password "Qa!Runner2026x" (the password used in the run's `plan.json`).
3. Switch on the "I have read and agree to the Privacy Policy" toggle.
4. Click "Continue". "Your Account Has Been Created!" appears.
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=41 (iMac).
6. Click the heart "Add to Wish List" button. The toast reads "Success: You have added iMac to your wish list!".
7. Click the heart (Wish List) icon in the header.
8. Observe which page opens (heading and any warning shown above the form).

## Expected Result

- The "My Wishlist" page opens and lists "iMac" (`AC-02`, `TC-03`). For an account with no saved products it shows "Your wish list is empty." (`TC-08`). The shopper stays signed in.

## Actual Result

- The Account Login page opens with "Warning: Invalid token session. Please login again!". The shopper is now logged out: any account page, even with a valid token, redirects to login. Re-confirmed by the SpecFlow run 2026-12-14: `TC-03` and `TC-08` (Wishlist opened via the header heart while signed in) ended on the login page.
- Technical: the header link is `index.php?route=account/wishlist` with no `customer_token`. The account pages in this OpenCart 4 build require `customer_token` and the login route ends the session when it is missing. The links that work carry the token, e.g. the toast's "Wish List (1)" button (`route=account/wishlist&language=en-gb&customer_token=…`) and My Account > Wish List.
- Same root cause, same report: the header "My Account" (user) icon (`index.php?route=account/account`) logs the shopper out the same way (verified over HTTP). The nav "My account" dropdown and footer "Wish List"/"My Account" links are also token-less (not each clicked).
- Workaround: use the toast's "Wish List (N)" button or the My Account page sidebar immediately after login.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-01-signed-in-before-header-click.png`, `BUG-01-invalid-token-login-page.png`, `BUG-01-recording.avi`. Local: `TestRuns/PRAC-30/20261208-174905/jira-attachments/` (source: `TestRuns/PRAC-30/20261208-174905/TC-03/`; also reproduced in `TC-08/`)
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log`. Only the 3 brand-logo HTTP 404s seen on every page: **unrelated**. The 302 redirect to `route=account/login` isn't logged (only status ≥ 400 is captured); confirmed separately over HTTP.
