# Test execution — PRAC-27

| | |
|---|---|
| Source | `TestCases/PRAC-27-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 17:57 (14.4 min) |
| Result | 6 ✅ Passed · 1 ⚠️ Error (final, after re-runs of TC-02 and TC-03 — see Reviewer notes) |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ✅ Passed | 3/3 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ✅ Passed (re-run) | 2/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed (re-run) | 2/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 3/3 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 2/2 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ✅ Passed | 3/3 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |

## TC-01 — Opening the checkout page directly with an empty cart shows the empty-cart state

**Verdict:** ✅ Passed · 25.1s

**Logs:** [console](TC-01/console.log) — 4 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Confirm the shopping cart has no items | done | [step 1](TC-01/step-01.png) |
| 2 | Navigate directly to the checkout page by its URL, without going through the cart page | done | [step 2](TC-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The page shows "Your shopping cart is empty!" | `textContains` css=#content "Your shopping cart is empty!" | Shopping Cart Your shopping cart is empty! Continue | ✅ |
| 2. No shipping checkout step is displayed | `notVisible` css=#input-shipping-method, #shipping-address, #button-shipping-methods  | not visible | ✅ |
| 2. No payment or order-confirmation checkout step is displayed | `notVisible` css=#input-payment-method, #button-payment-methods, #button-confirm  | not visible | ✅ |

## TC-02 — Clicking "Checkout" from the cart page with items in the cart opens the checkout flow

**Verdict:** ❌ Failed · 108.1s

**Logs:** [console](TC-02/console.log) — 4 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Add a product to the cart | done | [step 1](TC-02/step-01.png) |
| 2 | Open the cart page | done | [step 2](TC-02/step-02.png) |
| 3 | Click "Checkout" | done | [step 3](TC-02/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The checkout flow opens | `urlContains`  "route=checkout/checkout" | https://ecommerce-playground.lambdatest.io/?route=checkout/checkout&language=en-gb | ✅ |
| The checkout flow opens | `textContains` css=h1 "Checkout" | No visible element for css=h1 after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| The shopper can continue the order (checkout details form is shown) | `visible` css=#input-firstname  | visible | ✅ |

**Re-run (after removing a wrongly-added `h1` check — the checkout page has no `h1`; the case does not ask for a heading):** ✅ Passed 2/2 (`urlContains route=checkout/checkout`, `visible #input-firstname`). A second re-run attempt hit a WebDriver timeout on step 1 before this pass. Evidence in `TC-02/` is from the passing re-run.

## TC-03 — Clicking "Continue" from the cart page returns the shopper to the homepage

**Verdict:** ✅ Passed · 92.6s

**Logs:** [console](TC-03/console.log) — 7 errors/warnings · [network](TC-03/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The shopper is on the cart page with at least one item in the cart | done | [step 1](TC-03/step-01.png) |
| 2 | On the cart page, click "Continue" | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The homepage loads | `urlContains`  "route=common/home" | https://ecommerce-playground.lambdatest.io/?route=common/home&language=en-gb | ✅ |
| The homepage loads | `titleContains`  "Your Store" | Your Store | ✅ |

_(Section from the re-run; first-pass result: Error - WebDriver timeout (site slow under parallel load))_

## TC-04 — Cart contents are preserved after clicking "Continue" from the cart page

**Verdict:** ✅ Passed · 244.1s

**Logs:** [console](TC-04/console.log) — 8 errors/warnings · [network](TC-04/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The shopper has at least one item in the cart and is on the cart page | done | [step 1](TC-04/step-01.png) |
| 2 | Note the item(s) currently listed in the cart | done | [step 2](TC-04/step-02.png) |
| 3 | Click "Continue" | done | [step 3](TC-04/step-03.png) |
| 4 | From the homepage, open the cart again | done | [step 4](TC-04/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The same item(s) are still listed in the cart (1 line) | `countEquals` css=#content table tbody tr input[name="quantity"] "1" | 1 | ✅ |
| The same item(s) (iMac) are still listed in the cart | `visible` xpath=//div[@id='content']//table//td//a[normalize-space(.)='iMac']  | visible | ✅ |
| ...with the same quantities (1) | `valueEquals` css=input[name="quantity"] "1" | 1 | ✅ |

## TC-05 — Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state

**Verdict:** ✅ Passed · 92.8s

**Logs:** [console](TC-05/console.log) — 9 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Add a product to the cart | done | [step 1](TC-05/step-01.png) |
| 2 | Remove that product from the cart, leaving it empty | done | [step 2](TC-05/step-02.png) |
| 3 | Navigate directly to the checkout page by its URL | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The page shows "Your shopping cart is empty!" | `textContains` css=#content "Your shopping cart is empty!" | Shopping Cart Your shopping cart is empty! Continue | ✅ |
| ...instead of any checkout step | `notVisible` css=#input-guest, #input-firstname, #input-shipping-method, #input-payment-method, #button-confirm  | not visible | ✅ |

## TC-06 — Checkout offers a guest option without forcing account registration or login

**Verdict:** ✅ Passed · 137.4s

**Logs:** [console](TC-06/console.log) — 4 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Add a product to the cart | done | [step 1](TC-06/step-01.png) |
| 2 | Click "Checkout" from the cart page | done | [step 2](TC-06/step-02.png) |
| 3 | Look at the first step the checkout flow presents | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The checkout flow offers a guest-checkout option | `visible` css=#input-guest  | visible | ✅ |
| The checkout flow offers a guest-checkout option (label) | `textContains` css=#content "Guest Checkout" | … Your Personal Details Register Account Guest Checkout First Name Last Name E-Mail Shipping Ad… | ✅ |
| ...so the shopper can continue without creating an account or logging in (not redirected to login/register) | `urlContains`  "route=checkout/checkout" | https://ecommerce-playground.lambdatest.io/?route=checkout/checkout&language=en-gb | ✅ |

## TC-07 — Clicking "Checkout" on the cart page while the cart is empty does not proceed to checkout steps

**Verdict:** ⚠️ Error · 96.6s · Step 3 could not be performed: No visible element for text="Checkout" (a) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-07/console.log) — 4 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Confirm the shopping cart has no items | done | [step 1](TC-07/step-01.png) |
| 2 | Open the cart page | done | [step 2](TC-07/step-02.png) |
| 3 | Click "Checkout" | ⚠️ No visible element for text="Checkout" (a) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 3](TC-07/step-03.png) |

## Reviewer notes

Reviewed 2026-12-08. Final: **6 Passed · 0 Failed · 1 Error · 0 NotRun** (7 cases). Cases have no Jira sub-tasks yet. The site was very slow during this run (six parallel executions).

**Re-runs / plan fixes**
- TC-02 — first pass Failed 2/3 on a check I added wrongly (`textContains h1 "Checkout"`; the checkout page has no `h1`, and the case doesn't ask for a heading). Removed that check (plan fix, not a softening — the case's ER "checkout flow opens so the shopper can continue" is still checked by URL `route=checkout/checkout` + visible `#input-firstname`). Re-run #1 hit a WebDriver timeout on step 1; re-run #2 Passed 2/2.
- TC-03 — first pass and re-run #1 hit WebDriver 60 s timeouts (site slowness); re-run #2 Passed 2/2.
- `report.first-pass.md` keeps the original full-run report.

**Visual judgements**
- TC-02/TC-06 — `final.png` shows the checkout page with "Register Account" (default) and "Guest Checkout" radios, personal details, shipping address and order summary; guest checkout is offered without login (Open question 1 answered by observation: checkout opens straight into one page with a Register/Guest choice, no separate checkout-options screen).
- TC-03/TC-04 — on a **non-empty** cart the button is labelled "Continue Shopping" (not "Continue" as AC-03/test data say; "Continue" is the label on the empty-cart page). Plan clicks `#content a.btn.btn-light` ("Continue Shopping"); it returns to `route=common/home`. Label wording noted for the team, not filed.

**Findings (non-pass)**
| ID | Verdict | Cause | Classification |
|---|---|---|---|
| TC-07 | Error | Step 3: the empty-cart page has **no "Checkout" control at all** (only "Continue"; `TC-07/final.png`), so it cannot be clicked. The shopper indeed cannot proceed to checkout steps. | Open question 3 (mechanism unspecified) — AC/test design question, not a defect |

**Observation outside this story's cases (not filed)**: the header cart badge shows **0** while the cart holds 1 iMac (`TC-04/final.png`, `TC-02/final.png`) — shared header/cart component; belongs to whichever story covers the mini-cart/cart count.

No new product bug was found by this run; no Jira writes were made.
