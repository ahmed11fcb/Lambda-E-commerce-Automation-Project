# Test execution — PRAC-29

| | |
|---|---|
| Source | `TestCases/PRAC-29-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:19 (2.5 min) |
| Result | 2 ❌ Failed · 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-19 | - | ❌ Failed | 2/3 | [video](TC-19/recording.avi) · [final](TC-19/final.png) |
| TC-19-registered | - | ❌ Failed | 1/2 | [video](TC-19-registered/recording.avi) · [final](TC-19-registered/final.png) |
| TC-12 | - | ⚠️ Error | - | [video](TC-12/recording.avi) · [final](TC-12/final.png) |

## TC-19 — Unregistered e-mail + wrong password: Password field emptied after the failed login

**Verdict:** ❌ Failed · 13.0s

**Logs:** [console](TC-19/console.log) — 3 errors/warnings · [network](TC-19/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Login page | done | [step 1](TC-19/step-01.png) |
| 2 | Enter notregistered.du7qdjp8@example.com | done | [step 2](TC-19/step-02.png) |
| 3 | Enter WrongPassword123! | done | [step 3](TC-19/step-03.png) |
| 4 | Click Login and wait for the error | done | [step 4](TC-19/step-04.png) |
| 5 | Look at the Password field | done | [step 5](TC-19/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Password" field is empty (TC-19) | `valueEquals` css=#form-login #input-password "" | WrongPassword123! | ❌ |
| (context) login error shown | `textContains` xpath=//div[contains(@class,'alert-danger')] "Warning" | Warning: No match for E-Mail Address and/or Password. | ✅ |
| (context) still on Login page | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ✅ |

## TC-19-registered — Registered e-mail + wrong password: Password field emptied after the failed login

**Verdict:** ❌ Failed · 56.0s

**Logs:** [console](TC-19-registered/console.log) — 3 errors/warnings · [network](TC-19-registered/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.runner.prac29.du7qdjp8@example.com and log out | done | [step 1](TC-19-registered/step-01.png) |
| 2 | Enter qa.runner.prac29.du7qdjp8@example.com | done | [step 2](TC-19-registered/step-02.png) |
| 3 | Enter WrongPassword123! | done | [step 3](TC-19-registered/step-03.png) |
| 4 | Click Login and wait for the error | done | [step 4](TC-19-registered/step-04.png) |
| 5 | Look at the Password field | done | [step 5](TC-19-registered/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "Password" field is empty (TC-19) | `valueEquals` css=#form-login #input-password "" | WrongPassword123! | ❌ |
| (context) login error shown | `textContains` xpath=//div[contains(@class,'alert-danger')] "Warning" | Warning: No match for E-Mail Address and/or Password. | ✅ |

## TC-12 — Order History link and page heading

**Verdict:** ⚠️ Error · 81.2s · Step 2 could not be performed: No visible element for xpath=//div[@id='content']//h1[contains(.,'My Account')] after 30s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-12/console.log) — 3 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.runner.prac29.du7qdjp8b@example.com, log out, open Login | done | [step 1](TC-12/step-01.png) |
| 2 | Log in | ⚠️ No visible element for xpath=//div[@id='content']//h1[contains(.,'My Account')] after 30s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-12/step-02.png) |
