# Test execution — PRAC-28 (repro)

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:21 (0.8 min) |
| Result | 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |

## TC-01 — Registering with all required fields and an accepted Privacy Policy creates the account

**Verdict:** ⚠️ Error · 49.1s · Step 4 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "John" in First Name | done | [step 1](TC-01/step-01.png) |
| 2 | Enter "Smith" in Last Name | done | [step 2](TC-01/step-02.png) |
| 3 | Enter "testuser+<timestamp>@example.com" in E-Mail | done | [step 3](TC-01/step-03.png) |
| 4 | Enter "+12025550123" in Telephone | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 4](TC-01/step-04.png) |
