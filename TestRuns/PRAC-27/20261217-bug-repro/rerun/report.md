# Test execution — PRAC-27

| | |
|---|---|
| Source | `TestCases/PRAC-27-test-cases.md; TestCases/E2E-test-cases.md (Open questions 3, 4)` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:30 (2.2 min) |
| Result | 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-A3 | - | ❌ Failed | 4/6 | [video](BUG-A3/recording.avi) · [final](BUG-A3/final.png) |
| BUG-C2 | - | ❌ Failed | 3/8 | [video](BUG-C2/recording.avi) · [final](BUG-C2/final.png) |

## BUG-A3 — PRAC-27 TC-08: after reaching checkout, the shopper's customer_token account links still work

**Verdict:** ❌ Failed · 66.4s

**Logs:** [console](BUG-A3/console.log) — 5 errors/warnings · [network](BUG-A3/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open index.php?route=account/register and register First Name "Qa", Last Name "Checkout", E-Mail "qa.checkout.ca58cab6c@example.com", Password "Qa!Checkout2026x", Privacy Policy on, click "Continue" | done | [step 1](BUG-A3/step-01.png) |
| 2 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 2](BUG-A3/step-02.png) |
| 3 | Open the cart page (index.php?route=checkout/cart) | done | [step 3](BUG-A3/step-03.png) |
| 4 | Click "Checkout" | done | [step 4](BUG-A3/step-04.png) |
| 5 | Look at the top of the checkout page (customer block) | done | [step 5](BUG-A3/step-05.png) |
| 6 | Press the browser Back button three times (cart, product page, back to "Your Account Has Been Created!") | done | [step 6](BUG-A3/step-06.png) |
| 7 | Click "My Account" in the account column (link carries customer_token) | done | [step 7](BUG-A3/step-07.png) |
| 8 | Hover the header "My account" menu on the My Account page | done | [step 8](BUG-A3/step-08.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) My Account page opens | `urlContains`  "route=account/account" | https://ecommerce-playground.lambdatest.io/?route=account/account&language=en-gb&customer_token=e4848ea0a8d23f7ef680654c6f | ✅ |
| (context) URL carries customer_token - the session is still signed in | `urlContains`  "customer_token=" | https://ecommerce-playground.lambdatest.io/?route=account/account&language=en-gb&customer_token=e4848ea0a8d23f7ef680654c6f | ✅ |
| (context) My Account content shown, not the login form | `textContains` css=#content "My Account" | My Account Edit your account information Change yo… | ✅ |
| (context) the account column offers Logout | `visible` css=#column-right a[href*='route=account/logout']  | visible | ✅ |
| The header account menu offers "Logout" | `countAtLeast` css=div.pg-nav-account a[href*='route=account/logout'] "1" | 0 | ❌ |
| The header account menu offers no "Login" entry | `countEquals` css=div.pg-nav-account a[href*='route=account/login'] "0" | 1 | ❌ |

## BUG-C2 — Checkout: iMac x2 as guest - shipping chooser vs order-summary rows

**Verdict:** ❌ Failed · 64.2s

**Logs:** [console](BUG-C2/console.log) — 6 errors/warnings · [network](BUG-C2/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 1](BUG-C2/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-C2/step-02.png) |
| 3 | Change the "iMac" line quantity to "2" and click its "Update" | done | [step 3](BUG-C2/step-03.png) |
| 4 | Click "Checkout" | done | [step 4](BUG-C2/step-04.png) |
| 5 | Select "Guest Checkout" | done | [step 5](BUG-C2/step-05.png) |
| 6 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.ca58cab6c2@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 6](BUG-C2/step-06.png) |
| 7 | Click "Continue" under the guest details | done | [step 7](BUG-C2/step-07.png) |
| 8 | Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue" | done | [step 8](BUG-C2/step-08.png) |
| 9 | Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue" | done | [step 9](BUG-C2/step-09.png) |
| 10 | Scroll to the order summary | done | [step 10](BUG-C2/step-10.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) chosen shipping method | `valueEquals` css=#input-shipping-method "Flat Shipping Rate - $8.00" | Flat Shipping Rate - $8.00 | ✅ |
| (context) chosen payment method | `valueEquals` css=#input-payment-method "Cash On Delivery" | Cash On Delivery | ✅ |
| 1. The summary shipping row equals the shipping price shown in the chooser ($8.00) | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Flat Shipping Rate:']]/td[2] "$8.00" | $5.00 | ❌ |
| (context) Sub-Total row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Sub-Total:']]/td[2] "?" | $280.00 | ❌ |
| (context) Eco Tax row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Eco Tax (-2.00):']]/td[2] "?" | $6.00 | ❌ |
| (context) VAT row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='VAT (20%):']]/td[2] "?" | $57.00 | ❌ |
| (context) Total row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Total:']]/td[2] "?" | $348.00 | ❌ |
| (context) full order-summary text | `textContains` css=#checkout-confirm "iMac" | 2 iMac $338.00 Sub-Total: $280.00 Flat Shippin… | ✅ |
