# Test execution — PRAC-29

| | |
|---|---|
| Source | `TestCases/PRAC-29-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:22 (0.8 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-12 | - | ❌ Failed | 3/5 | [video](TC-12/recording.avi) · [final](TC-12/final.png) |

## TC-12 — Order History link and page heading

**Verdict:** ❌ Failed · 50.1s

**Logs:** [console](TC-12/console.log) — 3 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.runner.prac29.du7qdjp8c@example.com, log out, open Login | done | [step 1](TC-12/step-01.png) |
| 2 | Log in | done | [step 2](TC-12/step-02.png) |
| 3 | Click Order History in the account column | done | [step 3](TC-12/step-03.png) |
| 4 | Refresh the page | done | [step 4](TC-12/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The page heading reads "Order History" (TC-12) | `textEquals` css=#content h1 "Order History" | Orders | ❌ |
| (context) account-column link text | `textEquals` css=#column-right a[href*='route=account/order'] "Order History" | Order History | ✅ |
| (context) browser tab title | `titleContains`  "Order History" | Orders | ❌ |
| 2. Still signed in after refresh (Logout shown) | `visible` css=#column-right a[href*='route=account/logout']  | visible | ✅ |
| (context) order route | `urlContains`  "route=account/order" | https://ecommerce-playground.lambdatest.io/?route=account/order&language=en-gb&customer_token=e2ace52ba20c6d100f5565315d | ✅ |
