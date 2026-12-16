# Test execution — PRAC-28

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:58 (8.2 min) |
| Result | 15 ⚠️ Error · 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ⚠️ Error | - | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ⚠️ Error | - | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ⚠️ Error | - | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ⚠️ Error | - | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ⚠️ Error | - | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | - | ⚠️ Error | - | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12 | - | ⚠️ Error | - | [video](TC-12/recording.avi) · [final](TC-12/final.png) |
| TC-13 | - | ⚠️ Error | - | [video](TC-13/recording.avi) · [final](TC-13/final.png) |
| TC-14 | - | ⚠️ Error | - | [video](TC-14/recording.avi) · [final](TC-14/final.png) |
| TC-15 | - | ⚠️ Error | - | [video](TC-15/recording.avi) · [final](TC-15/final.png) |
| TC-16 | - | ❌ Failed | 0/1 | [video](TC-16/recording.avi) · [final](TC-16/final.png) |

## TC-01 — Registering with all required fields and an accepted Privacy Policy creates the account

**Verdict:** ⚠️ Error · 22.1s · Step 4 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "John" in First Name | done | [step 1](TC-01/step-01.png) |
| 2 | Enter "Smith" in Last Name | done | [step 2](TC-01/step-02.png) |
| 3 | Enter "testuser+<timestamp>@example.com" in E-Mail | done | [step 3](TC-01/step-03.png) |
| 4 | Enter "+12025550123" in Telephone | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 4](TC-01/step-04.png) |

## TC-02 — Submitting without accepting the Privacy Policy blocks registration

**Verdict:** ⚠️ Error · 21.2s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-02/console.log) — 0 errors/warnings · [network](TC-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-02/step-01.png) |

## TC-03 — A telephone number without a country code shows the validation message

**Verdict:** ⚠️ Error · 21.6s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-03/step-01.png) |

## TC-04 — Choosing "No" for the newsletter subscription creates an account without a subscription

**Verdict:** ⚠️ Error · 32.8s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-04/step-01.png) |

## TC-05 — Missing First Name blocks registration

**Verdict:** ⚠️ Error · 21.6s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in Last Name, E-Mail, Telephone, Password and Password Confirm with valid values, leaving First Name empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-05/step-01.png) |

## TC-06 — Missing Last Name blocks registration

**Verdict:** ⚠️ Error · 24.6s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, E-Mail, Telephone, Password and Password Confirm with valid values, leaving Last Name empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-06/step-01.png) |

## TC-07 — Missing E-Mail blocks registration

**Verdict:** ⚠️ Error · 33.8s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values, leaving E-Mail empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-07/step-01.png) |

## TC-08 — Missing Telephone blocks registration

**Verdict:** ⚠️ Error · 45.3s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values, leaving Telephone empty | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## TC-09 — Missing Password blocks registration

**Verdict:** ⚠️ Error · 38.7s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone and Password Confirm with valid values, leaving Password empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-09/step-01.png) |

## TC-10 — Missing Password Confirm blocks registration

**Verdict:** ⚠️ Error · 40.5s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-10/console.log) — 0 errors/warnings · [network](TC-10/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone and Password with valid values, leaving Password Confirm empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-10/step-01.png) |

## TC-11 — Password and Password Confirm mismatch blocks registration

**Verdict:** ⚠️ Error · 29.9s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-11/console.log) — 0 errors/warnings · [network](TC-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail and Telephone with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-11/step-01.png) |

## TC-12 — An invalid e-mail format blocks registration

**Verdict:** ⚠️ Error · 27.7s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-12/console.log) — 0 errors/warnings · [network](TC-12/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-12/step-01.png) |

## TC-13 — Registering with an e-mail address already in use blocks registration

**Verdict:** ⚠️ Error · 54.5s · Step 2 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-13/console.log) — 0 errors/warnings · [network](TC-13/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A customer account already exists for "testuser+<timestamp>@example.com" (created in TC-01) | done | [step 1](TC-13/step-01.png) |
| 2 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-13/step-02.png) |

## TC-14 — Choosing "Yes" for the newsletter subscription creates an account with a subscription

**Verdict:** ⚠️ Error · 30.7s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-14/console.log) — 0 errors/warnings · [network](TC-14/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-14/step-01.png) |

## TC-15 — A password shorter than the minimum allowed length is rejected

**Verdict:** ⚠️ Error · 25.5s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-15/console.log) — 0 errors/warnings · [network](TC-15/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail and Telephone with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-15/step-01.png) |

## TC-16 — The newsletter Yes/No radio's default selection on page load

**Verdict:** ❌ Failed · 23.1s

**Logs:** [console](TC-16/console.log) — 0 errors/warnings · [network](TC-16/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Look at the newsletter subscription "Yes" / "No" radio buttons | done | [step 1](TC-16/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The default selection (Yes, No, or neither) is recorded so TC-04 and TC-14 can be scripted correctly — see Open question 1. | `countEquals` xpath=//input[@type='radio'][@name='newsletter'] "2" | 0 | ❌ |
