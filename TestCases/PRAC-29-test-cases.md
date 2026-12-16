# PRAC-29 — Log In and Recover a Forgotten Password

| | |
|---|---|
| Story | [PRAC-29](https://your-domain.atlassian.net/browse/PRAC-29) — Log In and Recover a Forgotten Password |
| Status | To Do |
| Priority | High |
| Feature | Account Login |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 9 (4 from AC, 5 added: 2 more for `AC-02` / `AC-03`, 3 `inferred`) |

> As a returning customer,
> I want to log in with my email and password, or recover a forgotten password,
> So that I can access my account and order history.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| fresh generated address of the form `qa.runner.prac29.<random>@example.com` | registered login email (`TC-01`, `TC-03`, `TC-07`, `TC-09`) — each case registers its own account in its precondition, because the store locks an address for an hour after five failed logins | no — pattern used in the 2026-12-09 run; Open question 5 resolved |
| `Qa!Runner2026x` | password of that freshly registered account (`TC-01`, `TC-03`, `TC-07`, `TC-09`) | no — used in the 2026-12-09 run (the SpecFlow suite uses `QaSpecflow#2026` for the same purpose) |
| `QA` / `Runner` | First Name / Last Name used to register that account | no — used in the 2026-12-09 run |
| fresh generated address of the form `notregistered.<random>@example.com` | an email address with no matching account (`TC-02`, `TC-06`, `TC-08`) — generated per run so that repeated runs do not hit the lockout after five failed logins on one address | not needed — any address never registered on the store |
| `WrongPassword123!` | a password that does not match any account (`TC-02`, `TC-05`, `TC-07`, `TC-09`) | no |
| "Warning: No match for E-Mail Address and/or Password." | login-failure message for an unregistered email, an empty email or an empty password (`TC-02`, `TC-05`, `TC-06`) | yes — confirmed on the redesigned store 2026-12-09, see Open questions 1 and 3 |
| "Warning: The E-Mail Address was not found in our records!" | forgotten-password response for an unregistered email (`TC-08`) | yes — confirmed 2026-12-09, see Open question 4 |
| "Logout" | account-menu entry showing the customer is signed in (`TC-01`) | partly — the 2026-12-09 run found a link to `route=account/logout` in the account column after login (`TestRuns/PRAC-29/20261209-revised/report.md`); its label "Logout" was not asserted |
| "My Account" | account page heading after a successful login (`TC-01`) | yes — confirmed 2026-12-09 |
| "Register Account" | registration page heading (`TC-04`) | yes — confirmed 2026-12-09 |
| forgotten-password behaviour | `AC-03` flow (`TC-03`) | partly — an accepted request returns to the Login page with a success alert; its text is the raw key `text_success` (PRAC-110); intended wording still open, see Open question 2 |
| "Continue" button in the "New Customer" section | `AC-04` control (`TC-04`) | yes — label confirmed on the redesigned store 2026-12-09 |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Log in with a valid registered email and password | P1 |
| TC-02 | Show an error and keep the customer signed out on a login with an unregistered email address | P1 |
| TC-03 | Start the reset flow with a forgotten-password request for a registered email | P1 |
| TC-04 | Open the registration page with "Continue" in the New Customer section | P1 |
| TC-05 | Block a login attempt with an empty email field | P2 |
| TC-06 | Block a login attempt with an empty password field | P2 |
| TC-07 | Show an error on a login with a registered email and an incorrect password | P2 |
| TC-08 | Request a forgotten password for an unregistered email | P2 |
| TC-09 | Retain the entered email address after a failed login attempt | P2 |

---

## Test cases

### TC-01 — Log in with a valid registered email and password

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Account Login |
| **Summary** | Log in with a valid registered email and password |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "Qa!Runner2026x" in the "Password" field
3. Click the "Login" button

**Expected Result:**

1. The customer is signed in — the account menu shows "Logout"
2. The account page opens with the heading "My Account"

---

### TC-02 — Show an error and keep the customer signed out on a login with an unregistered email address

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Account Login |
| **Summary** | Show an error and keep the customer signed out on a login with an unregistered email address |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Enter a freshly generated address of the form "notregistered.<random>@example.com" in the "E-Mail Address" field
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button

**Expected Result:**

1. The message "Warning: No match for E-Mail Address and/or Password." is shown
2. The customer remains on the Login page and is not signed in

---

### TC-03 — Start the reset flow with a forgotten-password request for a registered email

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Account Login |
| **Summary** | Start the reset flow with a forgotten-password request for a registered email |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Click the "Forgotten Password" link
2. Enter the address registered in the precondition in the "E-Mail Address" field
3. Click the "Continue" button

**Expected Result:**

The reset request is accepted and a plain-language confirmation is shown — not a raw key such as `text_success` (PRAC-110). The exact wording, and whether a reset e-mail is sent or a security question is asked, is still Open question 2.

---

### TC-04 — Open the registration page with "Continue" in the New Customer section

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Account Login |
| **Summary** | Open the registration page with "Continue" in the New Customer section |
| **Preconditions** | A visitor without an account is on the Login page |

**Steps:**

1. Click the "Continue" button in the "New Customer" section

**Expected Result:**

The account registration page opens with the heading "Register Account".

---

### TC-05 — Block a login attempt with an empty email field

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Account Login |
| **Summary** | Block a login attempt with an empty email field |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Leave the "E-Mail Address" field empty
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button

**Expected Result:**

1. The customer is not signed in
2. The message "Warning: No match for E-Mail Address and/or Password." is shown (the store has no separate field-level message — Open question 3)

---

### TC-06 — Block a login attempt with an empty password field

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Account Login |
| **Summary** | Block a login attempt with an empty password field |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Enter a freshly generated address of the form "notregistered.<random>@example.com" in the "E-Mail Address" field
2. Leave the "Password" field empty
3. Click the "Login" button

**Expected Result:**

1. The customer is not signed in
2. The message "Warning: No match for E-Mail Address and/or Password." is shown (the store has no separate field-level message — Open question 3)

---

### TC-07 — Show an error on a login with a registered email and an incorrect password

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Account Login |
| **Summary** | Show an error on a login with a registered email and an incorrect password |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button

**Expected Result:**

1. An error message is displayed — expected to be "Warning: No match for E-Mail Address and/or Password."; the wording is recorded for an unregistered email but not yet for a registered email with a wrong password, see Open question 1
2. The customer remains on the Login page and is not signed in

---

### TC-08 — Request a forgotten password for an unregistered email

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Account Login |
| **Summary** | Request a forgotten password for an unregistered email |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Click the "Forgotten Password" link
2. Enter a freshly generated address of the form "notregistered.<random>@example.com" in the "E-Mail Address" field
3. Click the "Continue" button

**Expected Result:**

The message "Warning: The E-Mail Address was not found in our records!" is shown — see Open question 4.

---

### TC-09 — Retain the entered email address after a failed login attempt

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Account Login |
| **Summary** | Retain the entered email address after a failed login attempt |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button
4. Look at the "E-Mail Address" field after the error is shown

**Expected Result:**

The "E-Mail Address" field still contains the address entered in step 1.

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - negative, P1  (message confirmed 2026-12-09 - Open question 1)
TC-03 -> AC-03 - happy path, P1  (wording still open - Open question 2; fails on PRAC-110)
TC-04 -> AC-04 - happy path, P1
TC-05 -> inferred (no AC) - negative, P2  (message confirmed 2026-12-09 - Open question 3)
TC-06 -> inferred (no AC) - negative, P2  (message confirmed 2026-12-09 - Open question 3)
TC-07 -> AC-02 - negative, P2  (the "correct email, wrong password" variant of AC-02)
TC-08 -> AC-03 - negative, P2  (message confirmed 2026-12-09 - Open question 4)
TC-09 -> inferred (no AC) - state, P2
```

Every acceptance criterion is covered by at least one P1 case. The three `inferred` cases
(`TC-05`, `TC-06`, `TC-09`) are not required by the story — raise them with the team, since they
may be gaps in the acceptance criteria themselves rather than extra tests.

## Open questions for the team

1. **`AC-02` does not give the exact error message text — partly resolved.** `TC-02` and `TC-07` assert that an
   error is shown and the customer stays signed out, but the literal wording (e.g. something
   like "Warning: No match for E-Mail Address and/or Password.") needs confirming against
   the live theme before it can be asserted precisely.
   *Live site 2026-12-09:* partly resolved — an unregistered email shows "Warning: No match for E-Mail Address
   and/or Password." (re-confirmed on the redesigned store). `TC-02` and `TC-07` passed in
   `TestRuns/PRAC-29/20261209-revised/`, but that run only checked that an error is shown; the
   exact text for a registered email with a wrong password (`TC-07`) is not recorded.
2. **`AC-03` does not say what the password-reset flow actually does.** Does it send a reset
   email, ask a security question, or something else? `TC-03` is written to assert that "the
   process starts" without assuming which — needs the exact flow from the team.
   *Live site 2026-12-09:* submitting a registered email returns the customer to the Login page
   with a green success alert whose text is the raw language key `text_success` (PRAC-110); no
   security question was asked. Whether a reset e-mail is sent was not verified (no inbox).
   The intended confirmation wording is still open.
3. **Empty-field validation is not covered by any AC.** `TC-05` and `TC-06` assume some kind of
   validation message appears for an empty "E-Mail Address" or "Password" field, but neither
   the exact message nor whether it is client-side (HTML5) or server-side is confirmed.
   *Live site 2026-12-09:* resolved — an empty email and an empty password both get the same
   generic "Warning: No match for E-Mail Address and/or Password."; there is no separate
   client- or server-side field message. `TC-05` and `TC-06` passed.
4. **Forgotten-password behaviour for an unregistered email is not specified.** `TC-08` assumes
   *some* response is shown but not its content — confirm whether the system reveals that the
   address isn't registered (a security consideration) or shows a generic message.
   *Live site 2026-12-09:* resolved — the store shows "Warning: The E-Mail Address was not found
   in our records!", so it does reveal that the address is not registered. Whether that is
   acceptable is for the team to decide.
5. **No known-good test account exists yet.** `TC-01`, `TC-03`, `TC-07` and `TC-09` all require a
   registered email/password pair on the live store. This needs to be created (or an existing
   one provided) before any of these cases can be run, manually or automated.
   *Live site 2026-12-09:* resolved — each of these cases registers a fresh `@example.com`
   account in its own precondition and logs out (the run used
   `qa.runner.prac29.<random>@example.com` with `Qa!Runner2026x`; the SpecFlow suite uses
   `qa.specflow.<guid>@example.com` with `QaSpecflow#2026`).

## Revision 2026-12-09

Verified against the redesigned live store on 2026-12-09 — no case needed changing. The Login
page still shows "New Customer" with "Continue", "Returning Customer" with "E-Mail Address",
"Password", the "Forgotten Password" link and the "Login" button; the reset page still has
"E-Mail Address" and "Continue". All nine cases re-run as written (`TestRuns/PRAC-29/20261209-revised/`).

**Kept unchanged because of a filed bug**

- `TC-03` — PRAC-110 (the reset confirmation reads the raw key "text_success"); the expected result
  is not rewritten to accept that text.

## Revision 2026-12-14

Review fixes. No site behaviour was re-checked; the facts come from
`TestRuns/PRAC-29/20261209-revised/report.md` and the live-confirmed messages recorded in
`SpecFlowSeleniumTests/StepDefinitions/loginSteps.cs`. No id was renumbered or removed.

- Header — "5 added" split into 2 more for `AC-02` / `AC-03` (`TC-07`, `TC-08`) and 3 `inferred` (`TC-05`, `TC-06`, `TC-09`).
- Test data — "none exists yet" rows replaced by the fresh `qa.runner.prac29.<random>@example.com` account, password `Qa!Runner2026x` and names `QA` / `Runner` used in the run; confirmed messages and headings added; "Continue" label marked confirmed; forgotten-password behaviour row updated.
- `TC-01` — precondition registers a fresh account and logs out; step 2 quotes the password; expected result made observable ("Logout" in the account menu, heading "My Account").
- `TC-02` — steps quote "notregistered@example.com" and "WrongPassword123!" (no "any value"); expected result quotes "Warning: No match for E-Mail Address and/or Password.".
- `TC-03` — own precondition; step 3 is now Click the "Continue" button; expected result asks for a plain-language confirmation, not a raw key such as `text_success`; wording still Open question 2.
- `TC-04` — step 1 "Locate …" (not an action) merged into one step: Click the "Continue" button in the "New Customer" section; expected result is the "Register Account" heading.
- `TC-05` — password step quotes "WrongPassword123!"; expected result quotes the confirmed message.
- `TC-06` — email step quotes "notregistered@example.com" (was "any registered email address"); expected result quotes the confirmed message.
- `TC-07` — own precondition; "(e.g. `WrongPassword123!`)" replaced by the exact value; expected message stated, with a note that it is not yet recorded for this variant.
- `TC-08` — step 2 quotes "notregistered@example.com"; step 3 is Click the "Continue" button; expected result quotes "Warning: The E-Mail Address was not found in our records!"; precondition simplified to the Login page.
- `TC-09` — own precondition; step 2 quotes "WrongPassword123!".
- Traceability — "needs verification" notes updated to the confirmed state; `inferred` cases named.
- Open questions 1-5 — added dated "*Live site 2026-12-09:*" notes; 3, 4 and 5 marked resolved, 1 partly (`TC-07` wording), 2 still open.
- `TC-`/`AC-` ids in prose backticked.
- Summaries of all nine cases (index, heading, Summary field) reworded to start with a verb (skill rule); meaning unchanged.
- `TC-02`, `TC-06`, `TC-08` — the fixed `notregistered@example.com` replaced by a freshly generated `notregistered.<random>@example.com` in the steps and Test data, so repeated runs do not run into the lockout after five failed logins noted above. (`TC-05` leaves the email empty, so it needed no change.)
- Test data — "Logout" row added for `TC-01`: the 2026-12-09 run confirmed a `route=account/logout` link after login; the label itself was not asserted.
- Open question 1 — the question itself now says "partly resolved", matching this revision's earlier bullet.
