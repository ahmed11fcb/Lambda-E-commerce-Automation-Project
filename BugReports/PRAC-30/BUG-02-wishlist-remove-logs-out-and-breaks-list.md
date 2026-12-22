# Bug Report

**Bug ID:** PRAC-112

**Title:** Wishlist: removing an item logs the shopper out and renders the login page's markup inside the list

**Reporter:** User

**Date:** 2026-12-09

**Severity:** High

**Priority:** P2

**Related:** Story PRAC-30 · `TC-13` (primary), `TC-05`, `TC-06` (same broken list seen), `TC-17` (removing one of several items: the remaining items vanish behind the same menu fragment; SpecFlow run 2026-12-21) (no sub-task keys) · same root cause as PRAC-111 (PRAC-30)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 158.0.8127.108 (headless run)
- **Device / Screen Resolution:** Desktop, headless browser — viewport 1348x748 CSS px @ 1x (screen 800x600), as recorded in the run's Browser row (`TestRuns/PRAC-30/20261208-174905/report.md`); headless — headed reproduction still to do
- **Environment:** Production. https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

On the My Wishlist page, clicking "Remove" deletes the item, but the list area then fills with a fragment of the site's navigation and a loading spinner instead of the updated list or "Your wish list is empty.". The shopper is also silently logged out.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter First Name "Qa", Last Name "Runner", E-Mail `qa.runner.example1@example.com` (use a fresh one if already taken) and Password "Qa!Runner2026x" (the password used in the run's `plan.json`).
3. Switch on the "I have read and agree to the Privacy Policy" toggle.
4. Click "Continue".
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=41 (iMac).
6. Click the heart "Add to Wish List" button.
7. In the toast, click the "Wish List (1)" button. My Wishlist lists "iMac".
8. Click the red "Remove" button in the iMac row.
9. Observe the list area under the "My Wishlist" heading.
10. Click "Wish List" in the right-hand menu.
11. Observe which page opens.

## Expected Result

- The row disappears and, as iMac was the only item, the list area reads "Your wish list is empty." (`TC-13`; message text confirmed on the live store). The shopper stays signed in.

## Actual Result

- The alert "Success: You have removed an item from your wishlist" appears and the "My Wishlist" heading remains with the iMac row gone, but the list area shows the nav items "Home / Special HOT / Blog / Mega Menu / AddOns FEATURED" and a spinner. No list and no empty message. Account links now lead to the login page: the shopper has been logged out.
- Re-confirmed by the SpecFlow run 2026-12-14 (`TC-13`): after Remove the "My Wishlist" heading remains, the iMac row is gone, "Your wish list is empty." does not appear, and the list area shows the site's menu items.
- Technical: the page's remove handler reloads the list with `$('#wishlist').load('index.php?route=account/wishlist.list&language=')`. There is no `customer_token` and `language` is empty. The request 302s to `route=account/login`, which ends the session ("Invalid token session"), and the login page HTML is injected into `#wishlist`. Its scripts then re-run and throw: `SyntaxError: Identifier 'Chain' has already been declared` and `TypeError: $(...).find(...).textOverflowReadmore is not a function`. With the token (`…wishlist.list&language=en-gb&customer_token=…`) the endpoint returns the correct fragment `<p>Your wish list is empty.</p>` (verified over HTTP).
- The deletion itself succeeds: the remove call returns `{"success":"Success: You have removed an item from your wishlist"}` and the item is gone from the list afterwards (verified over HTTP).

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-02-wishlist-before-remove.png`, `BUG-02-after-remove-login-page-injected.png`, `BUG-02-recording.avi`. Local: `TestRuns/PRAC-30/20261208-174905/jira-attachments/` (source: `TestRuns/PRAC-30/20261208-174905/rerun-TC-13/TC-13/` — the full run's `TC-13` ended in Error on a ChromeDriver "session deleted" crash, so `TC-13` was re-run alone; same symptom in `TC-06/final.png`)
- **Console / Network Logs:** `BUG-02-console.log` (relevant: the `Chain` SyntaxError and `textOverflowReadmore` TypeError ~20 s in, right after Remove), `BUG-02-network.log`. Only the 3 brand-logo HTTP 404s, which are **unrelated**; the 302 isn't captured (status ≥ 400 only).
