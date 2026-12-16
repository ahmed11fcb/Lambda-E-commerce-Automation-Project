# Test execution — PRAC-27

| | |
|---|---|
| Source | `TestCases/PRAC-27-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:54 (0.9 min) |
| Result | 2 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-03 | - | ✅ Passed | 2/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 3/3 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |

## TC-03 — Clicking "Continue Shopping" from the cart page returns the shopper to the homepage

**Verdict:** ✅ Passed · 23.9s

**Logs:** [console](TC-03/console.log) — 7 errors/warnings · [network](TC-03/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The shopper is on the cart page with at least one item in the cart | done | [step 1](TC-03/step-01.png) |
| 2 | On the cart page, click "Continue Shopping" | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The homepage loads | `urlContains`  "route=common/home" | https://ecommerce-playground.lambdatest.io/?route=common/home&language=en-gb | ✅ |
| The homepage loads | `titleContains`  "Your Store" | Your Store | ✅ |

## TC-04 — Cart contents are preserved after clicking "Continue Shopping" from the cart page

**Verdict:** ✅ Passed · 26.4s

**Logs:** [console](TC-04/console.log) — 8 errors/warnings · [network](TC-04/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The shopper has at least one item in the cart and is on the cart page | done | [step 1](TC-04/step-01.png) |
| 2 | Note the item(s) currently listed in the cart | done | [step 2](TC-04/step-02.png) |
| 3 | Click "Continue Shopping" | done | [step 3](TC-04/step-03.png) |
| 4 | From the homepage, open the cart again | done | [step 4](TC-04/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The same item(s) are still listed in the cart (1 line) | `countEquals` css=#content table tbody tr input[name="quantity"] "1" | 1 | ✅ |
| The same item(s) (iMac) are still listed in the cart | `visible` xpath=//div[@id='content']//table//td//a[normalize-space(.)='iMac']  | visible | ✅ |
| ...with the same quantities (1) | `valueEquals` css=input[name="quantity"] "1" | 1 | ✅ |
