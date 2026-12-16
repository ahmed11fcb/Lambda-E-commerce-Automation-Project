# Test execution — PRAC-4

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:11 (0.6 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| Q1 | - | ❌ Failed | 1/3 | [final](Q1/final.png) |

## Q1 — no rating quick capture

**Verdict:** ❌ Failed · 35.1s

**Logs:** [console](Q1/console.log) — 0 errors/warnings · [network](Q1/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | open | done | [step 1](Q1/step-01.png) |
| 2 | click | done | [step 2](Q1/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) a rating message exists anywhere in DOM | `countAtLeast` xpath=//*[contains(normalize-space(.),'review rating') and not(*)] "1" | 0 | ❌ |
| (context) a rating error container exists | `countAtLeast` css=#error-rating, [id^='error-rating'] "1" | 1 | ✅ |
| (context) alert container | `textContains` xpath=//*[@id='alert' or contains(@class,'toast-container') or @id='notification-box-top'][1] "rating" |  | ❌ |
