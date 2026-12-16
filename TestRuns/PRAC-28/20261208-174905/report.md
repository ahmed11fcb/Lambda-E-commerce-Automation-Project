# Test execution — PRAC-28

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:05 (11.6 min) |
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

**Verdict:** ⚠️ Error · 48.9s · Step 4 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "John" in First Name | done | [step 1](TC-01/step-01.png) |
| 2 | Enter "Smith" in Last Name | done | [step 2](TC-01/step-02.png) |
| 3 | Enter "testuser+<timestamp>@example.com" in E-Mail | done | [step 3](TC-01/step-03.png) |
| 4 | Enter "+12025550123" in Telephone | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 4](TC-01/step-04.png) |

## TC-02 — Submitting without accepting the Privacy Policy blocks registration

**Verdict:** ⚠️ Error · 28.4s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-02/console.log) — 0 errors/warnings · [network](TC-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-02/step-01.png) |

## TC-03 — A telephone number without a country code shows the validation message

**Verdict:** ⚠️ Error · 48.8s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-03/step-01.png) |

## TC-04 — Choosing "No" for the newsletter subscription creates an account without a subscription

**Verdict:** ⚠️ Error · 31.6s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-04/step-01.png) |

## TC-05 — Missing First Name blocks registration

**Verdict:** ⚠️ Error · 65.6s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in Last Name, E-Mail, Telephone, Password and Password Confirm with valid values, leaving First Name empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-05/step-01.png) |

## TC-06 — Missing Last Name blocks registration

**Verdict:** ⚠️ Error · 39.0s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, E-Mail, Telephone, Password and Password Confirm with valid values, leaving Last Name empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-06/step-01.png) |

## TC-07 — Missing E-Mail blocks registration

**Verdict:** ⚠️ Error · 42.8s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values, leaving E-Mail empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-07/step-01.png) |

## TC-08 — Missing Telephone blocks registration

**Verdict:** ⚠️ Error · 42.9s · Step 1 could not be performed: No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Password and Password Confirm with valid values, leaving Telephone empty | ⚠️ No visible element for text="Password Confirm" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## TC-09 — Missing Password blocks registration

**Verdict:** ⚠️ Error · 32.8s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone and Password Confirm with valid values, leaving Password empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-09/step-01.png) |

## TC-10 — Missing Password Confirm blocks registration

**Verdict:** ⚠️ Error · 48.0s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-10/console.log) — 0 errors/warnings · [network](TC-10/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone and Password with valid values, leaving Password Confirm empty | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-10/step-01.png) |

## TC-11 — Password and Password Confirm mismatch blocks registration

**Verdict:** ⚠️ Error · 36.0s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-11/console.log) — 0 errors/warnings · [network](TC-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail and Telephone with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-11/step-01.png) |

## TC-12 — An invalid e-mail format blocks registration

**Verdict:** ⚠️ Error · 39.8s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-12/console.log) — 0 errors/warnings · [network](TC-12/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-12/step-01.png) |

## TC-13 — Registering with an e-mail address already in use blocks registration

**Verdict:** ⚠️ Error · 83.4s · Step 2 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-13/console.log) — 0 errors/warnings · [network](TC-13/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A customer account already exists for "testuser+<timestamp>@example.com" (created in TC-01) | done | [step 1](TC-13/step-01.png) |
| 2 | Fill in First Name, Last Name, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-13/step-02.png) |

## TC-14 — Choosing "Yes" for the newsletter subscription creates an account with a subscription

**Verdict:** ⚠️ Error · 45.9s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-14/console.log) — 0 errors/warnings · [network](TC-14/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail, Telephone, Password and Password Confirm with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-14/step-01.png) |

## TC-15 — A password shorter than the minimum allowed length is rejected

**Verdict:** ⚠️ Error · 31.5s · Step 1 could not be performed: No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-15/console.log) — 0 errors/warnings · [network](TC-15/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Fill in First Name, Last Name, E-Mail and Telephone with valid values | ⚠️ No visible element for text="Telephone" (input) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-15/step-01.png) |

## TC-16 — The newsletter Yes/No radio's default selection on page load

**Verdict:** ❌ Failed · 28.6s

**Logs:** [console](TC-16/console.log) — 0 errors/warnings · [network](TC-16/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Look at the newsletter subscription "Yes" / "No" radio buttons | done | [step 1](TC-16/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The default selection (Yes, No, or neither) is recorded so TC-04 and TC-14 can be scripted correctly — see Open question 1. (precondition of the step: a Yes and a No radio exist) | `countEquals` xpath=//input[@type='radio'][@name='newsletter'] "2" | 0 | ❌ |

## Reviewer notes

**Overall:** the live Register Account form (route=account/register) no longer matches the form the cases and the PRAC-28 acceptance criteria describe. It is now an OpenCart 4-style form with only First Name, Last Name, E-Mail, Password, a "Subscribe" toggle switch (Newsletter) and an "I have read and agree to the Privacy Policy" toggle, submitted by a **"Continue"** button. There is **no Telephone field, no Password Confirm field, no Yes/No newsletter radio and no "Register" button** (see `TC-16/final.png`, `inspect-register.png`). Every case that fills Telephone or Password Confirm therefore stops with Error at that step. This is a real finding, not a locator problem. The fields were looked up by their visible label/placeholder ("Telephone", "Password Confirm"), and `inspect --scope "#content"` lists every input on the form, so the targets were not guessed.

**Verdicts (all confirmed from screenshots):**
- TC-01, TC-02, TC-04 to TC-07, TC-09 to TC-15: Error. The Telephone field does not exist (TC-13 fails at step 2, after its precondition).
- TC-03, TC-08: Error. The Password Confirm field does not exist (both skip Telephone, so they fail on Password Confirm instead).
- TC-16: Failed. There are no Yes/No newsletter radios (0 found). Visual check of `TC-16/final.png` for the Expected Result ("record the default"): the newsletter control is a single "Subscribe" toggle switch and it is **off (not subscribed) by default**. This answers Open question 1 for the current UI.
- No checks ran in the Error cases, because a step failed. Their Expected Results stay unverified against the cases as written.

**Findings → bug drafts:**
- BUG-01: Telephone field missing, so `AC-01` and `AC-03` cannot be met (`BugReports/PRAC-28/BUG-01-register-form-missing-telephone-field.md`).
- BUG-02: Password Confirm field missing, so `AC-01` cannot be met (`BugReports/PRAC-28/BUG-02-register-form-missing-password-confirm-field.md`).
- Not drafted: the Yes/No radio is now a "Subscribe" toggle (`AC-04` is flagged "Needs verification" and is Open question 1, so this is an AC dispute). The button reads "Continue" instead of "Register" (case wording only).
- Reproduced in `repro/` (TC-03, TC-08, BUG-01, BUG-02) and `repro-tc01/` (TC-01). Console and network logs were clean in every case.

**Supplementary, exploratory only (`probe/`, not a verdict):** submitting the live form with the fields it does have (First/Last/E-Mail/Password + Privacy toggle) **creates the account**. The "Your Account Has Been Created!" page shows, and the account menu shows Logout. Submitting it empty gives inline messages: "First Name must be between 1 and 32 characters!", "Last Name must be between 1 and 32 characters!", "E-Mail Address does not appear to be valid!", "Password must be between 6 and 40 characters!". These suggest the intent of TC-01, TC-05 to TC-07, TC-09 and TC-15 is met on the current form, but the cases as written cannot be executed.

**Plan notes / fixes:**
- The case's "Register" button is mapped to the form's only submit button, `#content button.btn.btn-primary`, which is labelled "Continue".
- The Privacy Policy "checkbox" is `input[name="agree"]` (rendered as a toggle).
- Test data: the e-mails are made-up `qa.runner.prac28.<run><tc>k9@example.com` instead of the file's `testuser+<timestamp>` pattern, with a distinct literal per case and run (r1, r2, r3).
- TC-13: the precondition creates its own account (`qa.runner.prac28.r2tc13existingk9@example.com`), because TC-01 cannot create one. It then logs out and reopens Register.
- TC-15 hit a WebDriver HTTP timeout once and TC-01 hit one once in the repro. Both were infrastructure flakes caused by parallel load. On re-run they reproduced the Telephone Error.
- A single-case re-run (`--case`) overwrote report.md, so the full plan was re-run (emails r2) to restore the complete report. That run is the one above.
- No Jira sub-task keys exist for PRAC-28 (`parent = PRAC-28` returns none), so nothing was attached to Jira.

**Open questions:** TC-04, TC-11, TC-12, TC-13, TC-14, TC-15 and TC-16 are flagged under Open questions 1 to 6. The TC-16 failure (no radio) belongs to Open question 1 / `AC-04`'s "Needs verification" note, and is listed as an AC dispute, not a bug.
