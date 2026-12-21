# Test execution — DRAFT-ORDERS-4

| | |
|---|---|
| Source | `TestCases/DRAFT-ORDERS-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:05 (3.9 min) |
| Result | 5 ⏭ Not run · 10 ✅ Passed · 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ⏭ Not run | - |  |
| TC-02 | - | ✅ Passed | 12/12 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed | 7/7 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 1/1 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ⏭ Not run | - |  |
| TC-07 | - | ✅ Passed | 1/1 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ✅ Passed | 1/1 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ❌ Failed | 0/1 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ❌ Failed | 0/1 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | - | ⏭ Not run | - |  |
| TC-12 | - | ⏭ Not run | - |  |
| TC-13 | - | ✅ Passed | 1/1 | [video](TC-13/recording.avi) · [final](TC-13/final.png) |
| TC-14 | - | ✅ Passed | 1/1 | [video](TC-14/recording.avi) · [final](TC-14/final.png) |
| TC-15 | - | ✅ Passed | 1/1 | [video](TC-15/recording.avi) · [final](TC-15/final.png) |
| TC-16 | - | ✅ Passed | 1/1 | [video](TC-16/recording.avi) · [final](TC-16/final.png) |
| TC-17 | - | ⏭ Not run | - |  |

## TC-01 — Send a complete return request as a guest

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked by Open question 5: needs a real guest Order ID, and how a guest learns it is not agreed.

## TC-02 — Open the empty return form as a guest

**Verdict:** ✅ Passed · 12.2s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open `index.php?route=account/returns.add` | done | [step 1](TC-02/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `textContains`  "Please complete the form below to request an RMA number." | …s & more SAVE60 Account Returns Returns Please complete the form below to request an RMA number. Order Information Order ID Order Date Y… | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-quantity "1" | 1 | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-order-id "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-firstname "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-lastname "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-email "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-product "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-model "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `valueEquals` css=#input-comment "" |  | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `visible` css=#input-date-ordered  | visible | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `visible` css=#input-return-reason-1  | visible | ✅ |
| The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened". | `visible` css=#input-opened-yes  | visible | ✅ |

## TC-03 — Show a message for every required field on an empty submit

**Verdict:** ✅ Passed · 17.1s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the empty return form | done | [step 1](TC-03/step-01.png) |
| 2 | Click "Submit" | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. "Order ID required!" under Order ID | `textContains`  "Order ID required!" | … RMA number. Order Information Order ID Order ID required! Order Date Your Information First Name … | ✅ |
| 2. "First Name must be between 1 and 32 characters!" under First Name | `textContains`  "First Name must be between 1 and 32 characters!" | … Order Date Your Information First Name First Name must be between 1 and 32 characters! Last Name Last Name must be between 1 a… | ✅ |
| 3. "Last Name must be between 1 and 32 characters!" under Last Name | `textContains`  "Last Name must be between 1 and 32 characters!" | … between 1 and 32 characters! Last Name Last Name must be between 1 and 32 characters! E-Mail E-Mail Address does not appear t… | ✅ |
| 4. "E-Mail Address does not appear to be valid!" under E-Mail | `textContains`  "E-Mail Address does not appear to be valid!" | … be between 1 and 32 characters! E-Mail E-Mail Address does not appear to be valid! Product Information Product Name Produc… | ✅ |
| 5. "Product Name must be greater than 3 and less than 255 characters!" under Product Name | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | …valid! Product Information Product Name Product Name must be greater than 3 and less than 255 characters! Product Code Product Model must be grea… | ✅ |
| 6. "Product Model must be greater than 3 and less than 64 characters!" under Product Code | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | … less than 255 characters! Product Code Product Model must be greater than 3 and less than 64 characters! Quantity Reason for Return Dead On Arri… | ✅ |
| 7. "You must select a return product reason!" under Reason for Return | `textContains`  "You must select a return product reason!" | …ease supply details Received Wrong Item You must select a return product reason! Product is opened Yes No Faulty or othe… | ✅ |

## TC-04 — Refuse an e-mail address without "@"

**Verdict:** ✅ Passed · 21.7s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-04/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-04/step-02.png) |
| 3 | Replace the E-Mail with "not-an-email" | done | [step 3](TC-04/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-04/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "E-Mail Address does not appear to be valid!" under E-Mail; no thank-you message appears. | `textContains`  "E-Mail Address does not appear to be valid!" | …Information First Name Last Name E-Mail E-Mail Address does not appear to be valid! Product Information Product Name Produc… | ✅ |
| The form stays open and shows "E-Mail Address does not appear to be valid!" under E-Mail; no thank-you message appears. | `textNotContains`  "Thank you for submitting" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Returns Returns Please complete the form … | ✅ |

## TC-05 — Accept a return request for an order ID that no order has

**Verdict:** ✅ Passed · 24.2s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-05/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-05/step-02.png) |
| 3 | Click "Submit" | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Returns" page shows the thank-you message (as `AC-04` states today's behaviour). | `textContains`  "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." | …cessories & more SAVE60 Returns Returns Thank you for submitting your return request. Your request has been sent to the relevant department for processing. You will be notified via e-mail as to t… | ✅ |

## TC-06 — Reach the return form from the footer "Returns" link as a guest

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked by Open question 2 (how a guest should reach the return form).

## TC-07 — Accept a 32-character first name

**Verdict:** ✅ Passed · 21.1s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-07/step-01.png) |
| 2 | Fill the form with the form-check details from Test data, but enter First Name `QaFirstNameThirtyTwoCharsLongAbc` (32 characters) | done | [step 2](TC-07/step-02.png) |
| 3 | Click "Submit" | done | [step 3](TC-07/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| No message appears under First Name. | `textNotContains`  "First Name must be between 1 and 32 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ✅ |

## TC-08 — Refuse a 33-character first name

**Verdict:** ✅ Passed · 19.9s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-08/step-01.png) |
| 2 | Fill the form with the form-check details from Test data, but enter First Name `QaFirstNameThirtyThreeCharsLongAb` (33 characters) | done | [step 2](TC-08/step-02.png) |
| 3 | Click "Submit" | done | [step 3](TC-08/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "First Name must be between 1 and 32 characters!" under First Name. | `textContains`  "First Name must be between 1 and 32 characters!" | … Order Date Your Information First Name First Name must be between 1 and 32 characters! Last Name E-Mail Product Information Pr… | ✅ |

## TC-09 — Refuse a 2-character product name

**Verdict:** ❌ Failed · 20.0s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-09/step-01.png) |
| 2 | Fill the form with the form-check details from Test data, but enter Product Name "TV" | done | [step 2](TC-09/step-02.png) |
| 3 | Click "Submit" | done | [step 3](TC-09/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "Product Name must be greater than 3 and less than 255 characters!" under Product Name. | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |

## TC-10 — Refuse a 2-character product code

**Verdict:** ❌ Failed · 19.9s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-10/step-01.png) |
| 2 | Fill the form with the form-check details from Test data, but enter Product Code "P1" | done | [step 2](TC-10/step-02.png) |
| 3 | Click "Submit" | done | [step 3](TC-10/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "Product Model must be greater than 3 and less than 64 characters!" under Product Code. | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |

## TC-11 — Send a return request with Quantity left empty

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked by Open question 4 (should an empty Quantity be refused).

## TC-12 — Send a return request with letters in Order ID

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked by Open question 1 (does the store check the Order ID).

## TC-13 — Accept a 254-character product name

**Verdict:** ✅ Passed · 20.1s

**Logs:** [console](TC-13/console.log) — 3 errors/warnings · [network](TC-13/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-13/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-13/step-02.png) |
| 3 | Replace the Product Name with "iMac" followed by 250 "x" (254 characters) | done | [step 3](TC-13/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-13/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| No message appears under Product Name. | `textNotContains`  "Product Name must be greater than 3 and less than 255 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ✅ |

## TC-14 — Refuse a 256-character product name

**Verdict:** ✅ Passed · 20.2s

**Logs:** [console](TC-14/console.log) — 3 errors/warnings · [network](TC-14/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-14/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-14/step-02.png) |
| 3 | Replace the Product Name with "iMac" followed by 252 "x" (256 characters) | done | [step 3](TC-14/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-14/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "Product Name must be greater than 3 and less than 255 characters!" under Product Name. | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | …E-Mail Product Information Product Name Product Name must be greater than 3 and less than 255 characters! Product Code Quantity Reason for Return… | ✅ |

## TC-15 — Accept a 63-character product code

**Verdict:** ✅ Passed · 19.9s

**Logs:** [console](TC-15/console.log) — 3 errors/warnings · [network](TC-15/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-15/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-15/step-02.png) |
| 3 | Replace the Product Code with "Product 14" followed by 53 "x" (63 characters) | done | [step 3](TC-15/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-15/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| No message appears under Product Code. | `textNotContains`  "Product Model must be greater than 3 and less than 64 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ✅ |

## TC-16 — Refuse a 65-character product code

**Verdict:** ✅ Passed · 19.9s

**Logs:** [console](TC-16/console.log) — 3 errors/warnings · [network](TC-16/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User is signed out and on the return form | done | [step 1](TC-16/step-01.png) |
| 2 | Fill the form with the form-check details from Test data | done | [step 2](TC-16/step-02.png) |
| 3 | Replace the Product Code with "Product 14" followed by 55 "x" (65 characters) | done | [step 3](TC-16/step-03.png) |
| 4 | Click "Submit" | done | [step 4](TC-16/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows "Product Model must be greater than 3 and less than 64 characters!" under Product Code. | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | …t Information Product Name Product Code Product Model must be greater than 3 and less than 64 characters! Quantity Reason for Return Dead On Arri… | ✅ |

## TC-17 — Send a return request with a first name of only spaces

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked by Open question 6 (should a name of only spaces be refused).

## Reviewer notes

- **TC-09 and TC-10 Failed: real finding.** A 2-character Product Name ("TV") and Product Code ("P1") were accepted and the thank-you page was shown, although the field messages say both must be "greater than 3" characters. `TC-09/step-02.png` confirms "TV" was in the field when the form was sent. Either the validation or the message is wrong (`DRAFT-ORDERS-4` Open question 3 is about the exact limits). Candidate bug.
- **TC-02:** "Yes" preselected for "Product is opened", judged from the step screenshot.
- **TC-01, TC-06, TC-11, TC-12, TC-17** not run: Open questions 5, 2, 4, 1 and 6.
