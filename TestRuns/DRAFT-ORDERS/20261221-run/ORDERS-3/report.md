# Test execution — DRAFT-ORDERS-3

| | |
|---|---|
| Source | `TestCases/DRAFT-ORDERS-3-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:28 (12.0 min) |
| Result | 9 ✅ Passed · 4 ⏭ Not run |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ✅ Passed | 2/2 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ✅ Passed | 5/5 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed | 2/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ⏭ Not run | - |  |
| TC-05 | - | ✅ Passed | 2/2 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ✅ Passed | - | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ✅ Passed | 1/1 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ✅ Passed | 1/1 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ✅ Passed | 1/1 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ✅ Passed | 1/1 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | - | ⏭ Not run | - |  |
| TC-12 | - | ⏭ Not run | - |  |
| TC-13 | - | ⏭ Not run | - |  |

## TC-01 — Send a complete return request from an order

**Verdict:** ✅ Passed · 81.2s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-01/step-01.png) |
| 2 | Choose "Dead On Arrival" as the Reason for Return | done | [step 2](TC-01/step-02.png) |
| 3 | Choose "No" for "Product is opened" | done | [step 3](TC-01/step-03.png) |
| 4 | Enter "QA test: made-up return request." in "Faulty or other details" | done | [step 4](TC-01/step-04.png) |
| 5 | Click "Submit" | done | [step 5](TC-01/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request." | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request." | `textContains`  "You will be notified via e-mail as to the status of your request." | …the relevant department for processing. You will be notified via e-mail as to the status of your request. Continue My Account Edit Account Passwo… | ✅ |

## TC-02 — Prefill the customer and order fields when starting a return

**Verdict:** ✅ Passed · 81.1s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and placed one iMac order today; its Order ID was noted; user is on that order's details page | done | [step 1](TC-02/step-01.png) |
| 2 | Click "Return Item" on the iMac line | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address. | `valueEquals` css=#input-date-ordered "2026-12-21" | 2026-12-21 | ✅ |
| The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address. | `valueEquals` css=#input-firstname "Qa" | Qa | ✅ |
| The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address. | `valueEquals` css=#input-lastname "Orders" | Orders | ✅ |
| The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address. | `valueEquals` css=#input-email "qa.orders.1797851137.o3-02@example.com" | qa.orders.1797851137.o3-02@example.com | ✅ |
| The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address. | `countEquals` xpath=//input[@id='input-order-id' and string-length(@value)>0] "1" | 1 | ✅ |

## TC-03 — Refuse a return request with no reason chosen

**Verdict:** ✅ Passed · 79.6s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-03/step-01.png) |
| 2 | Click "Submit" without choosing a Reason for Return | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "You must select a return product reason!" under the reasons; no thank-you message appears. | `textContains`  "You must select a return product reason!" | …ease supply details Received Wrong Item You must select a return product reason! Product is opened Yes No Faulty or othe… | ✅ |
| The form stays open and shows "You must select a return product reason!" under the reasons; no thank-you message appears. | `textNotContains`  "Thank you for submitting" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Returns Returns Please complete the form … | ✅ |

## TC-04 — Prefill the product fields when starting a return

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 1 (whether the product fields should be prefilled).

## TC-05 — Refuse a return request after the prefilled first name is cleared

**Verdict:** ✅ Passed · 79.4s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-05/step-01.png) |
| 2 | Clear the First Name field | done | [step 2](TC-05/step-02.png) |
| 3 | Choose "Dead On Arrival" as the Reason for Return | done | [step 3](TC-05/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-05/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "First Name must be between 1 and 32 characters!" under First Name; no thank-you message appears. | `textContains`  "First Name must be between 1 and 32 characters!" | … Order Date Your Information First Name First Name must be between 1 and 32 characters! Last Name E-Mail Product Information Pr… | ✅ |
| The form stays open and shows "First Name must be between 1 and 32 characters!" under First Name; no thank-you message appears. | `textNotContains`  "Thank you for submitting" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Returns Returns Please complete the form … | ✅ |

## TC-06 — Show "Yes" already selected for "Product is opened"

**Verdict:** ✅ Passed · 73.2s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on that order's details page | done | [step 1](TC-06/step-01.png) |
| 2 | Click "Return Item" on the iMac line | done | [step 2](TC-06/step-02.png) |
| 3 | Scroll to "Product is opened" | done | [step 3](TC-06/step-03.png) |

## TC-07 — Send a return request with the reason "Faulty, please supply details"

**Verdict:** ✅ Passed · 79.4s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-07/step-01.png) |
| 2 | Choose "Faulty, please supply details" as the Reason for Return | done | [step 2](TC-07/step-02.png) |
| 3 | Enter "QA test: made-up return request." in "Faulty or other details" | done | [step 3](TC-07/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-07/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |

## TC-08 — Send a return request with the reason "Order Error"

**Verdict:** ✅ Passed · 77.5s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-08/step-01.png) |
| 2 | Choose "Order Error" as the Reason for Return | done | [step 2](TC-08/step-02.png) |
| 3 | Enter "QA test: made-up return request." in "Faulty or other details" | done | [step 3](TC-08/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-08/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |

## TC-09 — Send a return request with the reason "Other, please supply details"

**Verdict:** ✅ Passed · 87.8s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-09/step-01.png) |
| 2 | Choose "Other, please supply details" as the Reason for Return | done | [step 2](TC-09/step-02.png) |
| 3 | Enter "QA test: made-up return request." in "Faulty or other details" | done | [step 3](TC-09/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-09/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |

## TC-10 — Send a return request with the reason "Received Wrong Item"

**Verdict:** ✅ Passed · 81.8s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order | done | [step 1](TC-10/step-01.png) |
| 2 | Choose "Received Wrong Item" as the Reason for Return | done | [step 2](TC-10/step-02.png) |
| 3 | Enter "QA test: made-up return request." in "Faulty or other details" | done | [step 3](TC-10/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-10/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |

## TC-11 — Send a "Faulty" return request with no details

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 3 (are details required for "Faulty").

## TC-12 — Return more items than were ordered

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 4 (returning more than ordered).

## TC-13 — Return a quantity of 0

**Verdict:** ⏭ Not run · 0.0s · Manual only: Expected result depends on Open question 4 (returning a quantity of 0).

## Reviewer notes

- **TC-06** has no machine check: judged from `TC-06/final.png`. "Yes" is selected and "No" is not. Passed (whether this default is wanted is Open question 2).
- **TC-02:** Order ID prefilled (45922 in `final.png`, the order the case placed); the Order Date field holds today's date (`2026-12-21`, shown as 12/21/2026).
- **TC-04, TC-11, TC-12, TC-13** not run: Open questions 1, 3 and 4.
