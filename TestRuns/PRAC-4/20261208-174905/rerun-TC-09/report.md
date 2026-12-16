# Test execution — PRAC-4

| | |
|---|---|
| Source | `TestCases/PRAC-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:31 (0.4 min) |
| Result | 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-09 | PRAC-61 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |

## TC-09 — Choosing the "0" clear-rating control counts as no rating

**Verdict:** ⚠️ Error · 23.4s · Step 4 could not be performed: No visible element for css=#form-review input[name='rating'][value='0'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-09/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-09/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-09/step-03.png) |
| 4 | Select the "0" rating control — the clear-stars option shown alongside 1 to 5 | ⚠️ No visible element for css=#form-review input[name='rating'][value='0'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 4](TC-09/step-04.png) |
