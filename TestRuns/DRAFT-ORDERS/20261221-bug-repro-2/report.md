# Test execution — DRAFT-ORDERS

| | |
|---|---|
| Source | `TestRuns/DRAFT-ORDERS/20261221-run (ORDERS-4 TC-09/TC-10, ORDERS-1 TC-06)` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 13:45 (2.1 min) |
| Result | 4 ❌ Failed · 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-03 | - | ❌ Failed | 0/2 | [video](BUG-03/recording.avi) · [final](BUG-03/final.png) |
| BUG-03b | - | ❌ Failed | 0/2 | [video](BUG-03b/recording.avi) · [final](BUG-03b/final.png) |
| BUG-03c | - | ❌ Failed | 0/2 | [video](BUG-03c/recording.avi) · [final](BUG-03c/final.png) |
| BUG-03d | - | ✅ Passed | 2/2 | [video](BUG-03d/recording.avi) · [final](BUG-03d/final.png) |
| BUG-04 | - | ❌ Failed | 1/2 | [video](BUG-04/recording.avi) · [final](BUG-04/final.png) |

## BUG-03 — 2-character Product Name accepted

**Verdict:** ❌ Failed · 21.2s

**Logs:** [console](BUG-03/console.log) — 3 errors/warnings · [network](BUG-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the return form signed out and fill it with Product Name "TV" | done | [step 1](BUG-03/step-01.png) |
| 2 | Click "Submit" | done | [step 2](BUG-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows the Product Name message | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |
| No thank-you page | `textNotContains`  "Thank you for submitting your return request" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |

## BUG-03b — 2-character Product Code accepted

**Verdict:** ❌ Failed · 21.3s

**Logs:** [console](BUG-03b/console.log) — 3 errors/warnings · [network](BUG-03b/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the return form signed out and fill it with Product Code "P1" | done | [step 1](BUG-03b/step-01.png) |
| 2 | Click "Submit" | done | [step 2](BUG-03b/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The form stays open and shows the Product Code message | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |
| No thank-you page | `textNotContains`  "Thank you for submitting your return request" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |

## BUG-03c — 1-character Product Name and Code (context)

**Verdict:** ❌ Failed · 20.1s

**Logs:** [console](BUG-03c/console.log) — 3 errors/warnings · [network](BUG-03c/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the return form signed out and fill it with Product Name "X" and Product Code "Y" | done | [step 1](BUG-03c/step-01.png) |
| 2 | Click "Submit" | done | [step 2](BUG-03c/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) 1 character refused for Product Name | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |
| (context) 1 character refused for Product Code | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Returns Returns Thank you for submitting your ret… | ❌ |

## BUG-03d — Empty Product Name and Code (context)

**Verdict:** ✅ Passed · 19.5s

**Logs:** [console](BUG-03d/console.log) — 3 errors/warnings · [network](BUG-03d/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the return form signed out and leave Product Name and Product Code empty | done | [step 1](BUG-03d/step-01.png) |
| 2 | Click "Submit" | done | [step 2](BUG-03d/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) empty Product Name refused | `textContains`  "Product Name must be greater than 3 and less than 255 characters!" | …E-Mail Product Information Product Name Product Name must be greater than 3 and less than 255 characters! Product Code Product Model must be grea… | ✅ |
| (context) empty Product Code refused | `textContains`  "Product Model must be greater than 3 and less than 64 characters!" | … less than 255 characters! Product Code Product Model must be greater than 3 and less than 64 characters! Quantity Reason for Return Dead On Arri… | ✅ |

## BUG-04 — Header My Orders signs a signed-in customer out

**Verdict:** ❌ Failed · 43.9s

**Logs:** [console](BUG-04/console.log) — 12 errors/warnings · [network](BUG-04/network.log) — 12 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.orders.1797853509.hdr@example.com and click Continue to open My Account | done | [step 1](BUG-04/step-01.png) |
| 2 | Open the store home page | done | [step 2](BUG-04/step-02.png) |
| 3 | Open the "My account" menu in the header | done | [step 3](BUG-04/step-03.png) |
| 4 | Click "My Orders" | done | [step 4](BUG-04/step-04.png) |
| 5 | Press Back | done | [step 5](BUG-04/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The Orders page opens | `urlContains`  "route=account/order" | https://ecommerce-playground.lambdatest.io/index.php?route=common/home | ❌ |
| Customer stays signed in | `textNotContains`  "Invalid token session" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Free Shipping Orders over $100 30 Days Return Mon… | ✅ |

## Reviewer notes

- **BUG-03, BUG-03b: reproduced.** "TV" (`BUG-03/filled.png` shows it in the field) and "P1" were accepted and the thank-you page was shown. Draft `BugReports/DRAFT-ORDERS/BUG-03`.
- **BUG-03c (context):** 1 character ("X" / "Y") is accepted too (`final.png`: thank-you page).
- **BUG-03d (context):** empty fields are refused with both messages, so only a minimum length check is missing.
- **BUG-04: reproduced.** `after-my-orders.png` shows the login page with "Warning: Invalid token session. Please login again!". The `textNotContains` check passed only because the last step (Back, then reload) left the home page; the decisive evidence is the screenshot. Added to the PRAC-111 draft comment.
- Each BUG-03 case created a guest return request on the demo store (Order ID 999999999).
