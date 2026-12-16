# Test execution — PRAC-30

| | |
|---|---|
| Source | `TestCases/PRAC-30-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 11:20 (0.5 min) |
| Result | 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-12 | - | ✅ Passed | 2/2 | [video](TC-12/recording.avi) · [final](TC-12/final.png) |

## TC-12 — Wishlist contents persist after refreshing the page

**Verdict:** ✅ Passed · 28.4s

**Logs:** [console](TC-12/console.log) — 3 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and is on the Wishlist page with "iMac" listed there | done | [step 1](TC-12/step-01.png) |
| 2 | Refresh the browser page | done | [step 2](TC-12/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" still appears on the Wishlist page after the refresh. | `textEquals` css=h1 "My Wishlist" | My Wishlist | ✅ |
| "iMac" still appears on the Wishlist page after the refresh. | `visible` xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac']  | visible | ✅ |
