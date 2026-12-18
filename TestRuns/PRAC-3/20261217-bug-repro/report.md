# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:21 (1.5 min) |
| Result | 3 ❌ Failed · 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-06 | - | ❌ Failed | 2/3 | [video](BUG-06/recording.avi) · [final](BUG-06/final.png) |
| BUG-06c | - | ❌ Failed | 0/1 | [video](BUG-06c/recording.avi) · [final](BUG-06c/final.png) |
| BUG-06b | - | ✅ Passed | 2/2 | [video](BUG-06b/recording.avi) · [final](BUG-06b/final.png) |
| TC-14 | - | ❌ Failed | 2/3 | [video](TC-14/recording.avi) · [final](TC-14/final.png) |

## BUG-06 — TC-19: Apple Cinema 30" product_id=42 offers a selectable Size value

**Verdict:** ❌ Failed · 11.9s

**Logs:** [console](BUG-06/console.log) — 3 errors/warnings · [network](BUG-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Apple Cinema 30" product page (product_id=42) | done | [step 1](BUG-06/step-01.png) |
| 2 | Scroll to the required "Size" dropdown and read its values | done | [step 2](BUG-06/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. Besides "--- Please Select ---", the Size dropdown offers at least one value (TC-19) | `countAtLeast` css=#input-option-231 option "2" | 1 | ❌ |
| (context) the dropdown's entire option text is the placeholder | `textEquals` css=#input-option-231 "--- Please Select ---" | --- Please Select --- | ✅ |
| (context) Size is the only option dropdown on the page | `countEquals` css=#form-product select "1" | 1 | ✅ |

## BUG-06c — Apple Cinema 30" product_id=42 can be added to the cart at its default quantity

**Verdict:** ❌ Failed · 17.3s

**Logs:** [console](BUG-06c/console.log) — 4 errors/warnings · [network](BUG-06c/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Apple Cinema 30" product page (product_id=42) | done | [step 1](BUG-06c/step-01.png) |
| 2 | Leave the quantity at its default "2" and click "Add to Cart" | done | [step 2](BUG-06c/step-02.png) |
| 3 | Open the shopping cart page | done | [step 3](BUG-06c/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 2. The product can be added and the cart lists Apple Cinema 30" | `textContains` css=#content "Apple Cinema 30" | Shopping Cart Your shopping cart is empty! Continue | ❌ |

## BUG-06b — (context) Add to Cart on product_id=42 shows the required-option error

**Verdict:** ✅ Passed · 16.4s

**Logs:** [console](BUG-06b/console.log) — 3 errors/warnings · [network](BUG-06b/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Apple Cinema 30" product page (product_id=42) | done | [step 1](BUG-06b/step-01.png) |
| 2 | Click "Add to Cart" with the Size dropdown on its only entry | done | [step 2](BUG-06b/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) "Size required!" appears beneath the Size dropdown | `visible` xpath=//form[@id='form-product']//select/following::*[normalize-space()='Size required!'][1]  | visible | ✅ |
| (context) no success notification | `countEquals` css=.alert-success "0" | 0 | ✅ |

## TC-14 — Cart Unit Price includes the Large (+$20.00) surcharge (product_id=89)

**Verdict:** ❌ Failed · 42.8s

**Logs:** [console](TC-14/console.log) — 4 errors/warnings · [network](TC-14/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Apple Cinema 30" product page (product_id=89) | done | [step 1](TC-14/step-01.png) |
| 2 | Select "Large (+$20.00)" from the "Size" dropdown | done | [step 2](TC-14/step-02.png) |
| 3 | Leave the quantity at its default and click "Add to Cart" | done | [step 3](TC-14/step-03.png) |
| 4 | Open the shopping cart page and read the Unit Price | done | [step 4](TC-14/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) the line records Size: Large | `textContains` css=#content "Size: Large" | … Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200 $140.00 $278.00 Su… | ✅ |
| 1. Unit Price reads $142.00 ($122.00 + $20.00) (TC-14) | `textContains` css=#content "$142.00" | Shopping Cart (25.00kg) IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200 $140.00 $278.00 Sub-Total $230.00 Eco Tax (-2.00) $4.00 VAT (20%) $46.00 Total $280.00 What would you like to do next? Choose if you have a discount code or reward … | ❌ |
| (context) the cart shows $140.00 (PRAC-99 value) | `textContains` css=#content "$140.00" | …t 15 - Size: Large - Reward Points: 200 $140.00 $278.00 Sub-Total $230.00 Eco Tax (-2.0… | ✅ |
