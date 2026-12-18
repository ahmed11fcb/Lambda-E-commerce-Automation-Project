# Bug Report

**Bug ID:** Draft BUG-01

**Title:** Header: "My account" menu has no Logout for a signed-in shopper (shows Login / Register)

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** Medium (sign-in state is misreported on every page; logout is still possible from the account column)

**Priority:** P2 (header is on every page and `TC-08` is a P1 case)

**Related:** Story PRAC-27 · `TC-08` (no sub-task yet; `AC-02`) · related to PRAC-111 (token-less header account links log the shopper out). This is a different symptom: PRAC-111 is about what the links do, this report is about what the menu lists.

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/

## Description

After a shopper registers (and is signed in), the header "My account" dropdown still lists "Login", "Register", "My Orders" and "Wishlist", and has no "Logout". This shows on the checkout page reached from the cart, and also on the "Your Account Has Been Created!" and My Account pages. The page therefore looks signed-out. The shopper is in fact still signed in: the checkout shows their name and e-mail and offers no guest/register choice, and their account pages still open.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register in a fresh session.
2. Enter First Name "Qa", Last Name "Checkout", E-Mail `qa.checkout.8def82bea@example.com` (any unused address), Password "Qa!Checkout2026x".
3. Turn on the Privacy Policy switch.
4. Click "Continue". "Your Account Has Been Created!" is shown.
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=41 ("iMac").
6. Click "Add to Cart".
7. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart.
8. Click "Checkout".
9. Hover the header "My account" menu and observe the entries it lists.

## Expected Result

- The account menu offers "Logout" (`TC-08` expected result 2, from `AC-02`: a signed-in shopper stays signed in when clicking "Checkout").
- The menu does not offer "Login" or "Register" to a signed-in shopper (inferred, no AC: `TC-08` requires only the Logout entry).

## Actual Result

- On the checkout page (`?route=checkout/checkout&language=en-gb`) the "My account" dropdown lists **Login, Register, My Orders, Wishlist**, with no Logout. In the DOM, `div.pg-nav-account` has 0 links to `route=account/logout`, 1 to `route=account/login` and 1 to `route=account/register`.
- The menu is the same on the "Your Account Has Been Created!" page (step 2) and on My Account. On both pages the account column (`#column-right`) shows "Logout" at the same time. So the menu doesn't change with sign-in state on any page. Only checkout, the account-created page and My Account were checked.
- The shopper is in fact still signed in, so the menu is what is wrong:
  - The checkout page shows the customer's name "Qa Checkout" and e-mail with "Edit" links.
  - It has no "Register Account" (`#input-register`) or "Guest Checkout" (`#input-guest`) radio and no guest E-Mail field.
  - It shows the signed-in shipping-address form (`#input-shipping-firstname`). `TC-08` expected results 1 and 3 pass.
  - After checkout, the browser Back button leads to the account-created page. Its account column link "My Account" opens `route=account/account&customer_token=…` with the My Account content and a Logout link.
- Side effect (by navigation, not by clicking the menu): opening the menu's target `index.php?route=account/login` while signed in shows "Warning: Invalid token session. Please login again!" and the login form. A shopper who believes the menu and clicks "Login" probably gets the same result. This is the token behaviour of PRAC-111.

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - `BUG-01-menu-on-checkout.png` (checkout page, menu open, signed-in customer block visible)
  - `BUG-01-menu-after-register.png` (account-created page: menu shows Login/Register while the column shows Logout)
  - `BUG-01-menu-on-my-account.png` (My Account page opened with `customer_token`, same menu)
  - `BUG-01-recording.avi` (steps 1–9)
  - `BUG-01-recording-still-signed-in.avi` (checkout, then Back to My Account with the token)
  - Local: `TestRuns/PRAC-27/20261217-bug-repro/`, copied from `BUG-A1/` and `rerun/BUG-A3/`. `BUG-A2/` shows the "Invalid token session" side effect.
- **Console / Network Logs:** `BUG-01-console.log`, `BUG-01-network.log`. None relevant. These are unrelated:
  - 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page;
  - `TypeError: $(...).observe is not a function` on the cart page (see PRAC-107).
