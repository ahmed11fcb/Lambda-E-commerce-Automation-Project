# Test execution — PRAC-26

| | |
|---|---|
| Source | `TestCases/PRAC-26-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:58 (12.1 min) |
| Result | 7 ❌ Failed · 5 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-88 | ❌ Failed | 6/7 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-89 | ✅ Passed | 6/6 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-90 | ❌ Failed | 2/3 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-91 | ✅ Passed | 4/4 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-92 | ❌ Failed | 4/6 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-93 | ❌ Failed | 3/4 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ✅ Passed | 6/6 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ✅ Passed | 3/3 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ✅ Passed | 5/5 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ❌ Failed | 5/6 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | - | ❌ Failed | 5/6 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12 | - | ❌ Failed | 0/1 | [video](TC-12/recording.avi) · [final](TC-12/final.png) |

## TC-01 — Updating an item's quantity recalculates its line total and the cart totals

**Verdict:** ❌ Failed · 26.6s

**Logs:** [console](TC-01/console.log) — 6 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line at quantity "1" | done | [step 1](TC-01/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "2" | done | [step 2](TC-01/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The quantity field for "MacBook" reads "2" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "2" | 2 | ✅ |
| 2. The "Unit Price" column still reads "$602.00" and the "Total" column now reads "$1,204.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[4] "$602.00" | $602.00 | ✅ |
| 2. The "Unit Price" column still reads "$602.00" and the "Total" column now reads "$1,204.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$1,204.00" | $1,202.00 | ❌ |
| 3. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,204.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$1,000.00" | $1,000.00 | ✅ |
| 3. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,204.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$1,204.00" | $1,204.00 | ✅ |
| 4. "MacBook" is still the only line in the cart | `countEquals` xpath=//div[@id='output-cart']//tbody/tr "1" | 1 | ✅ |
| 4. "MacBook" is still the only line in the cart | `visible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity']  | visible | ✅ |

## TC-02 — Removing one of two items deletes it and updates the totals

**Verdict:** ✅ Passed · 46.9s

**Logs:** [console](TC-02/console.log) — 6 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" — "Sub-Total" "$1,500.00", "Total" "$1,804.00" | done | [step 1](TC-02/step-01.png) |
| 2 | Click the "Remove" control on the "MacBook" line | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line disappears and "Sony VAIO" is the only line left | `notVisible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity']  | not visible | ✅ |
| 1. The "MacBook" line disappears and "Sony VAIO" is the only line left | `countEquals` xpath=//div[@id='output-cart']//tbody/tr "1" | 1 | ✅ |
| 1. The "MacBook" line disappears and "Sony VAIO" is the only line left | `visible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='Sony VAIO']]//input[@name='quantity']  | visible | ✅ |
| 2. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,202.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$1,000.00" | $1,000.00 | ✅ |
| 2. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,202.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$1,202.00" | $1,202.00 | ✅ |
| 3. The empty-cart message is not shown | `textNotContains` css=#content "Your shopping cart is empty!" | Shopping Cart (0.00kg) IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL Sony VAIO - Model: Product 19 $1,202.00 $1,202.00 Sub-Total $1,000.00 Eco Tax (-2.00) $2.00 VAT (20%) $200.00 Total $1,202.00 What would you like to do next? Choose if you have a discount code or reward points you want to use or would li… | ✅ |

## TC-03 — Removing the only item in the cart empties it

**Verdict:** ❌ Failed · 54.1s

**Logs:** [console](TC-03/console.log) — 7 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line | done | [step 1](TC-03/step-01.png) |
| 2 | Click the "Remove" control on the "MacBook" line | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The cart page reads "Your shopping cart is empty!" | `textContains` css=#content "Your shopping cart is empty!" | Shopping Cart Your shopping cart is empty! Continue | ✅ |
| 2. No cart line table is rendered any more | `countEquals` css=#output-cart table "0" | 0 | ✅ |
| 3. The header cart summary reads "0 item(s) - $0.00" | `textContains` css=header.pg-header "0 item(s) - $0.00" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 | ❌ |

## TC-04 — Opening an empty cart shows the empty-cart state

**Verdict:** ✅ Passed · 97.1s

**Logs:** [console](TC-04/console.log) — 4 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the cart page | done | [step 1](TC-04/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The page reads "Your shopping cart is empty!" | `textContains` css=#content "Your shopping cart is empty!" | Shopping Cart Your shopping cart is empty! Continue | ✅ |
| 2. A "Continue" button is shown, linking to the store homepage (index.php?route=common/home) | `visible` xpath=//div[@id='content']//a[normalize-space()='Continue'][contains(@href,'route=common/home')]  | visible | ✅ |
| 3. Neither the "Use Coupon Code" nor the "Estimate Shipping & Taxes" panel is shown | `notVisible` text="Use Coupon Code"  | not visible | ✅ |
| 3. Neither the "Use Coupon Code" nor the "Estimate Shipping & Taxes" panel is shown | `notVisible` text="Estimate Shipping & Taxes"  | not visible | ✅ |

## TC-05 — Updating the quantities of two different items recalculates both lines and the cart totals

**Verdict:** ❌ Failed · 75.9s

**Logs:** [console](TC-05/console.log) — 6 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" | done | [step 1](TC-05/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "2" and click the "Update" control on that line | done | [step 2](TC-05/step-02.png) |
| 3 | Replace the quantity of the "Sony VAIO" line with "3" and click the "Update" control on that line | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line reads quantity "2" with a "Total" of "$1,204.00" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "2" | 2 | ✅ |
| 1. The "MacBook" line reads quantity "2" with a "Total" of "$1,204.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$1,204.00" | $1,202.00 | ❌ |
| 2. The "Sony VAIO" line reads quantity "3" with a "Total" of "$3,606.00" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='Sony VAIO']]//input[@name='quantity'] "3" | 3 | ✅ |
| 2. The "Sony VAIO" line reads quantity "3" with a "Total" of "$3,606.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='Sony VAIO']]/td[5] "$3,606.00" | $3,602.00 | ❌ |
| 3. The cart's "Sub-Total" reads "$4,000.00" and its "Total" reads "$4,810.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$4,000.00" | $4,000.00 | ✅ |
| 3. The cart's "Sub-Total" reads "$4,000.00" and its "Total" reads "$4,810.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$4,810.00" | $4,810.00 | ✅ |

## TC-06 — An updated quantity survives a refresh of the cart page

**Verdict:** ❌ Failed · 59.5s

**Logs:** [console](TC-06/console.log) — 7 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line | done | [step 1](TC-06/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "2" and click "Update" | done | [step 2](TC-06/step-02.png) |
| 3 | Refresh the browser page | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line still reads quantity "2" with a "Total" of "$1,204.00" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "2" | 2 | ✅ |
| 1. The "MacBook" line still reads quantity "2" with a "Total" of "$1,204.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$1,204.00" | $1,202.00 | ❌ |
| 2. The cart's "Sub-Total" still reads "$1,000.00" and its "Total" "$1,204.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$1,000.00" | $1,000.00 | ✅ |
| 2. The cart's "Sub-Total" still reads "$1,000.00" and its "Total" "$1,204.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$1,204.00" | $1,204.00 | ✅ |

## TC-07 — Setting an item's quantity to "0" removes it from the cart

**Verdict:** ✅ Passed · 50.9s

**Logs:** [console](TC-07/console.log) — 6 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" | done | [step 1](TC-07/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "0" | done | [step 2](TC-07/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-07/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line is gone from the cart — the store treats a quantity of "0" as a removal | `notVisible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity']  | not visible | ✅ |
| 2. No validation message is shown | `countEquals` xpath=//div[contains(@class,'alert-danger') or contains(@class,'alert-warning') or contains(@class,'invalid-feedback') or contains(@class,'text-danger')][not(contains(.,'Products marked with ***'))][not(normalize-space()='***')] "0" | 0 | ✅ |
| 3. "Sony VAIO" is left as the only line, with "Sub-Total" "$1,000.00" and "Total" "$1,202.00" | `countEquals` xpath=//div[@id='output-cart']//tbody/tr "1" | 1 | ✅ |
| 3. "Sony VAIO" is left as the only line, with "Sub-Total" "$1,000.00" and "Total" "$1,202.00" | `visible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='Sony VAIO']]//input[@name='quantity']  | visible | ✅ |
| 3. "Sony VAIO" is left as the only line, with "Sub-Total" "$1,000.00" and "Total" "$1,202.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$1,000.00" | $1,000.00 | ✅ |
| 3. "Sony VAIO" is left as the only line, with "Sub-Total" "$1,000.00" and "Total" "$1,202.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$1,202.00" | $1,202.00 | ✅ |

## TC-08 — Setting an item's quantity to a non-numeric value removes it from the cart

**Verdict:** ✅ Passed · 79.4s

**Logs:** [console](TC-08/console.log) — 6 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" | done | [step 1](TC-08/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "abc" | done | [step 2](TC-08/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-08/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The quantity field accepts the letters — it is a plain text input, not a number input | `countAtLeast` xpath=//div[@id='output-cart']//input[@name='quantity'][@type='text'] "1" | 1 | ✅ |
| 2. The "MacBook" line is gone from the cart after the update | `notVisible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity']  | not visible | ✅ |
| 3. No validation message is shown anywhere on the page | `countEquals` xpath=//div[contains(@class,'alert-danger') or contains(@class,'alert-warning') or contains(@class,'invalid-feedback') or contains(@class,'text-danger')][not(contains(.,'Products marked with ***'))][not(normalize-space()='***')] "0" | 0 | ✅ |

## TC-09 — Lowering a quantity back to "1" restores the original totals

**Verdict:** ✅ Passed · 50.8s

**Logs:** [console](TC-09/console.log) — 6 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and has already updated that line to quantity "2" (TC-01) | done | [step 1](TC-09/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "1" | done | [step 2](TC-09/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-09/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line reads quantity "1" with a "Total" of "$602.00" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "1" | 1 | ✅ |
| 1. The "MacBook" line reads quantity "1" with a "Total" of "$602.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$602.00" | $602.00 | ✅ |
| 2. The cart's "Sub-Total" reads "$500.00" and its "Total" reads "$602.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$500.00" | $500.00 | ✅ |
| 2. The cart's "Sub-Total" reads "$500.00" and its "Total" reads "$602.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$602.00" | $602.00 | ✅ |
| 3. The line is still in the cart — "1" is a valid quantity, not a removal | `visible` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity']  | visible | ✅ |

## TC-10 — A large in-stock quantity is accepted and the totals scale with it

**Verdict:** ❌ Failed · 62.8s

**Logs:** [console](TC-10/console.log) — 6 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line | done | [step 1](TC-10/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "100" | done | [step 2](TC-10/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-10/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "MacBook" line reads quantity "100" with a "Total" of "$60,200.00" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "100" | 100 | ✅ |
| 1. The "MacBook" line reads quantity "100" with a "Total" of "$60,200.00" | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$60,200.00" | $60,002.00 | ❌ |
| 2. The cart's "Sub-Total" reads "$50,000.00" and its "Total" reads "$60,200.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$50,000.00" | $50,000.00 | ✅ |
| 2. The cart's "Sub-Total" reads "$50,000.00" and its "Total" reads "$60,200.00" | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$60,200.00" | $60,200.00 | ✅ |
| 3. No stock warning is shown and the product name is not marked with "***" | `textNotContains`  "Products marked with *** are not available" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Shopping Cart Shopping Cart (0.00kg) IMAGE PRODUC… | ✅ |
| 3. No stock warning is shown and the product name is not marked with "***" | `textNotContains` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[2] "***" | MacBook - Model: Product 16 - Reward Points: 60000 | ✅ |

## TC-11 — A quantity beyond available stock is accepted but flagged with "***"

**Verdict:** ❌ Failed · 68.9s

**Logs:** [console](TC-11/console.log) — 6 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line | done | [step 1](TC-11/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "9999" | done | [step 2](TC-11/step-02.png) |
| 3 | Click the "Update" control on that line | done | [step 3](TC-11/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The page warns "Products marked with *** are not available in the desired quantity or not in stock!" | `textContains`  "Products marked with *** are not available in the desired quantity or not in stock!" | …Accessories & more SAVE60 Shopping Cart Products marked with *** are not available in the desired quantity or not in stock! Shopping Cart (0.00kg) IMAGE PRODUCT QU… | ✅ |
| 2. The "MacBook" line is marked with "***" and still holds quantity "9999" | `textContains` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[2] "***" | MacBook *** - Model: Product 16 - Reward Points: 5999400 | ✅ |
| 2. The "MacBook" line is marked with "***" and still holds quantity "9999" | `valueEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]//input[@name='quantity'] "9999" | 9999 | ✅ |
| 3. The update is not rejected — the totals recalculate for the full 9999 units (602 x 9999) | `textEquals` xpath=//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()='MacBook']]/td[5] "$6,019,398.00" | $5,999,402.00 | ❌ |
| 3. The update is not rejected — the totals recalculate for the full 9999 units (500 x 9999) | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Sub-Total']]/td[2] "$4,999,500.00" | $4,999,500.00 | ✅ |
| 3. The update is not rejected — the totals recalculate for the full 9999 units | `textEquals` xpath=//tfoot[@id='checkout-total']/tr[td[1][normalize-space()='Total']]/td[2] "$6,019,398.00" | $6,019,398.00 | ✅ |

## TC-12 — The header cart summary follows a quantity update and a removal

**Verdict:** ❌ Failed · 52.2s

**Logs:** [console](TC-12/console.log) — 7 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line — the header reads "1 item(s) - $602.00" | done | [step 1](TC-12/step-01.png) |
| 2 | Replace the quantity of the "MacBook" line with "2" and click "Update" | done | [step 2](TC-12/step-02.png) |
| 3 | Click the "Remove" control on the "MacBook" line | done | [step 3](TC-12/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 2. After the removal the header cart summary reads "0 item(s) - $0.00" | `textContains` css=header.pg-header "0 item(s) - $0.00" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 | ❌ |
