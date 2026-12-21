# Test execution — DRAFT-ORDERS-1

| | |
|---|---|
| Source | `TestCases/DRAFT-ORDERS-1-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:11 (7.8 min) |
| Result | 8 ✅ Passed · 1 ❌ Failed · 1 ⏭ Not run |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ✅ Passed | 4/4 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ✅ Passed | 2/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed | 3/3 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 3/3 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 3/3 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ❌ Failed | 0/3 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ✅ Passed | 2/2 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ✅ Passed | 1/1 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ✅ Passed | 4/4 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ⏭ Not run | - |  |

## TC-01 — List a placed order with its ID, product count, status and checkout total

**Verdict:** ✅ Passed · 59.8s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order (see Test data); its Order ID was noted from the order details; user is on My Account | done | [step 1](TC-01/step-01.png) |
| 2 | Click "View your order history" | done | [step 2](TC-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Orders" table has one row showing the noted Order ID with "#" in front, No. of Products "1", Status "Pending" and Total "$178.00". | `countEquals` css=#content table tbody tr "1" | 1 | ✅ |
| The "Orders" table has one row showing the noted Order ID with "#" in front, No. of Products "1", Status "Pending" and Total "$178.00". | `textContains` css=#content table tbody tr "Pending" | #45905 1 Pending $178.00 21/12/2026 | ✅ |
| The "Orders" table has one row showing the noted Order ID with "#" in front, No. of Products "1", Status "Pending" and Total "$178.00". | `textContains` css=#content table tbody tr "$178.00" | #45905 1 Pending $178.00 21/12/2026 | ✅ |
| The "Orders" table has one row showing the noted Order ID with "#" in front, No. of Products "1", Status "Pending" and Total "$178.00". | `textContains` css=#content table tbody tr "#" | #45905 1 Pending $178.00 21/12/2026 | ✅ |

## TC-02 — Open an order's details from the order history

**Verdict:** ✅ Passed · 69.4s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on the order history page | done | [step 1](TC-02/step-01.png) |
| 2 | Click the view (eye) button on the order row | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The order details page opens and its breadcrumb reads "Account / Orders / Order #<the row's Order ID>". | `urlContains`  "route=account/order.info" | https://ecommerce-playground.lambdatest.io/?route=account/order.info&language=en-gb&customer_token=c9d5954f6cf4ed914260cf99b6&order_id=45906 | ✅ |
| The order details page opens and its breadcrumb reads "Account / Orders / Order #<the row's Order ID>". | `textContains`  "Order #" | …ccessories & more SAVE60 Account Orders Order #45906 Invoice No. TBC Order ID 45906 Shi… | ✅ |

## TC-03 — Show the empty message to a customer who has never ordered

**Verdict:** ✅ Passed · 26.9s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` with no orders is signed in; user is on My Account | done | [step 1](TC-03/step-01.png) |
| 2 | Click "View your order history" | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Orders" page shows "You have not made any previous orders!" and a "Continue" button, and no order table. | `textContains`  "You have not made any previous orders!" | …ies & more SAVE60 Account Orders Orders You have not made any previous orders! Continue My Account Edit Account Passwo… | ✅ |
| The "Orders" page shows "You have not made any previous orders!" and a "Continue" button, and no order table. | `visible` text="Continue" (a)  | visible | ✅ |
| The "Orders" page shows "You have not made any previous orders!" and a "Continue" button, and no order table. | `countEquals` css=#content table "0" | 0 | ✅ |

## TC-04 — Send a signed-out customer to the login page from Order History

**Verdict:** ✅ Passed · 14.6s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Scroll to the footer | done | [step 1](TC-04/step-01.png) |
| 2 | Click "Order History" in the "My Account" column | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `textContains`  "Returning Customer" | …ders you have previously made. Continue Returning Customer I am a returning customer E-Mail Addres… | ✅ |
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `countEquals` css=#content table "0" | 0 | ✅ |

## TC-05 — Send a signed-out customer to the login page from the header "My Orders"

**Verdict:** ✅ Passed · 15.6s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "My account" menu in the header | done | [step 1](TC-05/step-01.png) |
| 2 | Click "My Orders" | done | [step 2](TC-05/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `textContains`  "Returning Customer" | …ders you have previously made. Continue Returning Customer I am a returning customer E-Mail Addres… | ✅ |
| The "Account Login" page opens with the "Returning Customer" form; no order list is shown. | `countEquals` css=#content table "0" | 0 | ✅ |

## TC-06 — Keep a signed-in customer signed in when opening the header "My Orders"

**Verdict:** ❌ Failed · 68.3s

**Logs:** [console](TC-06/console.log) — 6 errors/warnings · [network](TC-06/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on the store home page | done | [step 1](TC-06/step-01.png) |
| 2 | Open the "My account" menu in the header | done | [step 2](TC-06/step-02.png) |
| 3 | Click "My Orders" | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Orders" page opens and lists the customer's order; the customer is still signed in. | `urlContains`  "route=account/order" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ❌ |
| The "Orders" page opens and lists the customer's order; the customer is still signed in. | `textContains`  "Pending" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login Warning: Invalid token session. Ple… | ❌ |
| The "Orders" page opens and lists the customer's order; the customer is still signed in. | `textNotContains`  "Invalid token session" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login Warning: Invalid token session. Ple… | ❌ |

## TC-07 — Show the page summary for exactly one order

**Verdict:** ✅ Passed · 60.8s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on My Account | done | [step 1](TC-07/step-01.png) |
| 2 | Click "View your order history" | done | [step 2](TC-07/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Below the table the page reads "Showing 1 to 1 of 1 (1 Pages)" and no page links are shown. | `textContains`  "Showing 1 to 1 of 1 (1 Pages)" | …ded #45908 1 Pending $178.00 21/12/2026 Showing 1 to 1 of 1 (1 Pages) Continue My Account Edit Account Passwo… | ✅ |
| Below the table the page reads "Showing 1 to 1 of 1 (1 Pages)" and no page links are shown. | `countEquals` css=#content ul.pagination "0" | 0 | ✅ |

## TC-08 — Show the order date in the Date Added column

**Verdict:** ✅ Passed · 66.9s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and placed one order today; user is on My Account | done | [step 1](TC-08/step-01.png) |
| 2 | Click "View your order history" | done | [step 2](TC-08/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The order row's Date Added is today's date as DD/MM/YYYY. | `textContains` css=#content table tbody tr "21/12/2026" | #45909 1 Pending $178.00 21/12/2026 | ✅ |

## TC-09 — List both orders when the customer has placed two

**Verdict:** ✅ Passed · 88.7s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has placed two orders as in Test data; both Order IDs were noted; user is on My Account | done | [step 1](TC-09/step-01.png) |
| 2 | Click "View your order history" | done | [step 2](TC-09/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The table has two rows, one for each noted Order ID, each with Status "Pending" and Total "$178.00". | `countEquals` css=#content table tbody tr "2" | 2 | ✅ |
| 1. The table has two rows, one for each noted Order ID, each with Status "Pending" and Total "$178.00". | `allTextContain` css=#content table tbody tr "$178.00" | all 2 contain it | ✅ |
| 1. The table has two rows, one for each noted Order ID, each with Status "Pending" and Total "$178.00". | `allTextContain` css=#content table tbody tr "Pending" | all 2 contain it | ✅ |
| 2. Below the table the page reads "Showing 1 to 2 of 2 (1 Pages)". | `textContains`  "Showing 1 to 2 of 2 (1 Pages)" | …026 #45910 1 Pending $178.00 21/12/2026 Showing 1 to 2 of 2 (1 Pages) Continue My Account Edit Account Passwo… | ✅ |

## TC-10 — Return to the order history after logging in from the redirect

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 1 (where the customer should land after logging in).

## Reviewer notes

- **TC-06 Failed: real finding.** The header "My account" > "My Orders" link opened the login page with "Warning: Invalid token session. Please login again!" and signed the customer out. Same defect as PRAC-111 (header account links lack `customer_token`); add it to the draft PRAC-111 comment (`BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md`) rather than filing a new bug.
- **TC-01, TC-02:** the "noted Order ID" can't be carried between pages by the runner. The checks confirm one row with "#", "Pending" and "$178.00" (TC-01) and an "Order #" breadcrumb on the details page (TC-02); the IDs match by eye in the screenshots.
- **TC-04, TC-05** (signed-out footer and header links) passed through the real links this time.
- **TC-10** not run: Open question 1.
