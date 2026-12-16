# Test execution — PRAC-2

| | |
|---|---|
| Source | `TestCases/PRAC-2-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:39 (0.8 min) |
| Result | 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-31 | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |

## TC-01 — Adjusting the price slider range updates the grid to only products within that range

**Verdict:** ⚠️ Error · 50.7s · Step 2 could not be performed: No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category page with the left filter sidebar visible | done | [step 1](TC-01/step-01.png) |
| 2 | Adjust the price filter's minimum boundary upward | ⚠️ No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-01/step-02.png) |
