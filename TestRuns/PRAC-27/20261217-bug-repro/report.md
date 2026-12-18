# Test execution — PRAC-27

| | |
|---|---|
| Source | `TestCases/PRAC-27-test-cases.md; TestCases/E2E-test-cases.md (Open questions 3, 4)` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:19 (9.2 min) |
| Result | 7 ❌ Failed · 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-A1 | - | ❌ Failed | 5/9 | [video](BUG-A1/recording.avi) · [final](BUG-A1/final.png) |
| BUG-A2 | - | ❌ Failed | 0/5 | [video](BUG-A2/recording.avi) · [final](BUG-A2/final.png) |
| BUG-B1 | - | ❌ Failed | 1/5 | [video](BUG-B1/recording.avi) · [final](BUG-B1/final.png) |
| BUG-B2 | - | ❌ Failed | 1/5 | [video](BUG-B2/recording.avi) · [final](BUG-B2/final.png) |
| BUG-B3 | - | ❌ Failed | 3/5 | [video](BUG-B3/recording.avi) · [final](BUG-B3/final.png) |
| BUG-B4 | - | ❌ Failed | 3/5 | [video](BUG-B4/recording.avi) · [final](BUG-B4/final.png) |
| BUG-C2 | - | ⚠️ Error | - | [video](BUG-C2/recording.avi) · [final](BUG-C2/final.png) |
| BUG-C1 | - | ❌ Failed | 3/8 | [video](BUG-C1/recording.avi) · [final](BUG-C1/final.png) |

## BUG-A1 — PRAC-27 TC-08: signed-in shopper at checkout - header account menu

**Verdict:** ❌ Failed · 67.5s

**Logs:** [console](BUG-A1/console.log) — 4 errors/warnings · [network](BUG-A1/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open index.php?route=account/register and register First Name "Qa", Last Name "Checkout", E-Mail "qa.checkout.8def82bea@example.com", Password "Qa!Checkout2026x", Privacy Policy on, click "Continue" | done | [step 1](BUG-A1/step-01.png) |
| 2 | Hover the header "My account" menu on the account-created page | done | [step 2](BUG-A1/step-02.png) |
| 3 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 3](BUG-A1/step-03.png) |
| 4 | Open the cart page (index.php?route=checkout/cart) | done | [step 4](BUG-A1/step-04.png) |
| 5 | Click "Checkout" | done | [step 5](BUG-A1/step-05.png) |
| 6 | Hover the header "My account" menu on the checkout page | done | [step 6](BUG-A1/step-06.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The URL contains route=checkout/checkout | `urlContains`  "route=checkout/checkout" | https://ecommerce-playground.lambdatest.io/?route=checkout/checkout&language=en-gb | ✅ |
| 2. The account menu offers "Logout" (TC-08 expected 2) | `countAtLeast` css=div.pg-nav-account a[href*='route=account/logout'] "1" | 0 | ❌ |
| 2b. The account menu offers no "Login" entry for a signed-in shopper | `countEquals` css=div.pg-nav-account a[href*='route=account/login'] "0" | 1 | ❌ |
| 2c. The account menu offers no "Register" entry for a signed-in shopper | `countEquals` css=div.pg-nav-account a[href*='route=account/register'] "0" | 1 | ❌ |
| (context) full account-menu text | `textContains` css=div.pg-nav-account "Logout" | My account | ❌ |
| 3. (context) No "Guest Checkout" radio - the checkout treats the shopper as signed in | `countEquals` css=#input-guest "0" | 0 | ✅ |
| 3b. (context) No "Register Account" radio | `countEquals` css=#input-register "0" | 0 | ✅ |
| (context) No guest E-Mail field | `countEquals` css=#input-email "0" | 0 | ✅ |
| (context) the signed-in shipping-address form (First Name) is shown | `visible` css=#input-shipping-firstname  | visible | ✅ |

## BUG-A2 — PRAC-27 TC-08: shopper is still signed in server-side after reaching checkout

**Verdict:** ❌ Failed · 78.6s

**Logs:** [console](BUG-A2/console.log) — 4 errors/warnings · [network](BUG-A2/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open index.php?route=account/register and register First Name "Qa", Last Name "Checkout", E-Mail "qa.checkout.8def82beb@example.com", Password "Qa!Checkout2026x", Privacy Policy on, click "Continue" | done | [step 1](BUG-A2/step-01.png) |
| 2 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 2](BUG-A2/step-02.png) |
| 3 | Open the cart page (index.php?route=checkout/cart) | done | [step 3](BUG-A2/step-03.png) |
| 4 | Click "Checkout" | done | [step 4](BUG-A2/step-04.png) |
| 5 | Hover the header "My account" menu on the checkout page | done | [step 5](BUG-A2/step-05.png) |
| 6 | Open index.php?route=account/login directly | done | [step 6](BUG-A2/step-06.png) |
| 7 | Hover the header "My account" menu on the page that opened | done | [step 7](BUG-A2/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) a signed-in shopper opening the login route is redirected to My Account | `urlContains`  "route=account/account" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ❌ |
| (context) the URL carries customer_token (session still signed in) | `urlContains`  "customer_token=" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ❌ |
| (context) My Account page content | `textContains` css=#content "My Account" | New Customer Register Account By creating an account you will be able to shop faster, be up to date on an order's status, and keep track of the orders you have previously made. Continue Returning Customer I am a returning customer E-Mail Address Password Forgotten Password Login | ❌ |
| The header account menu offers "Logout" on the account page | `countAtLeast` css=div.pg-nav-account a[href*='route=account/logout'] "1" | 0 | ❌ |
| (context) full account-menu text on the account page | `textContains` css=div.pg-nav-account "Logout" | My account | ❌ |

## BUG-B1 — Checkout: MacBook as guest, United Kingdom address - payment methods

**Verdict:** ❌ Failed · 82.2s

**Logs:** [console](BUG-B1/console.log) — 4 errors/warnings · [network](BUG-B1/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "MacBook" product page (product_id=43) and click "Add to Cart" | done | [step 1](BUG-B1/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-B1/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](BUG-B1/step-03.png) |
| 4 | Select "Guest Checkout" | done | [step 4](BUG-B1/step-04.png) |
| 5 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82beb1@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 5](BUG-B1/step-05.png) |
| 6 | Click "Continue" under the guest details | done | [step 6](BUG-B1/step-06.png) |
| 7 | Click "Choose" next to Payment Method | done | [step 7](BUG-B1/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) guest details accepted | `textContains` css=#content "Success: Your guest account information has been saved!" | If you already have an account with us, please login at the login page . Your Personal Details Register Account Guest Checkout First Name Last Name E-Mail Shipping Address Company Address 1 Address 2 City Post Code Country --- Please Select --- Aaland Islands Afghanistan Albania Algeria American Sam… | ❌ |
| (context) a Shipping Method section is shown | `countEquals` css=#button-shipping-methods "1" | 0 | ❌ |
| 1. No "No Payment options are available" message | `textNotContains`  "No Payment options are available" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Shopping Cart Checkout If you already have an acc… | ❌ |
| 2. At least one payment method (Cash On Delivery) is offered | `visible` css=#input-payment-method-cod-cod  | No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) order summary text | `textContains` css=#checkout-confirm "MacBook" | 1 MacBook • Reward Points: 600 $602.00 Sub-Total:… | ✅ |

## BUG-B2 — Checkout: MacBook as guest, United States address - payment methods

**Verdict:** ❌ Failed · 77.6s

**Logs:** [console](BUG-B2/console.log) — 4 errors/warnings · [network](BUG-B2/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "MacBook" product page (product_id=43) and click "Add to Cart" | done | [step 1](BUG-B2/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-B2/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](BUG-B2/step-03.png) |
| 4 | Select "Guest Checkout" | done | [step 4](BUG-B2/step-04.png) |
| 5 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82beb2@example.com", Address 1 "1 Test Street", City "Los Angeles", Post Code "90001", Country "United States", Region / State "California" | done | [step 5](BUG-B2/step-05.png) |
| 6 | Click "Continue" under the guest details | done | [step 6](BUG-B2/step-06.png) |
| 7 | Click "Choose" next to Payment Method | done | [step 7](BUG-B2/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) guest details accepted | `textContains` css=#content "Success: Your guest account information has been saved!" | If you already have an account with us, please login at the login page . Your Personal Details Register Account Guest Checkout First Name Last Name E-Mail Shipping Address Company Address 1 Address 2 City Post Code Country --- Please Select --- Aaland Islands Afghanistan Albania Algeria American Sam… | ❌ |
| (context) a Shipping Method section is shown | `countEquals` css=#button-shipping-methods "1" | 0 | ❌ |
| 1. No "No Payment options are available" message | `textNotContains`  "No Payment options are available" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Shopping Cart Checkout If you already have an acc… | ❌ |
| 2. At least one payment method (Cash On Delivery) is offered | `visible` css=#input-payment-method-cod-cod  | No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) order summary text | `textContains` css=#checkout-confirm "MacBook" | 1 MacBook • Reward Points: 600 $602.00 Sub-Total:… | ✅ |

## BUG-B3 — Control: iMac as guest, United Kingdom address - payment methods

**Verdict:** ❌ Failed · 55.4s

**Logs:** [console](BUG-B3/console.log) — 4 errors/warnings · [network](BUG-B3/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 1](BUG-B3/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-B3/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](BUG-B3/step-03.png) |
| 4 | Select "Guest Checkout" | done | [step 4](BUG-B3/step-04.png) |
| 5 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82beb3@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 5](BUG-B3/step-05.png) |
| 6 | Click "Continue" under the guest details | done | [step 6](BUG-B3/step-06.png) |
| 7 | Click "Choose" next to Payment Method | done | [step 7](BUG-B3/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) guest details accepted | `textContains` css=#content "Success: Your guest account information has been saved!" | If you already have an account with us, please login at the login page . Your Personal Details Register Account Guest Checkout First Name Last Name E-Mail Shipping Address Company Address 1 Address 2 City Post Code Country --- Please Select --- Aaland Islands Afghanistan Albania Algeria American Sam… | ❌ |
| (context) a Shipping Method section is shown | `countEquals` css=#button-shipping-methods "1" | 1 | ✅ |
| 1. No "No Payment options are available" message | `textNotContains`  "No Payment options are available" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Shopping Cart Checkout If you already have an acc… | ✅ |
| 2. At least one payment method (Cash On Delivery) is offered | `visible` css=#input-payment-method-cod-cod  | No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) order summary text | `textContains` css=#checkout-confirm "iMac" | 1 iMac $170.00 Sub-Total: $140.00 Eco Tax (-2.… | ✅ |

## BUG-B4 — Scope: Sony VAIO as guest, United Kingdom address - payment methods

**Verdict:** ❌ Failed · 75.5s

**Logs:** [console](BUG-B4/console.log) — 4 errors/warnings · [network](BUG-B4/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "Sony VAIO" product page (product_id=46) and click "Add to Cart" | done | [step 1](BUG-B4/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-B4/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](BUG-B4/step-03.png) |
| 4 | Select "Guest Checkout" | done | [step 4](BUG-B4/step-04.png) |
| 5 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82beb4@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 5](BUG-B4/step-05.png) |
| 6 | Click "Continue" under the guest details | done | [step 6](BUG-B4/step-06.png) |
| 7 | Click "Choose" next to Payment Method | done | [step 7](BUG-B4/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) guest details accepted | `textContains` css=#content "Success: Your guest account information has been saved!" | If you already have an account with us, please login at the login page . Your Personal Details Register Account Guest Checkout First Name Last Name E-Mail Shipping Address Company Address 1 Address 2 City Post Code Country --- Please Select --- Aaland Islands Afghanistan Albania Algeria American Sam… | ❌ |
| (context) a Shipping Method section is shown | `countEquals` css=#button-shipping-methods "1" | 1 | ✅ |
| 1. No "No Payment options are available" message | `textNotContains`  "No Payment options are available" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Shopping Cart Checkout If you already have an acc… | ✅ |
| 2. At least one payment method (Cash On Delivery) is offered | `visible` css=#input-payment-method-cod-cod  | No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) order summary text | `textContains` css=#checkout-confirm "Sony VAIO" | 1 Sony VAIO $1,202.00 Sub-Total: $1,000.00 Eco Tax … | ✅ |

## BUG-C2 — Checkout: iMac x2 as guest - shipping chooser vs order-summary rows

**Verdict:** ⚠️ Error · 64.2s · Step 9 could not be performed: No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](BUG-C2/console.log) — 6 errors/warnings · [network](BUG-C2/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 1](BUG-C2/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-C2/step-02.png) |
| 3 | Change the "iMac" line quantity to "2" and click its "Update" | done | [step 3](BUG-C2/step-03.png) |
| 4 | Click "Checkout" | done | [step 4](BUG-C2/step-04.png) |
| 5 | Select "Guest Checkout" | done | [step 5](BUG-C2/step-05.png) |
| 6 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82bec2@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 6](BUG-C2/step-06.png) |
| 7 | Click "Continue" under the guest details | done | [step 7](BUG-C2/step-07.png) |
| 8 | Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue" | done | [step 8](BUG-C2/step-08.png) |
| 9 | Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue" | ⚠️ No visible element for css=#input-payment-method-cod-cod after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 9](BUG-C2/step-09.png) |

## BUG-C1 — Checkout: iMac x1 as guest - shipping chooser vs order-summary rows (comparison)

**Verdict:** ❌ Failed · 51.2s

**Logs:** [console](BUG-C1/console.log) — 4 errors/warnings · [network](BUG-C1/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "iMac" product page (product_id=41) and click "Add to Cart" | done | [step 1](BUG-C1/step-01.png) |
| 2 | Open the cart page (index.php?route=checkout/cart) | done | [step 2](BUG-C1/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](BUG-C1/step-03.png) |
| 4 | Select "Guest Checkout" | done | [step 4](BUG-C1/step-04.png) |
| 5 | Enter First Name "Qa", Last Name "Guest", E-Mail "qa.e2e.guest.8def82bec1@example.com", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | done | [step 5](BUG-C1/step-05.png) |
| 6 | Click "Continue" under the guest details | done | [step 6](BUG-C1/step-06.png) |
| 7 | Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue" | done | [step 7](BUG-C1/step-07.png) |
| 8 | Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue" | done | [step 8](BUG-C1/step-08.png) |
| 9 | Scroll to the order summary | done | [step 9](BUG-C1/step-09.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) chosen shipping method | `valueEquals` css=#input-shipping-method "Flat Shipping Rate - $8.00" | Flat Shipping Rate - $8.00 | ✅ |
| (context) chosen payment method | `valueEquals` css=#input-payment-method "Cash On Delivery" | Cash On Delivery | ✅ |
| 1. The summary shipping row equals the shipping price shown in the chooser ($8.00) | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Flat Shipping Rate:']]/td[2] "$8.00" | $5.00 | ❌ |
| (context) Sub-Total row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Sub-Total:']]/td[2] "?" | $140.00 | ❌ |
| (context) Eco Tax row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Eco Tax (-2.00):']]/td[2] "?" | $4.00 | ❌ |
| (context) VAT row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='VAT (20%):']]/td[2] "?" | $29.00 | ❌ |
| (context) Total row - actual recorded | `textEquals` xpath=//div[@id='checkout-confirm']//tr[td[1][normalize-space()='Total:']]/td[2] "?" | $178.00 | ❌ |
| (context) full order-summary text | `textContains` css=#checkout-confirm "iMac" | 1 iMac $170.00 Sub-Total: $140.00 Flat Shippin… | ✅ |

## Reviewer notes

These cases reproduce findings for bug reports, so a "Failed" verdict here means the defect was reproduced. Checks marked "(context)" record facts and are not expectations. Write-ups are in `BugReports/PRAC-27/`.

- **BUG-A1:** reproduces Draft BUG-01. The header "My account" menu lists Login / Register / My Orders / Wishlist and has no Logout. Signed-in facts pass: no guest or register radios, and the customer block is shown.
- **BUG-A2:** test design problem. Opening `route=account/login` directly, without `customer_token`, ends the session with "Invalid token session" (PRAC-111 behaviour). It is replaced by `rerun/BUG-A3`, where the token link opens My Account and the shopper is still signed in.
- **BUG-B1, BUG-B2:** reproduce Draft BUG-02 for MacBook with UK and US addresses: no Shipping Method section, and "No Payment options are available. Please contact us for assistance!".
- **BUG-B3, BUG-B4:** controls. iMac and Sony VAIO show a Shipping Method section. The payment check "fails" only because no shipping method was chosen first ("Shipping method required!").
- **Guest-details check:** the "Success: Your guest account information has been saved!" check failed in every B case because the alert had disappeared after the 4 s wait (it lasts about 3 s). This is a timing effect, not a defect.
- **BUG-C1, rerun/BUG-C2:** shipping rows recorded. The `?` checks only capture the actual values. The $8.00 chooser price against the $5.00 summary row adds up once tax is counted, so it is not filed (see `BugReports/PRAC-27/README.md`).
- **First-pass BUG-C2:** errored because the shipping dialog was clicked too quickly (a test problem). The rerun passed.
