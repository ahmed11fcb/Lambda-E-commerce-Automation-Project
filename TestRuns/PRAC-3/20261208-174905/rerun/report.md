# Test execution — PRAC-3

| | |
|---|---|
| Source | `TestCases/PRAC-3-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:22 (1.2 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-04 | PRAC-45 | ❌ Failed | 1/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |

## TC-04 — An out-of-stock product shows an "Out Of Stock" availability badge

**Verdict:** ❌ Failed · 72.0s

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the `MacBook Air` product page (product_id=44) | done | [step 1](TC-04/step-01.png) |
| 2 | Read the product's stated availability | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The availability line reads "Out Of Stock" | `textContains`  "Availability: Out Of Stock" | …uct Code: Product 17 Reward Points: 700 Availability: Out Of Stock 0 reviews / Write a review $1,202.00 Ex… | ✅ |
| ... and is rendered as a highlighted badge rather than plain text. | `visible` xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock']  | No visible element for xpath=//*[contains(@class,'badge')][normalize-space()='Out Of Stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
