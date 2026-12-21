# Test execution — DRAFT-ORDERS-5

| | |
|---|---|
| Source | `TestCases/DRAFT-ORDERS-5-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:09 (1.2 min) |
| Result | 2 ❌ Failed · 4 ⏭ Not run · 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ❌ Failed | 0/2 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ❌ Failed | 0/1 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ⏭ Not run | - |  |
| TC-04 | - | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ⏭ Not run | - |  |
| TC-06 | - | ⏭ Not run | - |  |
| TC-07 | - | ⏭ Not run | - |  |

## TC-01 — Keep the customer signed in when opening "Returns" from the footer

**Verdict:** ❌ Failed · 24.0s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in; user is on My Account | done | [step 1](TC-01/step-01.png) |
| 2 | Scroll to the footer | done | [step 2](TC-01/step-02.png) |
| 3 | Click "Returns" in the "Customer Service" column | done | [step 3](TC-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The returns list page opens and the customer is still signed in; "Warning: Invalid token session. Please login again!" is not shown. | `urlContains`  "route=account/returns" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ❌ |
| The returns list page opens and the customer is still signed in; "Warning: Invalid token session. Please login again!" is not shown. | `textNotContains`  "Invalid token session" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login Warning: Invalid token session. Ple… | ❌ |

## TC-02 — Offer a link to the returns list on My Account

**Verdict:** ❌ Failed · 35.1s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A fresh account `qa.orders.<random>@example.com` is signed in; user is on My Account | done | [step 1](TC-02/step-01.png) |
| 2 | Look through the "My Account" and "My Orders" sections and the sidebar | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The page offers a link to the customer's returns (the wording is Open question 1). | `countAtLeast` css=a[href*='route=account/returns'][href*='customer_token'] "1" | 0 | ❌ |

## TC-03 — List a submitted return with its ID, status, date and order ID

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked: the returns list can't be reached while signed in (TC-01, TC-02).

## TC-04 — Send a signed-out visitor to the login page from "Returns"

**Verdict:** ✅ Passed · 15.0s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Scroll to the footer | done | [step 1](TC-04/step-01.png) |
| 2 | Click "Returns" in the "Customer Service" column | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Account Login" page opens; no returns list is shown. | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| The "Account Login" page opens; no returns list is shown. | `countEquals` css=#content table "0" | 0 | ✅ |

## TC-05 — Hide another customer's return from a signed-in customer

**Verdict:** ⏭ Not run · 0.0s · Manual only: Needs a return ID from the returns list (unreachable) and a customer_token typed into the address.

## TC-06 — Show the empty returns list to a customer with no returns

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked: the returns list can't be reached while signed in (TC-01, TC-02).

## TC-07 — Open a return's details from the returns list

**Verdict:** ⏭ Not run · 0.0s · Manual only: Blocked: the returns list can't be reached while signed in (TC-01, TC-02).

## Reviewer notes

- **TC-01 Failed** (expected): the footer "Returns" link signs the customer out. Same defect as PRAC-111; drafted as a comment on it.
- **TC-02 Failed** (expected): no returns link on My Account; draft `BugReports/DRAFT-ORDERS/BUG-02`.
- **TC-03, TC-05, TC-06, TC-07** not run: the returns list can't be reached while signed in.
