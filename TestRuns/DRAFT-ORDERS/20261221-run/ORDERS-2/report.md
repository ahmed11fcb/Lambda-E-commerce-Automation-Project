# Test execution — DRAFT-ORDERS-2

| | |
|---|---|
| Source | `TestCases/DRAFT-ORDERS-2-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:18 (10.1 min) |
| Result | 9 ✅ Passed · 2 ⏭ Not run |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ✅ Passed | 3/3 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ✅ Passed | 5/5 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed | 4/4 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 1/1 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 2/2 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ✅ Passed | 3/3 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ⏭ Not run | - |  |
| TC-08 | - | ✅ Passed | 3/3 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ✅ Passed | 2/2 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ⏭ Not run | - |  |
| TC-11 | - | ✅ Passed | 1/1 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |

## TC-01 — Show the ordered product line with model, quantity, price and total

**Verdict:** ✅ Passed · 73.6s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page | done | [step 1](TC-01/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The product table has one line: "iMac", "Model: Product 14", Quantity "1", Price "$170.00", Total "$170.00". | `textContains` xpath=//div[@id='content']//table//tr[td[1]//a[normalize-space()='iMac']] "Model: Product 14" | iMac - Model: Product 14 1 $170.00 $170.00 Buy Again Return Item | ✅ |
| The product table has one line: "iMac", "Model: Product 14", Quantity "1", Price "$170.00", Total "$170.00". | `textContains` xpath=//div[@id='content']//table//tr[td[1]//a[normalize-space()='iMac']] "$170.00 $170.00" | iMac - Model: Product 14 1 $170.00 $170.00 Buy Again Return Item | ✅ |
| The product table has one line: "iMac", "Model: Product 14", Quantity "1", Price "$170.00", Total "$170.00". | `textContains` xpath=//div[@id='content']//table//tr[td[1]//a[normalize-space()='iMac']] "iMac - Model: Product 14 1 $170.00" | iMac - Model: Product 14 1 $170.00 $170.00 Buy Again Return Item | ✅ |

## TC-02 — Show the order totals that add up to the checkout Total

**Verdict:** ✅ Passed · 72.5s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page | done | [step 1](TC-02/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-02/step-02.png) |
| 3 | Scroll to the totals under the product table | done | [step 3](TC-02/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='Sub-Total']])[last()] "$140.00" | Sub-Total $140.00 | ✅ |
| The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='Flat Shipping Rate']])[last()] "$5.00" | Flat Shipping Rate $5.00 | ✅ |
| The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='Eco Tax (-2.00)']])[last()] "$4.00" | Eco Tax (-2.00) $4.00 | ✅ |
| The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='VAT (20%)']])[last()] "$29.00" | VAT (20%) $29.00 | ✅ |
| The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='Total']])[last()] "$178.00" | Total $178.00 | ✅ |

## TC-03 — Add the ordered product to an empty cart with "Buy Again"

**Verdict:** ✅ Passed · 75.7s

**Logs:** [console](TC-03/console.log) — 4 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in, has one placed iMac order and an empty cart; user is on that order's details page | done | [step 1](TC-03/step-01.png) |
| 2 | Click "Buy Again" on the iMac line | done | [step 2](TC-03/step-02.png) |
| 3 | Open the cart page (`index.php?route=checkout/cart`; the header has no cart summary, PRAC-107) | done | [step 3](TC-03/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 2. The cart has one line, iMac with quantity "1", and the Total reads "$170.00". | `countEquals` css=#output-cart tbody tr input[name='quantity'] "1" | 1 | ✅ |
| 2. The cart has one line, iMac with quantity "1", and the Total reads "$170.00". | `valueEquals` css=#output-cart input[name='quantity'] "1" | 1 | ✅ |
| 2. The cart has one line, iMac with quantity "1", and the Total reads "$170.00". | `textContains` css=#output-cart "iMac" | IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL iMac - Model: Product 14 $170.00 $170.00 Sub… | ✅ |
| 2. The cart has one line, iMac with quantity "1", and the Total reads "$170.00". | `textContains` xpath=(//div[@id='content']//tr[td[normalize-space()='Total']])[last()] "$170.00" | Total $170.00 | ✅ |

## TC-04 — Show the shipping address the order was sent to

**Verdict:** ✅ Passed · 70.2s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order shipped to the Test data address; user is on the order history page | done | [step 1](TC-04/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Shipping Address" box reads "Qa Orders", "1 Test Street", "Bristol, Bristol BS1 1AA", "United Kingdom". | `textContains`  "Shipping Address Qa Orders 1 Test Street Bristol, Bristol BS1 1AA United Kingdom" | …r #45915 Invoice No. TBC Order ID 45915 Shipping Address Qa Orders 1 Test Street Bristol, Bristol BS1 1AA United Kingdom Shipping Method Flat Shipping Rate Paym… | ✅ |

## TC-05 — Show the shipping and payment methods chosen at checkout

**Verdict:** ✅ Passed · 71.6s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page | done | [step 1](TC-05/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-05/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Shipping Method" box reads "Flat Shipping Rate" and the "Payment Method" box reads "Cash On Delivery". | `textContains`  "Shipping Method Flat Shipping Rate" | …Bristol, Bristol BS1 1AA United Kingdom Shipping Method Flat Shipping Rate Payment Method Cash On Delivery Product… | ✅ |
| The "Shipping Method" box reads "Flat Shipping Rate" and the "Payment Method" box reads "Cash On Delivery". | `textContains`  "Payment Method Cash On Delivery" | …gdom Shipping Method Flat Shipping Rate Payment Method Cash On Delivery Product Quantity Price Total Action iMa… | ✅ |

## TC-06 — Show the new order's status history

**Verdict:** ✅ Passed · 74.2s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and placed one iMac order today; user is on the order history page | done | [step 1](TC-06/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-06/step-02.png) |
| 3 | Scroll to "Order History" | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Order History" table has the columns Date Added, Comment and Status, and one row: today's date as DD/MM/YYYY, an empty Comment and Status "Pending". | `textContains` xpath=//*[(self::h1 or self::h2 or self::h3) and normalize-space()='Order History']/following::table[1] "Date Added Comment Status" | Date Added Comment Status 21/12/2026 Pending | ✅ |
| The "Order History" table has the columns Date Added, Comment and Status, and one row: today's date as DD/MM/YYYY, an empty Comment and Status "Pending". | `textContains` xpath=//*[(self::h1 or self::h2 or self::h3) and normalize-space()='Order History']/following::table[1] "21/12/2026 Pending" | Date Added Comment Status 21/12/2026 Pending | ✅ |
| The "Order History" table has the columns Date Added, Comment and Status, and one row: today's date as DD/MM/YYYY, an empty Comment and Status "Pending". | `countEquals` xpath=//*[(self::h1 or self::h2 or self::h3) and normalize-space()='Order History']/following::table[1]//tbody/tr "1" | 1 | ✅ |

## TC-07 — Hide another customer's order from a signed-in customer

**Verdict:** ⏭ Not run · 0.0s · Manual only: Needs the signed-in session's customer_token copied into a typed address; the runner can't carry a value from one page to the next.

## TC-08 — Send a signed-out visitor to the login page from an order's details address

**Verdict:** ✅ Passed · 13.5s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open `index.php?route=account/order.info&order_id=<the noted Order ID>` | done | [step 1](TC-08/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Account Login" page opens; none of the order's address, products or totals appear. | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| The "Account Login" page opens; none of the order's address, products or totals appear. | `textNotContains`  "1 Test Street" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login New Customer Register Account By cr… | ✅ |
| The "Account Login" page opens; none of the order's address, products or totals appear. | `textNotContains`  "$178.00" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login New Customer Register Account By cr… | ✅ |

## TC-09 — Show the Order ID and the "TBC" invoice number

**Verdict:** ✅ Passed · 77.9s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page; the row's Order ID was noted | done | [step 1](TC-09/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-09/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Invoice No." box reads "TBC" and the "Order ID" box shows the noted Order ID without "#". | `textContains`  "Invoice No. TBC" | …more SAVE60 Account Orders Order #45918 Invoice No. TBC Order ID 45918 Shipping Address Qa Orde… | ✅ |
| The "Invoice No." box reads "TBC" and the "Order ID" box shows the noted Order ID without "#". | `textContains`  "Order ID" | …unt Orders Order #45918 Invoice No. TBC Order ID 45918 Shipping Address Qa Orders 1 Test… | ✅ |

## TC-10 — Add the product again with "Buy Again" when it is already in the cart

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 2 (Buy Again when the product is already in the cart).

## TC-11 — Show quantity 2 and its line total for an order of two iMacs

**Verdict:** ✅ Passed · 74.0s

**Logs:** [console](TC-11/console.log) — 6 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order for two iMacs (see Test data); user is on the order history page | done | [step 1](TC-11/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-11/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The product table has one line: "iMac", Quantity "2", Price "$170.00", Total "$340.00". | `textContains` xpath=//div[@id='content']//table//tr[td[1]//a[normalize-space()='iMac']] "iMac - Model: Product 14 2 $170.00 $340.00" | iMac - Model: Product 14 2 $170.00 $340.00 Buy Again Return Item | ✅ |

## Reviewer notes

- **TC-03 expected result 1** (message after "Buy Again") was judged from `TC-03/buy-again-message.png`: "Success: You have added iMac to your shopping cart!". Passed.
- **TC-09:** the Order ID box shows the same number as the breadcrumb (judged from `final.png`).
- **TC-08** used order 45735 (placed by a made-up account on 2026-12-18) as the known order ID.
- **TC-07** not run: needs the session's `customer_token` typed into the address. **TC-10** not run: Open question 2.
