# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:20 (7.4 min) |
| Result | 8 ⚠️ Error · 1 ✅ Passed · 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-42 | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-43 | ✅ Passed | 2/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-44 | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-45 | ❌ Failed | 1/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-46 | ❌ Failed | 1/3 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-47 | ⚠️ Error | - | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-48 | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-49 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-50 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-51 | ⚠️ Error | - | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | PRAC-52 | ⚠️ Error | - | [video](TC-11/recording.avi) · [final](TC-11/final.png) |

## TC-01 — Selecting the required "Size" option and adding to cart succeeds

**Verdict:** ⚠️ Error · 42.5s · Step 2 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) | done | [step 1](TC-01/step-01.png) |
| 2 | Select "Large (+$18.00)" from the required "Size" dropdown | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-01/step-02.png) |

## TC-02 — Adding to cart without choosing the required "Size" option shows an inline error

**Verdict:** ✅ Passed · 52.5s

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

**Verdict:** ⚠️ Error · 35.7s · Step 2 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" | done | [step 1](TC-03/step-01.png) |
| 2 | Select "Large (+$18.00)" from the "Size" dropdown | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-03/step-02.png) |

## TC-04 — An out-of-stock product shows an "Out Of Stock" availability badge

**Verdict:** ❌ Failed · 31.9s

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the `MacBook Air` product page (product_id=44) | done | [step 1](TC-04/step-01.png) |
| 2 | Read the product's stated availability | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The availability line reads "Out Of Stock" | `textContains`  "Availability: Out Of Stock" | …uct Code: Product 17 Reward Points: 700 Availability: Out Of Stock 0 reviews / Write a review $1,202.00 Ex… | ✅ |
| ... and is rendered as a highlighted badge rather than plain text. | `visible` xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock']  | No visible element for xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## TC-05 — The purchase buttons on an out-of-stock product are disabled and relabelled

**Verdict:** ❌ Failed · 59.0s

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `MacBook Air` product page (product_id=44), whose availability is "Out Of Stock" | done | [step 1](TC-05/step-01.png) |
| 2 | Look at the primary "Add to Cart" control | done | [step 2](TC-05/step-02.png) |
| 3 | Look at the "Buy now" control | done | [step 3](TC-05/step-03.png) |
| 4 | Attempt to click the "Add to Cart" control | done | [step 4](TC-05/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. Both controls are disabled (Add to Cart + Buy now: 2 disabled purchase buttons) | `countEquals` xpath=//*[@id='content']//button[@disabled][contains(@class,'cart') or contains(@class,'buy') or @id='button-cart'] "2" | 0 | ❌ |
| 2. Both controls are labelled "Out Of Stock" instead of "Add to Cart" / "Buy now" | `countEquals` xpath=//*[@id='content']//button[normalize-space()='Out Of Stock' or normalize-space()='OUT OF STOCK'] "2" | 0 | ❌ |
| 3. Clicking has no effect — the product cannot be added to the cart, and no backorder is offered | `textNotContains`  "Success: You have added MacBook Air" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software MacBook Air MacBook Air Brand: Apple Pro… | ✅ |

## TC-06 — Choosing a Size after the validation error clears the error and adds the product

**Verdict:** ⚠️ Error · 39.1s · Step 2 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) and has already triggered the "Size required!" error by clicking "Add to Cart" with no option chosen (TC-02) | done | [step 1](TC-06/step-01.png) |
| 2 | Select "Large (+$18.00)" from the "Size" dropdown | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-06/step-02.png) |

## TC-07 — Selecting a Size variant with a price reduction lowers the displayed price

**Verdict:** ⚠️ Error · 44.8s · Step 2 could not be performed: Cannot locate element with text: Small (-$13.20); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" | done | [step 1](TC-07/step-01.png) |
| 2 | Select "Small (-$13.20)" from the "Size" dropdown | ⚠️ Cannot locate element with text: Small (-$13.20); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-07/step-02.png) |

## TC-08 — Switching between two Size variants recalculates from the base price, not cumulatively

**Verdict:** ⚠️ Error · 17.3s · Step 1 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$18.00)" already selected, so the displayed price is "$140.00" | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## TC-09 — Returning the Size dropdown to its placeholder restores the base price

**Verdict:** ⚠️ Error · 45.7s · Step 1 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$18.00)" already selected, so the displayed price is "$140.00" | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-09/step-01.png) |

## TC-10 — The chosen Size is recorded against the product in the cart

**Verdict:** ⚠️ Error · 35.0s · Step 2 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-10/console.log) — 0 errors/warnings · [network](TC-10/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with an empty cart (fresh browser session) | done | [step 1](TC-10/step-01.png) |
| 2 | Select "Large (+$18.00)" from the "Size" dropdown | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-10/step-02.png) |

## TC-11 — The quantity field refuses a non-numeric value

**Verdict:** ⚠️ Error · 41.1s · Step 1 could not be performed: Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-11/console.log) — 0 errors/warnings · [network](TC-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$18.00)" selected in the "Size" dropdown | ⚠️ Cannot locate element with text: Large (+$18.00); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-11/step-01.png) |

## Reviewer notes

**Site has changed since the cases were written (2026-09-11).** The product page is now a different theme: no duplicated mobile buy box, no "Buy now" button, availability is plain text, and the "Size" dropdown on product_id=89 offers `Small (-$15.20)`, `Small (+$22.40)`, `Small (+$14.00)`, `Medium (-$30.80)`, `Large (+$20.00)` (order varies per load). The case file's `Large (+$18.00)`, `Small (+$12.00)` and `Small (-$13.20)` no longer exist, so every case that selects them ends in **Error** at that step (TC-01, TC-03, TC-06..TC-11). Steps and values were kept verbatim; nothing was softened.

**Supplemental exploratory checks** (`supplemental/`, re-run in `supplemental-rerun/`, and `bug-repro/`) repeated the blocked cases' intent with the live labels. They are evidence only, not case verdicts:
- AC-03 / TC-03, TC-07, TC-08, TC-09 intent: the main price stays at **$122.00** after selecting `Large (+$20.00)` or `Small (-$15.20)` → product defect, `BugReports/PRAC-3/BUG-01`.
- Option labels are $2.00 above what the cart charges (Large → cart $140.00 = +$18; Small (+$14.00) → $134.00 = +$12). This is why the case values went missing → `BUG-02`.
- TC-01 / TC-10 intent: adding with a Size works and the cart records "Size: Large" (would pass). Cart line total is 2 × $140.00 = **$278.00** and 2 × $134.00 = **$266.00** (order Total right) → `BUG-03`.
- TC-11 intent: quantity field keeps "abc" → `BUG-05` (Low; no AC behind TC-11).

**Per-case review**
| Case | Verdict | Review |
|---|---|---|
| TC-02 | Passed | final.png: red-bordered dropdown with "Size required!" directly beneath it; no toast. Visual position confirmed. |
| TC-04 | Failed | Confirmed: "Availability: Out Of Stock" is plain text, no badge element → `BUG-04` (AC-04 requires a badge). |
| TC-05 | Failed (**override: check 3 also fails**) | Neither control is disabled or relabelled; there is no "Buy now" control. Check 3 reported pass only because the success toast is transient and gone by check time (runner limitation, even after shortening the wait to 800 ms and switching the check to body text — plan fixes made). step-04.png shows "Success: You have added MacBook Air to your shopping cart!", and the cart then lists MacBook Air flagged `***`. Blocking vs backorder is **Open question 4** (AC itself unresolved), so TC-05 is listed as an AC dispute; the badge/flag part is in `BUG-04`. |
| TC-01, TC-03, TC-06..TC-11 | Error | Option label in the case no longer offered (see above; caused by/linked to `BUG-02`). |

**Infrastructure:** the first pass had two WebDriver 60 s timeouts (TC-01, TC-05) from machine load (several runners in parallel); a `--case` re-run overwrote report.md, so the whole plan was re-run — this report is that full run.

**Open questions:** TC-01/TC-02 only cover the select dropdown (Open question 1 — radio/checkbox/text/date options do not exist). TC-05 depends on Open question 4.

**Cross-story observations:** the header cart badge stays at **0** after items are added (also on the cart page); the cart page logs `TypeError: $(...).observe is not a function` on every load.
