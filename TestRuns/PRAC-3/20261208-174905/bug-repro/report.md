# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md - bug reproduction (TC-03, TC-04, TC-05, TC-07..TC-11 + supplemental)` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:23 (4.4 min) |
| Result | 5 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-01 | - | ❌ Failed | 0/1 | [video](BUG-01/recording.avi) · [final](BUG-01/final.png) |
| BUG-02 | - | ❌ Failed | 0/1 | [video](BUG-02/recording.avi) · [final](BUG-02/final.png) |
| BUG-03 | - | ❌ Failed | 2/3 | [video](BUG-03/recording.avi) · [final](BUG-03/final.png) |
| BUG-04 | - | ❌ Failed | 0/2 | [video](BUG-04/recording.avi) · [final](BUG-04/final.png) |
| BUG-05 | - | ❌ Failed | 0/1 | [video](BUG-05/recording.avi) · [final](BUG-05/final.png) |

## BUG-01 — Main price does not update when a Size option with a surcharge is selected

**Verdict:** ❌ Failed · 30.0s

**Logs:** [console](BUG-01/console.log) — 0 errors/warnings · [network](BUG-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open Apple Cinema 30" (product_id=89) and read the main price | done | [step 1](BUG-01/step-01.png) |
| 2 | Select "Large (+$20.00)" in the Size dropdown | done | [step 2](BUG-01/step-02.png) |
| 3 | Scroll back to the main price and observe it | done | [step 3](BUG-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-03 / TC-03: the main price updates to include the surcharge (no longer $122.00) | `textNotContains` xpath=//h1/following::h2[1] "$122.00" | $122.00 | ❌ |

## BUG-02 — Size option label surcharge differs from the surcharge charged in the cart

**Verdict:** ❌ Failed · 42.8s

**Logs:** [console](BUG-02/console.log) — 1 errors/warnings · [network](BUG-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open Apple Cinema 30" (product_id=89); base price $122.00 | done | [step 1](BUG-02/step-01.png) |
| 2 | Select "Large (+$20.00)" in the Size dropdown | done | [step 2](BUG-02/step-02.png) |
| 3 | Click Add to Cart (default quantity 2) | done | [step 3](BUG-02/step-03.png) |
| 4 | Open the shopping cart and read the unit price | done | [step 4](BUG-02/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Unit price = $122.00 + labelled $20.00 = $142.00 | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[4] "$142.00" | $140.00 | ❌ |

## BUG-03 — Cart line total is not quantity x unit price

**Verdict:** ❌ Failed · 77.6s

**Logs:** [console](BUG-03/console.log) — 1 errors/warnings · [network](BUG-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open Apple Cinema 30" (product_id=89) | done | [step 1](BUG-03/step-01.png) |
| 2 | Select "Small (+$14.00)" in the Size dropdown | done | [step 2](BUG-03/step-02.png) |
| 3 | Click Add to Cart (default quantity 2) | done | [step 3](BUG-03/step-03.png) |
| 4 | Open the shopping cart | done | [step 4](BUG-03/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) the line quantity is 2 | `valueEquals` xpath=//*[@id='shopping-cart']//tbody/tr[1]//input[@type='text'] "2" | 2 | ✅ |
| (context) the unit price shown | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[4] "$134.00" | $134.00 | ✅ |
| Line total = 2 x $134.00 = $268.00 | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[5] "$268.00" | $266.00 | ❌ |

## BUG-04 — Out-of-stock product page has no badge and Add to Cart stays enabled and unflagged

**Verdict:** ❌ Failed · 73.4s

**Logs:** [console](BUG-04/console.log) — 1 errors/warnings · [network](BUG-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open MacBook Air (product_id=44) | done | [step 1](BUG-04/step-01.png) |
| 2 | Read the availability line | done | [step 2](BUG-04/step-02.png) |
| 3 | Click Add to Cart | done | [step 3](BUG-04/step-03.png) |
| 4 | Open the shopping cart | done | [step 4](BUG-04/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-04 / TC-04: an out-of-stock badge is displayed | `visible` xpath=//*[contains(@class,'badge')][contains(normalize-space(),'Out Of Stock')]  | No visible element for xpath=//*[contains(@class,'badge')][contains(normalize-space(),'Out Of Stock')] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| AC-04: primary purchase action disabled or flagged — (context) the product did not reach the cart | `countEquals` xpath=//*[@id='shopping-cart']//a[normalize-space()='MacBook Air'] "0" | 1 | ❌ |

## BUG-05 — Quantity field accepts letters

**Verdict:** ❌ Failed · 37.8s

**Logs:** [console](BUG-05/console.log) — 0 errors/warnings · [network](BUG-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open Apple Cinema 30" (product_id=89) and select "Large (+$20.00)" | done | [step 1](BUG-05/step-01.png) |
| 2 | Clear the quantity field | done | [step 2](BUG-05/step-02.png) |
| 3 | Type "abc" into the quantity field | done | [step 3](BUG-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| TC-11: the field rejects letters and is left empty | `valueEquals` css=#input-quantity "" | abc | ❌ |
