# Test execution — PRAC-29

| | |
|---|---|
| Source | `TestCases/PRAC-29-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:46 (4.4 min) |
| Result | 9 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ✅ Passed | 3/3 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ✅ Passed | 4/4 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ✅ Passed | 2/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 4/4 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ✅ Passed | 4/4 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ✅ Passed | 4/4 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ✅ Passed | 1/1 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ✅ Passed | 1/1 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |

## TC-01 — Successful login with a valid registered email and password

**Verdict:** ✅ Passed · 39.4s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer has a registered account and is on the Login page (account registered through the site as qa.runner.prac29.r2ydb34k@example.com, then logged out) | done | [step 1](TC-01/step-01.png) |
| 2 | Enter the registered account's email address in the "E-Mail Address" field | done | [step 2](TC-01/step-02.png) |
| 3 | Enter the registered account's password in the "Password" field | done | [step 3](TC-01/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-01/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The customer is signed in | `visible` css=#column-right a[href*="route=account/logout"]  | visible | ✅ |
| 2. The browser is taken to the account page | `urlContains`  "route=account/account" | https://ecommerce-playground.lambdatest.io/?route=account/account&language=en-gb&customer_token=<redacted> | ✅ |
| 2. The browser is taken to the account page | `textContains` css=#content "My Account" | My Account Edit your account information Change yo… | ✅ |

## TC-02 — Login with an unregistered email address shows an error and keeps the customer signed out

**Verdict:** ✅ Passed · 16.5s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer is on the Login page | done | [step 1](TC-02/step-01.png) |
| 2 | Enter an email address that is not registered to any account in the "E-Mail Address" field | done | [step 2](TC-02/step-02.png) |
| 3 | Enter any value in the "Password" field | done | [step 3](TC-02/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-02/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. An error message is displayed — exact text needs verification, see Open question 1 | `countAtLeast` xpath=//div[contains(@class,'alert-danger')] \| //div[contains(@class,'invalid-feedback')] \| //*[contains(@class,'text-danger')] "1" | 1 | ✅ |
| 2. The customer remains on the Login page and is not signed in | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ✅ |
| 2. The customer remains on the Login page and is not signed in | `visible` css=#form-login  | visible | ✅ |
| 2. The customer remains on the Login page and is not signed in | `notVisible` css=#column-right a[href*="route=account/logout"]  | not visible | ✅ |

## TC-03 — Forgotten-password request for a registered email starts the reset flow

**Verdict:** ✅ Passed · 33.0s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer has a registered account and has forgotten the password, and is on the Login page (account registered through the site as qa.runner.prac29.r2rku234@example.com, then logged out) | done | [step 1](TC-03/step-01.png) |
| 2 | Click the "Forgotten Password" link | done | [step 2](TC-03/step-02.png) |
| 3 | Enter the registered account's email address in the "E-Mail Address" field | done | [step 3](TC-03/step-03.png) |
| 4 | Submit the password-reset request | done | [step 4](TC-03/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The system starts the password-reset process for that email address (request accepted, shopper returned to Login) — receipt of the reset email is manual-only (no inbox) | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| The system starts the password-reset process for that email address — a confirmation is shown | `visible` css=.alert-success  | visible | ✅ |

## TC-04 — "Continue" in the New Customer section opens the registration page

**Verdict:** ✅ Passed · 21.2s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A visitor without an account is on the Login page | done | [step 1](TC-04/step-01.png) |
| 2 | Locate the "New Customer" / "Register Account" section on the Login page | done | [step 2](TC-04/step-02.png) |
| 3 | Click its "Continue" button | done | [step 3](TC-04/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The browser is taken to the account registration page. | `urlContains`  "route=account/register" | https://ecommerce-playground.lambdatest.io/?route=account/register&language=en-gb | ✅ |
| The browser is taken to the account registration page. | `textContains` css=h1 "Register Account" | Register Account | ✅ |

## TC-05 — Login attempt with an empty email field is blocked

**Verdict:** ✅ Passed · 16.1s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer is on the Login page | done | [step 1](TC-05/step-01.png) |
| 2 | Leave the "E-Mail Address" field empty | done | [step 2](TC-05/step-02.png) |
| 3 | Enter any value in the "Password" field | done | [step 3](TC-05/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-05/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The customer is not signed in | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ✅ |
| 1. The customer is not signed in | `visible` css=#form-login  | visible | ✅ |
| 1. The customer is not signed in | `notVisible` css=#column-right a[href*="route=account/logout"]  | not visible | ✅ |
| 2. A validation message is shown — exact text needs verification, see Open question 3 | `countAtLeast` xpath=//div[contains(@class,'alert-danger')] \| //div[contains(@class,'invalid-feedback')] \| //*[contains(@class,'text-danger')] "1" | 1 | ✅ |

## TC-06 — Login attempt with an empty password field is blocked

**Verdict:** ✅ Passed · 44.1s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer is on the Login page (account registered through the site as qa.runner.prac29.r2d0vu2e@example.com, then logged out) | done | [step 1](TC-06/step-01.png) |
| 2 | Enter any registered email address in the "E-Mail Address" field | done | [step 2](TC-06/step-02.png) |
| 3 | Leave the "Password" field empty | done | [step 3](TC-06/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-06/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The customer is not signed in | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ✅ |
| 1. The customer is not signed in | `visible` css=#form-login  | visible | ✅ |
| 1. The customer is not signed in | `notVisible` css=#column-right a[href*="route=account/logout"]  | not visible | ✅ |
| 2. A validation message is shown — exact text needs verification, see Open question 3 | `countAtLeast` xpath=//div[contains(@class,'alert-danger')] \| //div[contains(@class,'invalid-feedback')] \| //*[contains(@class,'text-danger')] "1" | 1 | ✅ |

## TC-07 — Login with a registered email and an incorrect password shows an error

**Verdict:** ✅ Passed · 34.4s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer has a registered account and is on the Login page (account registered through the site as qa.runner.prac29.r2mfhjqd@example.com, then logged out) | done | [step 1](TC-07/step-01.png) |
| 2 | Enter the registered account's email address in the "E-Mail Address" field | done | [step 2](TC-07/step-02.png) |
| 3 | Enter a password that does not match the account (e.g. `WrongPassword123!`) in the "Password" field | done | [step 3](TC-07/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-07/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. An error message is displayed — exact text needs verification, see Open question 1 | `countAtLeast` xpath=//div[contains(@class,'alert-danger')] \| //div[contains(@class,'invalid-feedback')] \| //*[contains(@class,'text-danger')] "1" | 1 | ✅ |
| 2. The customer remains on the Login page and is not signed in | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/index.php?route=account/login | ✅ |
| 2. The customer remains on the Login page and is not signed in | `visible` css=#form-login  | visible | ✅ |
| 2. The customer remains on the Login page and is not signed in | `notVisible` css=#column-right a[href*="route=account/logout"]  | not visible | ✅ |

## TC-08 — Forgotten-password request for an unregistered email

**Verdict:** ✅ Passed · 17.8s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer is on the Login page and does not have a registered account under the email they will use | done | [step 1](TC-08/step-01.png) |
| 2 | Click the "Forgotten Password" link | done | [step 2](TC-08/step-02.png) |
| 3 | Enter an email address that is not registered to any account in the "E-Mail Address" field | done | [step 3](TC-08/step-03.png) |
| 4 | Submit the password-reset request | done | [step 4](TC-08/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The system's response for an unregistered address is shown — wording judged in review (Open question 4) | `countAtLeast` css=.alert "1" | 1 | ✅ |

## TC-09 — Failed login attempt retains the entered email address

**Verdict:** ✅ Passed · 38.6s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The customer has a registered account and is on the Login page (account registered through the site as qa.runner.prac29.r20qi1hp@example.com, then logged out) | done | [step 1](TC-09/step-01.png) |
| 2 | Enter the registered account's email address in the "E-Mail Address" field | done | [step 2](TC-09/step-02.png) |
| 3 | Enter a password that does not match the account in the "Password" field | done | [step 3](TC-09/step-03.png) |
| 4 | Click the "Login" button | done | [step 4](TC-09/step-04.png) |
| 5 | Look at the "E-Mail Address" field after the error is shown | done | [step 5](TC-09/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The "E-Mail Address" field still contains the value entered in step 1. | `valueEquals` css=#form-login #input-email "qa.runner.prac29.r20qi1hp@example.com" | qa.runner.prac29.r20qi1hp@example.com | ✅ |

## Reviewer notes

All 9 cases pass in this final run. Earlier attempts in this folder had: page-load timeouts (`/url timed out after 60 seconds`) while
other agents loaded the same site; a 3 s fixed wait after Login / reset submit that was too short under load (the AJAX alert had not
yet appeared → TC-02/05/08 falsely failed); and re-used registration e-mails in a second run (account already exists → precondition Error).

**Plan fixes**
- Preconditions needing an account register a fresh one through `index.php?route=account/register` (made-up `qa.runner.prac29.<random>@example.com`,
  made-up password), then log out and open the Login page. Each run needs new addresses (re-registering an address fails).
- After clicking Login in negative cases the plan waits (≤ 20 s) for the error alert instead of a fixed 3 s; TC-03/TC-08 wait for `.alert`.
- TC-03: only "the reset process starts" is checked (redirect to Login + success alert). Receiving/using the reset e-mail is **manual-only** (no inbox).

**Observed texts (for the Open questions)**
- OQ1 — wrong password / unregistered e-mail (TC-02, TC-07): alert "Warning: No match for E-Mail Address and/or Password." (top-right toast, auto-fades).
- OQ3 — empty e-mail (TC-05) and empty password (TC-06): same server-side alert "Warning: No match for E-Mail Address and/or Password."; no HTML5/field-level validation.
- OQ2 — TC-03: redirect to the Login page with a green alert reading **"text_success"** (raw language key). Case passes as written, but this is a
  product defect → **BUG-01 (draft)**, reproduced in two runs. Evidence `TC-03/final.png`.
- OQ4 — TC-08: alert "Warning: The E-Mail Address was not found in our records!" — the store reveals that an address is not registered
  (account enumeration). This is what OQ4 asks the team to decide; listed as an open question, not filed as a bug.
- TC-09: the e-mail field keeps the entered value after the failed login (AJAX login, page not reloaded).
- Visual: the header cart badge shows "0" on every page here too (see PRAC-26 BUG-02).
