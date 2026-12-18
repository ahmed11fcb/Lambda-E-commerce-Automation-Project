# Bug Report

**Bug ID:** Draft BUG-03

**Title:** Wishlist: products saved by one account are added to the next account that logs in on the same browser

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** High (one account's saved products are stored in another account; needs a shared browser and exposes product names only, so not Critical)

**Priority:** P1 (breaks data separation between customer accounts)

**Related:** Story PRAC-30 · `TC-20` (no sub-task) · related to `TC-21` (a guest's "Add to Wish List" click, Open question 1), which probably uses the same session wishlist · different from PRAC-111 and PRAC-112 (those log the shopper out; here both logins succeed)

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed run)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/

## Description

Customer A saves a product to the wishlist and logs out. Customer B then logs in on the same browser, and A's product appears in B's wishlist. The product is not just displayed: it is written into B's account and is still there when B later logs in from a different browser.

On a shared or public computer, this shows one customer's saved products to the next customer and changes the next customer's stored data without their action. The wishlist does not separate data between accounts.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
2. Enter account B's details: First Name "Qa", Last Name "Runner", E-Mail `qa.runner.prac30.4qvql028.tc20b1@example.com` (any unused address), Password "Qa!Runner2026x".
3. Switch on the Privacy Policy toggle.
4. Click "Continue". Account B is created and signed in; add nothing to its wishlist.
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/logout. The "Account Logout" page appears.
6. In the same browser, open https://ecommerce-playground.lambdatest.io/index.php?route=account/register.
7. Enter account A's details: First Name "Qa", Last Name "Runner", E-Mail `qa.runner.prac30.4qvql028.tc20a1@example.com` (any unused address), Password "Qa!Runner2026x".
8. Switch on the Privacy Policy toggle.
9. Click "Continue". Registering signs A in.
10. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=41 (iMac).
11. Click the heart "Add to Wish List" button. The toast reads "Success: You have added iMac to your wish list!".
12. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/logout. The "Account Logout" page appears.
13. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/login.
14. Enter E-Mail `qa.runner.prac30.4qvql028.tc20b1@example.com` and Password "Qa!Runner2026x".
15. Click "Login". The My Account page opens.
16. In the right-hand account column, click "Wish List" (this link carries the `customer_token`).
17. Observe the products listed in B's wishlist.

## Expected Result

- B's wishlist shows "Your wish list is empty." because B never saved a product (`TC-20`, expected result after its step 6). One account's saved products must not appear in another account.

## Actual Result

- B's "My Wishlist" page lists one row: "iMac", Product 14, Stock 9175, $170.00, with "Add to Cart" and "Remove" buttons. "Your wish list is empty." is not shown.
- This happened in both runs, each with a new pair of accounts (`TC-20-run1`, `TC-20-run2`). The SpecFlow run 2026-12-17 (`TC-20`) showed the same result.
- Test artefacts ruled out (checked in the runs, not needed to reproduce):
  - B never added a product.
  - After each logout, opening `index.php?route=account/account` redirected to the Login page, so each account was really signed out.
  - After the login as B, the account column's "Edit Account" page showed B's e-mail, so B was really signed in.
- **Supporting runs.** Persistence (`TC-20-persist`): in a new browser with no earlier session, logging in only as run-1 account B still shows iMac, so A's product is stored in B's account. Control (`TC-20-ctl-setup` / `TC-20-ctl-check`): when B-control logs in from a separate, new browser after A-control saved iMac, B-control's wishlist is empty, so the leak needs a shared browser session.
- **Likely mechanism (inferred from the above, not verified in the code).** The store keeps the IDs of wishlist products in the browser session as well as in the account, and logout does not clear that list. On the next login, the session list is merged into the account that logs in. The same merge would explain `TC-21`, where a guest's click is kept after login.

## Attachments & Logs

- **Screenshots / Screen Recording:** in run order:
  - `BUG-03-account-a-saves-imac.png`
  - `BUG-03-account-a-logout-page.png`
  - `BUG-03-account-page-redirects-to-login-after-logout.png`
  - `BUG-03-signed-in-as-account-b.png` (Edit Account showing B's e-mail)
  - `BUG-03-account-b-wishlist-shows-imac.png`
  - `BUG-03-account-b-fresh-browser-still-shows-imac.png`
  - `BUG-03-control-separate-browser-empty.png`
  - `BUG-03-recording.avi` (run 1)

  Local folder: `TestRuns/PRAC-30/20261217-bug-repro/`. The sources are the case folders `TC-20-run1/`, `TC-20-run2/`, `TC-20-persist/`, `TC-20-ctl-setup/` and `TC-20-ctl-check/`. SpecFlow evidence: `SpecFlowSeleniumTests/bin/Debug/net10.0/TestEvidence/20261217-113301/252-One-account's-saved-products-do-not-appear-in-another-accoun/failure.png`.
- **Console / Network Logs:** `BUG-03-console.log` and `BUG-03-network.log` have nothing relevant. They hold only the three brand-logo 404s (htc, hp, nikon) that appear on every page and are unrelated. The merge happens on the server and is not visible in these logs.
- **Jira:** the duplicate search was not done because the Jira connector was unavailable on 2026-12-17. No local report covers this symptom (checked against PRAC-111 and PRAC-112).
