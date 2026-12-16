# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md - supplemental exploratory checks using the live option variants (not test-case verdicts)` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:16 (6.1 min) |
| Result | 6 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| SUP-03 | - | ❌ Failed | 0/2 | [video](SUP-03/recording.avi) · [final](SUP-03/final.png) |
| SUP-07 | - | ❌ Failed | 0/2 | [video](SUP-07/recording.avi) · [final](SUP-07/final.png) |
| SUP-01 | - | ❌ Failed | 2/4 | [video](SUP-01/recording.avi) · [final](SUP-01/final.png) |
| SUP-01b | - | ❌ Failed | 0/2 | [video](SUP-01b/recording.avi) · [final](SUP-01b/final.png) |
| SUP-11 | - | ❌ Failed | 0/1 | [video](SUP-11/recording.avi) · [final](SUP-11/final.png) |
| SUP-05 | - | ❌ Failed | 1/2 | [video](SUP-05/recording.avi) · [final](SUP-05/final.png) |

## SUP-03 — (supplemental to TC-03/AC-03) Live 'Large' variant: does the main price update on option change?

**Verdict:** ❌ Failed · 52.7s

**Logs:** [console](SUP-03/console.log) — 0 errors/warnings · [network](SUP-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Read the base price on product_id=89 | done | [step 1](SUP-03/step-01.png) |
| 2 | Select the live "Large (+$20.00)" variant from the Size dropdown | done | [step 2](SUP-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-03: the displayed main product price updates dynamically to reflect the surcharge (no longer $122.00) | `textNotContains` xpath=//h1/following::h2[1] "$122.00" | $122.00 | ❌ |
| Label arithmetic: $122.00 + $20.00 = $142.00 | `textEquals` xpath=//h1/following::h2[1] "$142.00" | $122.00 | ❌ |

## SUP-07 — (supplemental to TC-07/AC-03) Live price-reducing variant

**Verdict:** ❌ Failed · 49.2s

**Logs:** [console](SUP-07/console.log) — 0 errors/warnings · [network](SUP-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Select the live "Small (-$15.20)" variant from the Size dropdown | done | [step 1](SUP-07/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-03: the displayed price updates (no longer $122.00) | `textNotContains` xpath=//h1/following::h2[1] "$122.00" | $122.00 | ❌ |
| Label arithmetic: $122.00 - $15.20 = $106.80 | `textEquals` xpath=//h1/following::h2[1] "$106.80" | $122.00 | ❌ |

## SUP-01 — (supplemental to TC-01/TC-10) Live Large variant added to cart; cart records Size and charges the labelled surcharge

**Verdict:** ❌ Failed · 50.5s

**Logs:** [console](SUP-01/console.log) — 1 errors/warnings · [network](SUP-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Select the live "Large (+$20.00)" variant | done | [step 1](SUP-01/step-01.png) |
| 2 | Leave quantity at its default and click Add to Cart | done | [step 2](SUP-01/step-02.png) |
| 3 | Open the shopping cart page | done | [step 3](SUP-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context, TC-01 intent) the cart lists Apple Cinema 30" | `textContains` css=#shopping-cart "Apple Cinema 30"" | …IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL Apple Cinema 30" - Model: Product 15 - Size: Large - Rew… | ✅ |
| (context, TC-10 intent) the line item records Size: Large | `textContains` css=#shopping-cart "Size: Large" | … Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200 $140.00 $278.00 Su… | ✅ |
| Unit price = base $122.00 + labelled surcharge $20.00 = $142.00 | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[4] "$142.00" | $140.00 | ❌ |
| Line total = quantity 2 x unit price | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[5] "$284.00" | $278.00 | ❌ |

## SUP-01b — (supplemental) Live Small (+$14.00) variant: cart unit price matches the dropdown label

**Verdict:** ❌ Failed · 118.4s

**Logs:** [console](SUP-01b/console.log) — 1 errors/warnings · [network](SUP-01b/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Select the live "Small (+$14.00)" variant | done | [step 1](SUP-01b/step-01.png) |
| 2 | Click Add to Cart | done | [step 2](SUP-01b/step-02.png) |
| 3 | Open the shopping cart page | done | [step 3](SUP-01b/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Unit price = base $122.00 + labelled surcharge $14.00 = $136.00 | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[4] "$136.00" | $134.00 | ❌ |
| Line total = quantity 2 x unit price = $272.00 | `textContains` xpath=//*[@id='shopping-cart']//tbody/tr[1]/td[5] "$272.00" | $266.00 | ❌ |

## SUP-11 — (supplemental to TC-11) Quantity field with the live Large variant selected

**Verdict:** ❌ Failed · 45.7s

**Logs:** [console](SUP-11/console.log) — 0 errors/warnings · [network](SUP-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Select the live "Large (+$20.00)" variant | done | [step 1](SUP-11/step-01.png) |
| 2 | Clear the quantity field | done | [step 2](SUP-11/step-02.png) |
| 3 | Type "abc" into the quantity field | done | [step 3](SUP-11/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| TC-11: the field does not hold "abc" and is left empty | `valueEquals` css=#input-quantity "" | abc | ❌ |

## SUP-05 — (supplemental to TC-04/TC-05) Out-of-stock MacBook Air: add to cart and view the cart

**Verdict:** ❌ Failed · 49.3s

**Logs:** [console](SUP-05/console.log) — 1 errors/warnings · [network](SUP-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open MacBook Air (product_id=44) | done | [step 1](SUP-05/step-01.png) |
| 2 | Click Add to Cart | done | [step 2](SUP-05/step-02.png) |
| 3 | Open the shopping cart page | done | [step 3](SUP-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-04: out-of-stock product is blocked or flagged — (context) does it reach the cart? | `countEquals` xpath=//*[@id='shopping-cart']//a[normalize-space()='MacBook Air'] "0" | 1 | ❌ |
| (context) if it is in the cart, the cart flags the stock problem | `textContains` css=#content "not available in the desired quantity or not in stock" | Products marked with *** are not available in the desired quantity or not in stock! Shopping Cart (0.00kg) IMAGE PRODUCT Q… | ✅ |
