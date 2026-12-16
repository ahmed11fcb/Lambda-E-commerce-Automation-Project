# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 17:00 (12.3 min) |
| Result | 4 ✅ Passed · 5 ❌ Failed · 2 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-42 | ✅ Passed | 2/2 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-43 | ✅ Passed | 2/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-44 | ❌ Failed | 0/1 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-45 | ❌ Failed | 1/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-46 | ❌ Failed | 0/3 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-47 | ✅ Passed | 2/2 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-48 | ❌ Failed | 0/1 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-49 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-50 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-51 | ✅ Passed | 2/2 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | PRAC-52 | ❌ Failed | 0/1 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |

## TC-01 — Selecting the required "Size" option and adding to cart succeeds

**Verdict:** ✅ Passed · 56.0s

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) | done | [step 1](TC-01/step-01.png) |
| 2 | Select "Large (+$20.00)" from the required "Size" dropdown | done | [step 2](TC-01/step-02.png) |
| 3 | Leave the quantity field at its default value | done | [step 3](TC-01/step-03.png) |
| 4 | Click "Add to Cart" | done | [step 4](TC-01/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A success notification confirms `Apple Cinema 30"` was added to the shopping cart | `textContains` css=.alert-success "Apple Cinema 30" to your shopping cart" | Success: You have added Apple Cinema 30" to your shopping cart ! | ✅ |
| 2. No inline validation error is shown against the "Size" dropdown | `textNotContains`  "Size required!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-02 — Adding to cart without choosing the required "Size" option shows an inline error

**Verdict:** ✅ Passed · 24.6s

**Logs:** [console](TC-02/console.log) — 0 errors/warnings · [network](TC-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with the "Size" dropdown left on "--- Please Select ---" | done | [step 1](TC-02/step-01.png) |
| 2 | Leave the required "Size" dropdown on its "--- Please Select ---" placeholder | done | [step 2](TC-02/step-02.png) |
| 3 | Click "Add to Cart" | done | [step 3](TC-02/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The product is not added to the cart — no success notification appears | `countEquals` css=.alert-success "0" | 0 | ✅ |
| 2. The message "Size required!" appears inline, directly beneath the "Size" dropdown | `visible` xpath=//select[@id='input-option-241']/following::*[normalize-space()='Size required!'][1]  | visible | ✅ |

## TC-03 — Selecting a Size variant with a surcharge raises the displayed price

**Verdict:** ❌ Failed · 23.6s

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" | done | [step 1](TC-03/step-01.png) |
| 2 | Select "Large (+$20.00)" from the "Size" dropdown | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The main product price updates from "$122.00" to "$142.00" — the base price plus the $20.00 surcharge shown on the option label — without the page reloading. | `textEquals` xpath=//h1/following::h2[1] "$142.00" | $122.00 | ❌ |

## TC-04 — An out-of-stock product shows an "Out Of Stock" availability badge

**Verdict:** ❌ Failed · 34.1s

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the `MacBook Air` product page (product_id=44) | done | [step 1](TC-04/step-01.png) |
| 2 | Read the product's stated availability | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The availability line reads "Out Of Stock" | `textContains`  "Availability: Out Of Stock" | …uct Code: Product 17 Reward Points: 700 Availability: Out Of Stock 0 reviews / Write a review $1,202.00 Ex… | ✅ |
| ... and is rendered as a highlighted badge rather than plain text. | `visible` xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock']  | No visible element for xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## TC-05 — The "Add to Cart" button on an out-of-stock product is disabled and relabelled

**Verdict:** ❌ Failed · 33.4s

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `MacBook Air` product page (product_id=44), whose availability is "Out Of Stock" | done | [step 1](TC-05/step-01.png) |
| 2 | Look at the "Add to Cart" button — the product page's only purchase control | done | [step 2](TC-05/step-02.png) |
| 3 | Attempt to click the "Add to Cart" button | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 3. Clicking has no effect — the product cannot be added to the cart, and no backorder is offered (checked first, while any notification is still on screen) | `textNotContains`  "Success: You have added MacBook Air" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software MacBook Air MacBook Air Brand: Apple Pro… | ❌ |
| 1. The button is disabled | `countEquals` xpath=//button[@id='button-cart'][@disabled] "1" | 0 | ❌ |
| 2. The button is labelled "Out Of Stock" instead of "Add to Cart" | `textEquals` css=#button-cart "Out Of Stock" | ADD TO CART | ❌ |

## TC-06 — Choosing a Size after the validation error clears the error and adds the product

**Verdict:** ✅ Passed · 21.4s

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) and has already triggered the "Size required!" error by clicking "Add to Cart" with no option chosen (TC-02) | done | [step 1](TC-06/step-01.png) |
| 2 | Select "Large (+$20.00)" from the "Size" dropdown | done | [step 2](TC-06/step-02.png) |
| 3 | Click "Add to Cart" | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A success notification confirms the product was added to the shopping cart | `textContains` css=.alert-success "to your shopping cart" | Success: You have added Apple Cinema 30" to your shopping cart ! | ✅ |
| 2. The "Size required!" message is no longer displayed | `textNotContains`  "Size required!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-07 — Selecting a Size variant with a price reduction lowers the displayed price

**Verdict:** ❌ Failed · 16.8s

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" | done | [step 1](TC-07/step-01.png) |
| 2 | Select "Small (-$15.20)" from the "Size" dropdown | done | [step 2](TC-07/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The main product price updates from "$122.00" to "$106.80" — the base price less the $15.20 shown on the option label. | `textEquals` xpath=//h1/following::h2[1] "$106.80" | $122.00 | ❌ |

## TC-08 — Switching between two Size variants recalculates from the base price, not cumulatively

**Verdict:** ⚠️ Error · 32.9s · Step 1 could not be performed: No visible element for xpath=//h1/following::h2[1][normalize-space()='$142.00'] after 5s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" already selected, so the displayed price is "$142.00" | ⚠️ No visible element for xpath=//h1/following::h2[1][normalize-space()='$142.00'] after 5s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## TC-09 — Returning the Size dropdown to its placeholder restores the base price

**Verdict:** ⚠️ Error · 37.5s · Step 1 could not be performed: No visible element for xpath=//h1/following::h2[1][normalize-space()='$142.00'] after 5s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" already selected, so the displayed price is "$142.00" | ⚠️ No visible element for xpath=//h1/following::h2[1][normalize-space()='$142.00'] after 5s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-09/step-01.png) |

## TC-10 — The chosen Size is recorded against the product in the cart

**Verdict:** ✅ Passed · 44.8s

**Logs:** [console](TC-10/console.log) — 1 errors/warnings · [network](TC-10/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with an empty cart (fresh browser session) | done | [step 1](TC-10/step-01.png) |
| 2 | Select "Large (+$20.00)" from the "Size" dropdown | done | [step 2](TC-10/step-02.png) |
| 3 | Click "Add to Cart" | done | [step 3](TC-10/step-03.png) |
| 4 | Open the shopping cart page | done | [step 4](TC-10/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The cart lists `Apple Cinema 30"` | `textContains` css=#shopping-cart "Apple Cinema 30"" | …IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL Apple Cinema 30" - Model: Product 15 - Size: Large - Rew… | ✅ |
| 2. The line item records the chosen option — "Size: Large" — beneath the product name | `textContains` css=#shopping-cart "Size: Large" | … Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200 $140.00 $278.00 Su… | ✅ |

## TC-11 — The quantity field refuses a non-numeric value

**Verdict:** ❌ Failed · 27.4s

**Logs:** [console](TC-11/console.log) — 0 errors/warnings · [network](TC-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" selected in the "Size" dropdown | done | [step 1](TC-11/step-01.png) |
| 2 | Clear the quantity field | done | [step 2](TC-11/step-02.png) |
| 3 | Type "abc" into the quantity field | done | [step 3](TC-11/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The quantity field does not hold "abc" — the typed text is rejected and the field is left empty | `valueEquals` css=#input-quantity "" | abc | ❌ |
