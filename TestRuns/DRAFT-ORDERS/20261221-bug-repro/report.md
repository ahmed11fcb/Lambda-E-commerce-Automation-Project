# Test execution — DRAFT-ORDERS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-21 12:55 (1.9 min) |
| Result | 3 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-01 | - | ❌ Failed | 1/3 | [video](BUG-01/recording.avi) · [final](BUG-01/final.png) |
| BUG-01b | - | ❌ Failed | 1/2 | [video](BUG-01b/recording.avi) · [final](BUG-01b/final.png) |
| BUG-02 | - | ❌ Failed | 2/3 | [video](BUG-02/recording.avi) · [final](BUG-02/final.png) |

## BUG-01 — Footer Returns link signs a signed-in customer out

**Verdict:** ❌ Failed · 34.9s

**Logs:** [console](BUG-01/console.log) — 3 errors/warnings · [network](BUG-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the register page and create the account qa.returns.1797850521.a@example.com | done | [step 1](BUG-01/step-01.png) |
| 2 | Click Continue to open My Account | done | [step 2](BUG-01/step-02.png) |
| 3 | Scroll to the footer and click Returns in the Customer Service column | done | [step 3](BUG-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The returns list opens (address contains route=account/returns) | `urlContains`  "route=account/returns" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ❌ |
| 2. No "Warning: Invalid token session. Please login again!" is shown | `textNotContains`  "Invalid token session" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Login Warning: Invalid token session. Ple… | ❌ |
| (context) The page that opened is the login page | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |

## BUG-01b — Footer Returns link: the session has ended afterwards

**Verdict:** ❌ Failed · 43.3s

**Logs:** [console](BUG-01b/console.log) — 3 errors/warnings · [network](BUG-01b/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the register page and create the account qa.returns.1797850521.c@example.com | done | [step 1](BUG-01b/step-01.png) |
| 2 | Click Continue to open My Account | done | [step 2](BUG-01b/step-02.png) |
| 3 | Scroll to the footer and click Returns in the Customer Service column | done | [step 3](BUG-01b/step-03.png) |
| 4 | Press the browser Back button to return to the My Account page (its address still carries customer_token), then reload it | done | [step 4](BUG-01b/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. My Account opens again; the customer is still signed in | `urlContains`  "route=account/account" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ❌ |
| (context) The page that opened is the login page | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |

## BUG-02 — My Account has no link to the returns list

**Verdict:** ❌ Failed · 34.1s

**Logs:** [console](BUG-02/console.log) — 3 errors/warnings · [network](BUG-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the register page and create the account qa.returns.1797850521.b@example.com | done | [step 1](BUG-02/step-01.png) |
| 2 | Click Continue to open My Account | done | [step 2](BUG-02/step-02.png) |
| 3 | Scroll through the My Orders section and the sidebar | done | [step 3](BUG-02/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. My Account offers a link to the returns list that keeps the session | `countAtLeast` css=a[href*='route=account/returns'][href*='customer_token'] "1" | 0 | ❌ |
| (context) My Account does offer a session-keeping Order History link | `countAtLeast` css=a[href*='route=account/order'][href*='customer_token'] "1" | 2 | ✅ |
| (context) My Account offers "Your Transactions" | `countAtLeast` css=a[href*='route=account/transaction'][href*='customer_token'] "1" | 2 | ✅ |
