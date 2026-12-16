# Test execution — PRAC-28 (repro)

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:17 (4.1 min) |
| Result | 3 ⚠️ Error · 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ⚠️ Error | - | [video](TC-01/recording.avi) |
| TC-03 | - | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-08 | - | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| BUG-01 | - | ❌ Failed | 1/3 | [video](BUG-01/recording.avi) · [final](BUG-01/final.png) |
| BUG-02 | - | ❌ Failed | 1/2 | [video](BUG-02/recording.avi) · [final](BUG-02/final.png) |

## TC-01 — Registering with all required fields and an accepted Privacy Policy creates the account

**Verdict:** ⚠️ Error · 70.4s · The HTTP request to the remote WebDriver server for URL http://localhost:64856/session/2e5281836c291e036c64c7d5be7a3931/url timed out after 60 seconds.

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

## TC-03 — A telephone number without a country code shows the validation message

**Verdict:** ⚠️ Error · 30.6s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-03/step-01.png) |

## TC-08 — Missing Telephone blocks registration

**Verdict:** ⚠️ Error · 42.7s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values, leaving Telephone empty | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## BUG-01 — Register Account form has no Telephone field

**Verdict:** ❌ Failed · 36.3s

**Logs:** [console](BUG-01/console.log) — 0 errors/warnings · [network](BUG-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register | done | [step 1](BUG-01/step-01.png) |
| 2 | Scroll through the form to the Privacy Policy toggle | done | [step 2](BUG-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-01/AC-03: the form has a Telephone field | `visible` text="Telephone" (input)  | No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| AC-01/AC-03: a 'Telephone' label is shown on the form | `textContains` css=#content form "Telephone" | Your Personal Details First Name Last Name E-Mail Your Password Password Newsletter Subscribe I have read and agree to the Privacy Policy Continue | ❌ |
| (context) the form has exactly 4 text inputs: First Name, Last Name, E-Mail, Password | `countEquals` css=#content form input[type=text], #content form input[type=email], #content form input[type=password], #content form input[type=tel] "4" | 4 | ✅ |

## BUG-02 — Register Account form has no Password Confirm field

**Verdict:** ❌ Failed · 68.0s

**Logs:** [console](BUG-02/console.log) — 0 errors/warnings · [network](BUG-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open https://ecommerce-playground.lambdatest.io/index.php?route=account/register | done | [step 1](BUG-02/step-01.png) |
| 2 | Scroll to the 'Your Password' section | done | [step 2](BUG-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| AC-01: the form has a Password Confirm field | `visible` text="Password Confirm" (input)  | No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) the form has exactly 1 password input | `countEquals` css=#content form input[type=password] "1" | 1 | ✅ |
