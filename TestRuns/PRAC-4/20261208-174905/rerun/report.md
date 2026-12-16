# Test execution — PRAC-4

| | |
|---|---|
| Source | `TestCases/PRAC-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:17 (1.1 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-13 | PRAC-65 | ❌ Failed | 0/2 | [video](TC-13/recording.avi) · [final](TC-13/final.png) |

## TC-13 — The missing-rating warning masks the review-text warning when both are invalid

**Verdict:** ❌ Failed · 63.5s

**Logs:** [console](TC-13/console.log) — 0 errors/warnings · [network](TC-13/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-13/step-01.png) |
| 2 | Leave the "Your Name" field empty | done | [step 2](TC-13/step-02.png) |
| 3 | Enter "x" in the "Your Review" field | done | [step 3](TC-13/step-03.png) |
| 4 | Leave every star rating control unselected | done | [step 4](TC-13/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-13/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. Exactly one alert is shown, not three | `countEquals` xpath=//*[contains(@class,'alert-danger') or contains(@class,'invalid-feedback') or contains(@class,'text-danger')][normalize-space()!=''] "1" | 0 | ❌ |
| 2. That alert reads "Warning: Please select a review rating!" | `textContains`  "Warning: Please select a review rating!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |
