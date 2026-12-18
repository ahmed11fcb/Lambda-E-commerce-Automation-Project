# Bug Report

**Bug ID:** Draft BUG-02

**Title:** Checkout: MacBook cannot be ordered, Payment Method shows "No Payment options are available. Please contact us for assistance!"

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** High (purchase blocked for this product with no workaround; not Critical because iMac can still be bought)

**Priority:** P2 (follows severity)

**Related:** Story PRAC-27 (checkout) · `E2E-TC-01`, `E2E-TC-02`: the journeys buy iMac because of this (`TestCases/E2E-test-cases.md` Open question 3). PRAC-27 `TC-09` / `TC-10` (MacBook in checkout) are affected if they are extended past the order summary. Label `needs-product-decision`: product must decide whether MacBook is meant to be bought without shipping (see Actual Result).

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/

## Description

With "MacBook" (product_id=43) in the cart, the checkout page shows no Shipping Method section. Choosing a payment method answers "No Payment options are available. Please contact us for assistance!", so the order can't be placed. This happens for a United Kingdom and a United States address. With iMac the same checkout shows a Shipping Method section and, once a shipping method is chosen, offers "Cash On Delivery". Sony VAIO also shows a Shipping Method section; its payment methods were not checked.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=43 ("MacBook") in a fresh session (signed out).
2. Click "Add to Cart".
3. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart.
4. Click "Checkout".
5. Select "Guest Checkout".
6. Enter First Name "Qa", Last Name "Guest", E-Mail `qa.e2e.guest.8def82beb1@example.com`, Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol".
7. Click "Continue" under the guest details.
8. Click "Choose" next to Payment Method.
9. Observe the message under the Payment Method field.

## Expected Result

- At least one payment method is offered so that the shopper can complete the purchase. This follows PRAC-27's "so that I can complete my purchase" and the E2E journeys (`E2E-TC-01`, `E2E-TC-02`), where iMac is offered "Cash On Delivery".
- No AC states which payment methods each product gets, so this expectation is inferred.

## Actual Result

- Below Payment Method, in red: **"No Payment options are available. Please contact us for assistance!"** ("contact us" is a link). No payment radio is shown (`#input-payment-method-cod-cod` absent), so the order can't be confirmed.
- The page has **no Shipping Method section** (`#button-shipping-methods` absent).
- The order summary reads MacBook • Reward Points: 600, $602.00; Sub-Total $500.00, Eco Tax (-2.00) $2.00, VAT (20%) $100.00, Total $602.00.
- The same happens with a United States address: Los Angeles, 90001, California.
- Control runs, same address and steps:
  - iMac (41, `BUG-B3/`) and Sony VAIO (46, `BUG-B4/`) both show a Shipping Method section.
  - Before a shipping method is chosen, their payment "Choose" answers "Shipping method required!".
  - After "Flat Shipping Rate" is chosen, iMac is offered "Cash On Delivery" (`rerun/BUG-C2/`). Sony VAIO was not taken past that point, so its payment methods were not checked.
- Probable cause (inferred, not verified in the store admin): MacBook is set up as not requiring shipping. The only enabled payment method, Cash On Delivery, is offered only to orders that ship. Either MacBook's "Requires Shipping" setting or the payment setup needs to change. That is the product decision the `needs-product-decision` label asks for.
- After step 7 the alert "Success: Your guest account information has been saved!" disappears after about 3 s, so the screenshots may not show it. That is a capture timing issue, not part of this bug.
- Only the guest flow was reproduced on 2026-12-17. `TestCases/E2E-test-cases.md` Open question 3 records the same message on 2026-12-16.

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - `BUG-02-macbook-no-payment-uk.png` (step 9, UK address)
  - `BUG-02-macbook-no-payment-us.png` (step 9, US address)
  - `BUG-02-imac-control-shipping-section.png` (iMac, same steps: Shipping Method section shown)
  - `BUG-02-sony-vaio-shipping-section.png` (Sony VAIO, same steps)
  - `BUG-02-recording.avi` (UK run)
  - Local: `TestRuns/PRAC-27/20261217-bug-repro/`, copied from `BUG-B1/`–`BUG-B4/`.
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log`. None relevant; the message is returned by the store, with no client-side error. These are unrelated:
  - 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page;
  - `TypeError: $(...).observe is not a function` on the cart page (see PRAC-107).
