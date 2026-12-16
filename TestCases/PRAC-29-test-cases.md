# PRAC-29 — Log In and Recover a Forgotten Password

| | |
|---|---|
| Story | [PRAC-29](https://your-domain.atlassian.net/browse/PRAC-29) — Log In and Recover a Forgotten Password |
| Status | To Do |
| Priority | High |
| Feature | Account Login |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 21 (14 from AC, 7 `inferred`) — `TC-10` to `TC-21` added 2026-12-16, see the revision at the end |

> As a returning customer,
> I want to log in with my email and password, or recover a forgotten password,
> So that I can access my account and order history.

## Test data

"Confirm on the live store" uses one meaning throughout: **yes** = seen on the live store (the
date and source follow); **partly** = some of it seen, the rest needs a check; **needs a live
check** = not yet seen on the live store; **not needed** = the value is made up or derived, so
there is nothing on the store to confirm.

| Value | Used as | Confirm on the live store |
|---|---|---|
| fresh generated address of the form `qa.runner.prac29.<random>@example.com` | registered login email (`TC-01`, `TC-03`, `TC-07`, `TC-09`, `TC-10`, `TC-11`, `TC-12`, `TC-13`, `TC-15`, `TC-16`, `TC-17`) — each case registers its own account in its precondition, because the store locks an address for an hour after five failed logins | yes — pattern used in the 2026-12-09 run; Open question 5 resolved |
| `Qa!Runner2026x` | password of that freshly registered account (`TC-01`, `TC-03`, `TC-07`, `TC-09`, `TC-10`, `TC-11`, `TC-12`, `TC-13`, `TC-15`, `TC-16`, `TC-17`); also typed into the Password field in `TC-18` | yes — used in the 2026-12-09 run (the SpecFlow suite uses `QaSpecflow#2026` for the same purpose) |
| `QA` / `Runner` | First Name / Last Name used to register that account | yes — used in the 2026-12-09 run |
| fresh generated address of the form `notregistered.<random>@example.com` | an email address with no matching account (`TC-02`, `TC-06`, `TC-08`, `TC-19`) — generated per run so that repeated runs do not hit the lockout after five failed logins on one address | not needed — any address never registered on the store |
| `WrongPassword123!` | a password that does not match any account (`TC-02`, `TC-05`, `TC-07`, `TC-09`, `TC-10`, `TC-11`, `TC-14`, `TC-19`) | not needed — any value that is not the account password |
| `qa!runner2026X` | the account password `Qa!Runner2026x` with three letters' case flipped — `Q`→`q`, `R`→`r`, final `x`→`X`; every other character unchanged (`TC-15`) | not needed — derived from the password above |
| the registered address in upper case, e.g. `QA.RUNNER.PRAC29.<RANDOM>@EXAMPLE.COM` | email case variant (`TC-16`) | not needed (derived) — the login outcome **needs a live check**, Open question 7 |
| the registered address with one space before and one after it, e.g. `" qa.runner.prac29.<random>@example.com "` | email whitespace variant (`TC-17`) | not needed (derived) — the login outcome **needs a live check**, Open question 7 |
| `"><script>alert(1)</script>@example.com` | script-injection attempt in the "E-Mail Address" field (`TC-14`) — type it exactly as shown between the backticks | **needs a live check** — whether the browser lets the form submit this value, see Open question 10 |
| `qa.runner.prac29@` | malformed email for the forgotten-password form (`TC-21`) | **needs a live check** — response is Open question 9 |
| "Warning: No match for E-Mail Address and/or Password." | login-failure message for an unregistered email, an empty email or an empty password (`TC-02`, `TC-05`, `TC-06`); for a registered email see the next row; a possible response in `TC-14` (Open question 10) | yes — confirmed on the redesigned store 2026-12-09 for `TC-02`, `TC-05`, `TC-06`, see Open questions 1 and 3 |
| the same "Warning: No match for E-Mail Address and/or Password." for a registered email with a wrong password, including a wrong-case password | expected message in `TC-07`, `TC-15` | **needs a live check** — not yet recorded for a registered email, see Open question 1 |
| message shown on a login after five failed attempts on one address | lockout response (`TC-11`) | **needs a live check** — wording not recorded, see Open question 6 |
| "Warning: The E-Mail Address was not found in our records!" | forgotten-password response for an unregistered email (`TC-08`) | yes — confirmed 2026-12-09, see Open question 4 |
| forgotten-password behaviour | `AC-03` flow (`TC-03`) | partly — an accepted request returns to the Login page with a success alert; its text is the raw key `text_success` (PRAC-110); intended wording still open, see Open question 2 |
| "Logout" | account-menu entry showing the customer is signed in (`TC-01`, `TC-12`) | partly — the 2026-12-09 run found a link to `route=account/logout` in the account column after login (`TestRuns/PRAC-29/20261209-revised/report.md`); its label "Logout" was not asserted |
| "My Account" | account page heading after a successful login (`TC-01`, `TC-10`, `TC-16`, `TC-17`); the page `TC-13` starts from (and must not show after step 3), and the page `TC-12` reaches at step 3 | yes — confirmed 2026-12-09 |
| "Returning Customer" | Login-page section holding the "E-Mail Address" and "Password" fields (`TC-13`) | yes — seen 2026-12-09, see Revision 2026-12-09 |
| "Register Account" | registration page heading (`TC-04`) | yes — confirmed 2026-12-09 |
| "Continue" button in the "New Customer" section | `AC-04` control (`TC-04`) | yes — label confirmed on the redesigned store 2026-12-09 |
| "Order History" link on the "My Account" page, and the "Order History" page heading | `AC-01` order-history access (`TC-12`) | **needs a live check** — neither label is recorded in the repo |
| `index.php?route=account/logout` and `index.php?route=account/account` | logout and account-page routes, opened after the store URL (`TC-13`) | partly — the logout route was confirmed in the 2026-12-09 run; the redirect of the account route when signed out **needs a live check** |
| masked "Password" field | password-type input (`TC-18`) | **needs a live check** |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Log in with a valid registered email and password | P1 |
| TC-02 | Show an error and keep the customer signed out on a login with an unregistered email address | P1 |
| TC-03 | Start the reset flow with a forgotten-password request for a registered email | P1 |
| TC-04 | Open the registration page with "Continue" in the New Customer section | P1 |
| TC-12 | Keep the customer signed in on Order History after a page refresh | P1 |
| TC-05 | Block a login attempt with an empty email field | P2 |
| TC-06 | Block a login attempt with an empty password field | P2 |
| TC-07 | Show an error on a login with a registered email and an incorrect password | P2 |
| TC-08 | Request a forgotten password for an unregistered email | P2 |
| TC-09 | Retain the entered email address after a failed login attempt | P2 |
| TC-10 | Log in with the correct password after four failed attempts | P2 |
| TC-11 | Refuse the correct password after five failed attempts | P2 |
| TC-13 | Show the Login page for the account page after logout and the browser Back button | P2 |
| TC-14 | Reject a script entered in the email field without running it | P2 |
| TC-15 | Refuse the correct password typed in a different letter case | P2 |
| TC-18 | Mask the characters typed in the Password field | P2 |
| TC-19 | Empty the Password field after a failed login attempt | P2 |
| TC-16 | Log in with the registered email typed in upper case | P3 |
| TC-17 | Log in with spaces around the registered email | P3 |
| TC-20 | Refuse a forgotten-password request with an empty email field | P3 |
| TC-21 | Refuse a forgotten-password request with a malformed email | P3 |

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

### TC-10 — Log in with the correct password after four failed attempts

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Account Login |
| **Summary** | Log in with the correct password after four failed attempts |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page; no failed login has been made with that address |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Replace the text in the "Password" field with "WrongPassword123!" (clear the field, then type)
3. Click the "Login" button
4. Repeat steps 2 and 3 three more times (four failed logins in total); leave the "E-Mail Address" field as it is — it keeps the address after a failed login (`TC-09`)
5. Replace the text in the "E-Mail Address" field with the address registered in the precondition (clear the field, then type)
6. Replace the text in the "Password" field with "Qa!Runner2026x" (clear the field, then type)
7. Click the "Login" button

**Expected Result:**

After step 7 the customer is signed in and the account page opens with the heading "My Account" — four failed attempts stay below the five-attempt lockout (Open question 6).

---

### TC-11 — Refuse the correct password after five failed attempts

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Account Login |
| **Summary** | Refuse the correct password after five failed attempts |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page; no failed login has been made with that address |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Replace the text in the "Password" field with "WrongPassword123!" (clear the field, then type)
3. Click the "Login" button
4. Repeat steps 2 and 3 four more times (five failed logins in total); leave the "E-Mail Address" field as it is — it keeps the address after a failed login (`TC-09`)
5. Replace the text in the "E-Mail Address" field with the address registered in the precondition (clear the field, then type)
6. Replace the text in the "Password" field with "Qa!Runner2026x" (clear the field, then type)
7. Click the "Login" button

**Expected Result:**

1. After step 7 the customer is not signed in and remains on the Login page (the store locks an address for an hour after five failed logins)
2. Pending Open question 6 - record: the exact message shown after step 7, and whether it says the account is locked

---

### TC-12 — Keep the customer signed in on Order History after a page refresh

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Account Login |
| **Summary** | Keep the customer signed in on Order History after a page refresh |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "Qa!Runner2026x" in the "Password" field
3. Click the "Login" button
4. Click the "Order History" link on the "My Account" page
5. Refresh the page in the browser

**Expected Result:**

1. After step 4 the page opens with the heading "Order History" (label needs a live check)
2. After step 5 the heading "Order History" is still shown and the account menu still shows "Logout" — the customer is still signed in

---

### TC-13 — Show the Login page for the account page after logout and the browser Back button

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Account Login |
| **Summary** | Show the Login page for the account page after logout and the browser Back button |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer logged out, logged in again with that address and "Qa!Runner2026x", and is on the "My Account" page |

**Steps:**

1. Open `index.php?route=account/logout` (the store URL followed by this route)
2. Press the browser Back button
3. Open `index.php?route=account/account` (the store URL followed by this route)

**Expected Result:**

After step 3 the Login page is shown with the "Returning Customer" section and its "E-Mail Address" and "Password" fields; the "My Account" page is not shown. Nothing is checked after step 2: Back only puts a signed-in page back in the browser history before step 3 asks for the account page.

---

### TC-14 — Reject a script entered in the email field without running it

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Account Login |
| **Summary** | Reject a script entered in the email field without running it |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Enter `"><script>alert(1)</script>@example.com` in the "E-Mail Address" field, typed exactly as shown between the backticks
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button

**Expected Result:**

1. No browser alert dialog opens during or after step 3
2. The customer is not signed in and remains on the Login page
3. Pending Open question 10 - record: whether the browser's own field validation blocks the submit (and its message), or the form submits and the page shows a message (its exact wording, e.g. "Warning: No match for E-Mail Address and/or Password."), and whether any part of the entered text is shown on the page

---

### TC-15 — Refuse the correct password typed in a different letter case

| | |
|---|---|
| **ID** | TC-15 |
| **Feature** | Account Login |
| **Summary** | Refuse the correct password typed in a different letter case |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "qa!runner2026X" in the "Password" field
3. Click the "Login" button

**Expected Result:**

The customer is not signed in and the message "Warning: No match for E-Mail Address and/or Password." is shown — the wording for a registered email is not yet recorded, see Open question 1.

---

### TC-16 — Log in with the registered email typed in upper case

| | |
|---|---|
| **ID** | TC-16 |
| **Feature** | Account Login |
| **Summary** | Log in with the registered email typed in upper case |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter the address registered in the precondition, typed entirely in upper case (for example "QA.RUNNER.PRAC29.<RANDOM>@EXAMPLE.COM"), in the "E-Mail Address" field
2. Enter "Qa!Runner2026x" in the "Password" field
3. Click the "Login" button

**Expected Result:**

Pending Open question 7 - record: whether the customer is signed in (heading "My Account") or refused, and the exact message shown.

---

### TC-17 — Log in with spaces around the registered email

| | |
|---|---|
| **ID** | TC-17 |
| **Feature** | Account Login |
| **Summary** | Log in with spaces around the registered email |
| **Preconditions** | An account was registered on the Register Account page with First Name "QA", Last Name "Runner", a freshly generated address of the form "qa.runner.prac29.<random>@example.com" and Password "Qa!Runner2026x"; the customer then logged out and is on the Login page |

**Steps:**

1. Enter one space, then the address registered in the precondition, then one space in the "E-Mail Address" field
2. Enter "Qa!Runner2026x" in the "Password" field
3. Click the "Login" button

**Expected Result:**

Pending Open question 7 - record: whether the customer is signed in (heading "My Account") or refused, and the exact message shown.

---

### TC-18 — Mask the characters typed in the Password field

| | |
|---|---|
| **ID** | TC-18 |
| **Feature** | Account Login |
| **Summary** | Mask the characters typed in the Password field |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Enter "Qa!Runner2026x" in the "Password" field

**Expected Result:**

The "Password" field shows mask characters, not the text "Qa!Runner2026x" (the field is a password-type input).

---

### TC-19 — Empty the Password field after a failed login attempt

| | |
|---|---|
| **ID** | TC-19 |
| **Feature** | Account Login |
| **Summary** | Empty the Password field after a failed login attempt |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Enter a freshly generated address of the form "notregistered.<random>@example.com" in the "E-Mail Address" field
2. Enter "WrongPassword123!" in the "Password" field
3. Click the "Login" button
4. Look at the "Password" field after the error is shown

**Expected Result:**

The "Password" field is empty.

---

### TC-20 — Refuse a forgotten-password request with an empty email field

| | |
|---|---|
| **ID** | TC-20 |
| **Feature** | Account Login |
| **Summary** | Refuse a forgotten-password request with an empty email field |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Click the "Forgotten Password" link
2. Leave the "E-Mail Address" field empty
3. Click the "Continue" button

**Expected Result:**

1. No success alert is shown
2. Pending Open question 9 - record: the error shown, its exact wording, and whether it is the page's warning or the browser's own field message

---

### TC-21 — Refuse a forgotten-password request with a malformed email

| | |
|---|---|
| **ID** | TC-21 |
| **Feature** | Account Login |
| **Summary** | Refuse a forgotten-password request with a malformed email |
| **Preconditions** | The customer is on the Login page |

**Steps:**

1. Click the "Forgotten Password" link
2. Enter "qa.runner.prac29@" in the "E-Mail Address" field
3. Click the "Continue" button

**Expected Result:**

1. No success alert is shown
2. Pending Open question 9 - record: the error shown, its exact wording, and whether it is the page's warning or the browser's own field message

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
TC-10 -> AC-02 - boundary (just below the five-attempt lockout), P2  (Open question 6)
TC-11 -> AC-02 - boundary (at the five-attempt lockout), P2  (message pending - Open question 6)
TC-12 -> AC-01 - state ("access my account and order history", survives a refresh), P1
TC-13 -> inferred (no AC) - security / state, P2
TC-14 -> inferred (no AC) - security (script injection), P2  (response pending - Open question 10)
TC-15 -> AC-02 - data (password case sensitivity), P2  (wording - Open question 1)
TC-16 -> AC-01 - data (email case), P3  (pending - Open question 7)
TC-17 -> AC-01 - data (leading/trailing whitespace), P3  (pending - Open question 7)
TC-18 -> inferred (no AC) - security (masked input), P2
TC-19 -> inferred (no AC) - security / state, P2
TC-20 -> AC-03 - negative (empty email), P3  (pending - Open question 9)
TC-21 -> AC-03 - negative (malformed email), P3  (pending - Open question 9)
```

Every acceptance criterion is covered by at least one P1 case. The `inferred` cases
(`TC-05`, `TC-06`, `TC-09`, `TC-13`, `TC-14`, `TC-18`, `TC-19`) are not required by the story — raise them with the team, since they
may be gaps in the acceptance criteria themselves rather than extra tests.

Manual-only: whether the `AC-03` reset e-mail actually arrives cannot be checked by these cases
(no inbox for `@example.com` addresses) — see Open question 8.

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
6. **Is the lockout after five failed logins intended, and what should it say?** The store locks an
   address for an hour after five failed logins (noted in the test data and
   `SpecFlowSeleniumTests/StepDefinitions/loginSteps.cs`), but no AC mentions a lockout, its
   threshold, its duration or its message. `TC-10` (four failures, then success) and `TC-11`
   (five failures, then refused) check the threshold; the message for `TC-11` is not recorded.
   Confirm that 5 attempts / 1 hour is the intended rule and give the message the customer should see.
7. **How should login treat the email's letter case and surrounding spaces?** `AC-01` says the
   customer logs in "with my email" but not whether `QA.RUNNER...@EXAMPLE.COM` or the address
   with a leading/trailing space counts as the same email. `TC-16` and `TC-17` record the
   behaviour until the team decides whether such a login should succeed.
8. **Is a manual-only check accepted for the `AC-03` reset e-mail being sent?** The test accounts
   use `@example.com`, which has no inbox, so no case can confirm a reset e-mail arrives
   (Open question 2 notes it was not verified). Decide whether a manual check with a real test
   mailbox is required, or whether the on-screen confirmation (`TC-03`) is enough.
9. **What should the forgotten-password form show for an empty or malformed email?** `AC-03` only
   covers a registered email; `TC-08` records the response for an unregistered one. For an empty
   email (`TC-20`) and `qa.runner.prac29@` (`TC-21`) the expected error and its wording are not
   specified — the page's "Warning: The E-Mail Address was not found in our records!", a format
   message, or the browser's own field validation.
10. **What should the Login form do with a script in the email field?** `TC-14` enters
   `"><script>alert(1)</script>@example.com`. No AC covers it, and it is not recorded whether the
   browser's own email validation blocks the submit or the form submits and the page shows
   "Warning: No match for E-Mail Address and/or Password.". Confirm which response is expected (and
   whether either is acceptable); `TC-14` asserts only that no alert opens and the customer stays
   signed out until then.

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

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. No site behaviour was re-checked and
no existing case was changed or renumbered. Values not yet confirmed in the repo are marked
"needs a live check" in the Test data table.

**Cases added**

- `TC-10` — Log in with the correct password after four failed attempts (`AC-02` boundary, P2).
- `TC-11` — Refuse the correct password after five failed attempts (`AC-02` boundary, P2); message pending Open question 6.
- `TC-12` — Keep the customer signed in on Order History after a page refresh (`AC-01` state, P1).
- `TC-13` — Show the Login page for the account page after logout and the browser Back button (`inferred` security, P2).
- `TC-14` — Reject a script entered in the email field without running it (`inferred` security, P2).
- `TC-15` — Refuse the correct password typed in a different letter case (`AC-02` data, P2).
- `TC-16` — Log in with the registered email typed in upper case (`AC-01` data, P3); pending Open question 7.
- `TC-17` — Log in with spaces around the registered email (`AC-01` data, P3); pending Open question 7.
- `TC-18` — Mask the characters typed in the Password field (`inferred` security, P2).
- `TC-19` — Empty the Password field after a failed login attempt (`inferred` security, P2).
- `TC-20` — Refuse a forgotten-password request with an empty email field (`AC-03` negative, P3); pending Open question 9.
- `TC-21` — Refuse a forgotten-password request with a malformed email (`AC-03` negative, P3); pending Open question 9.

The audit's lockout case, its masked/emptied password case and its empty/malformed
forgotten-password case were each split in two to keep one check per case.

**New open questions:** 6 (five-attempt / one-hour lockout and its message), 7 (email case and
surrounding spaces on login), 8 (manual-only check for the `AC-03` reset e-mail), 9 (error for an
empty or malformed email on the forgotten-password form).

**Skipped:** none — no proposed case duplicated an existing one. A reset e-mail delivery case was
not written because it cannot be specified without an inbox; it is raised as Open question 8.

- Review fixes (test-case-reviewer, 2026-12-16; no site behaviour re-checked, no id renumbered): header count reworded to "14 from AC, 7 `inferred`"; Test data — one meaning for "Confirm on the live store" (legend added; "yes" now only means seen live, unconfirmed rows read "**needs a live check**", made-up or derived values "not needed"), `qa!runner2026X` described exactly (only `Q`, `R` and the final `x` flipped), "Used as" lists brought up to date ("Warning: No match…" split so `TC-07`/`TC-15` sit with the unrecorded registered-email row, "My Account" adds `TC-10`, `TC-12`, `TC-13`, `TC-16`, `TC-17`, "Logout" adds `TC-12`), "Returning Customer" row added; Index reordered P1, P2, P3; `TC-10`/`TC-11` steps 2, 4, 5, 6 now replace the field text and repeat only the password steps, since the email field keeps the address after a failure (`TC-09`); `TC-13` uses `index.php?route=…` like the Test data and says nothing is checked after Back; `TC-14` value quoted in backticks without the `\` escape, the vague "no broken layout" result dropped and the response after submit made Pending new Open question 10. Re-review fixes (2026-12-16): the "My Account" test-data row now says `TC-13` starts on that page (its precondition) and `TC-12` reaches it at step 3, as their steps show; the masked "Password" field row lists only `TC-18` (`TC-19` checks that the field is emptied, not masked). No case added, removed or renumbered.

**Not yet done:** `TC-10` to `TC-21` are not automated in `SpecFlowSeleniumTests/Features/` and not
published to Jira as sub-tasks.
