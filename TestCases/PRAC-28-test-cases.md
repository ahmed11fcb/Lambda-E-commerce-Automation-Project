# PRAC-28 — Register a New Customer Account

| | |
|---|---|
| Story | [PRAC-28](https://your-domain.atlassian.net/browse/PRAC-28) — Register a New Customer Account |
| Status | To Do |
| Priority | Medium |
| Feature | Account Registration |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 37 (4 from AC, 33 added: 2 more for `AC-04`, 6 required-field cases implied by `AC-01`, 9 `inferred` up to 2026-12-14; then 15 from the 2026-12-16 coverage audit: 6 more for `AC-01`, 1 more for `AC-03`, 8 `inferred`; then 1 `inferred` (`TC-37`) split from `TC-26` in the 2026-12-16 review fixes) — none of this story's cases is published to Jira yet (checked 2026-12-14); `TC-22` to `TC-37` are not automated either |

> As a new visitor, I want to create a customer account, So that I can check out faster and
> track my orders on future visits.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `John` | First Name (valid) | yes — confirmed: an account was created with it on 2026-12-09 (`TestRuns/PRAC-28/20261209-revised/probe2/` P-03, which then got the duplicate-e-mail message) |
| `Smith` | Last Name (valid) | yes — confirmed: an account was created with it on 2026-12-09 (`TestRuns/PRAC-28/20261209-revised/probe2/` P-03, which then got the duplicate-e-mail message) |
| `testuser+<timestamp>@example.com` | unique placeholder e-mail pattern — real automation must generate a fresh e-mail per run, this exact string cannot be reused | not yet — placeholder pattern only; the 2026-12-09 probes registered with `qa.runner.prac28.<random>@example.com` instead |
| `+12025550123` | Telephone with a country code (valid, for `AC-01`; the value under test in `TC-36`) | not yet — the live form had no Telephone field on 2026-12-09 (PRAC-108); confirm the accepted format once it is added |
| `07911123456` | Telephone **without** a country code, to trigger `AC-03` | not yet — no Telephone field on the live form on 2026-12-09 (PRAC-108) |
| `SecurePass123!` | Password / Password Confirm (assumed valid) | Password: yes — confirmed: accepted on 2026-12-09 (length rule 6-40 characters). Password Confirm: not yet — no field on the live form (PRAC-109) |
| `DifferentPass456!` | Password Confirm that does not match `SecurePass123!`, for `TC-11` | not yet — no Password Confirm field on the live form on 2026-12-09 (PRAC-109) |
| `a` | single-character password, for the `TC-15` boundary case | yes — confirmed: rejected on 2026-12-09, minimum is 6 characters, see Open question 2 |
| `Pass1` | 5-character password (one below the minimum), for `TC-17` | not yet — this exact value not yet run; the rule (6-40 characters) was confirmed 2026-12-09 |
| `Pass12` | 6-character password (the minimum), for `TC-18` | not yet — this exact value not yet run; the rule was confirmed 2026-12-09 |
| `Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!` | 40-character password (`Aa1!` ten times, the maximum), for `TC-19` | not yet — this exact value not yet run; the rule was confirmed 2026-12-09 |
| `Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!A` | 41-character password (one above the maximum), for `TC-20` | not yet — this exact value not yet run; the rule was confirmed 2026-12-09 |
| `AbcdefghijAbcdefghijAbcdefghijAbc` | 33-character First Name (one above the maximum), for `TC-21` | not yet — this exact value not yet run; the rule (1-32 characters) was confirmed 2026-12-09 |
| `testuser.example.com` | malformed e-mail (missing `@`), for `TC-12` | yes — confirmed: blocked on 2026-12-09 by the browser's native e-mail validation, see Open question 5 |
| "I have read and agree to the Privacy Policy" | Privacy Policy toggle label (agree = switch on) | yes — confirmed on the live registration form on 2026-12-09; the control is a toggle switch, off by default |
| "Enter valid phone number with country code!" | `AC-03` validation message (`TC-03`; must not appear in `TC-36`) | not yet — the live form had no Telephone field on 2026-12-09 (PRAC-108), so this message cannot be shown; the earlier "confirmed on the live form" no longer holds |
| "Please include an '@' in the email address. 'testuser.example.com' is missing an '@'." | `TC-12` browser message (Chrome's native e-mail validation; other browsers word it differently) | yes — confirmed in Chrome on 2026-12-09, see Open question 5 |
| "Your Account Has Been Created!" | account success page heading after `AC-01` / `TC-01`; one of the outcomes recorded by `TC-23` and `TC-34`; the page `TC-27` and `TC-37` start from | yes — confirmed on the live store on 2026-12-09, see Open question 3 |
| "Warning: You must agree to the Privacy Policy!" | `TC-02` message | yes — confirmed on the live registration form on 2026-12-09 (shown as a short-lived alert) |
| "First Name must be between 1 and 32 characters!" | `TC-05` / `TC-21` message; must not appear in `TC-28`, `TC-31`, `TC-33`; one of the outcomes recorded by `TC-24` | yes — confirmed on the live registration form on 2026-12-09 |
| "Last Name must be between 1 and 32 characters!" | `TC-06` / `TC-30` message; must not appear in `TC-29`, `TC-32`; one of the outcomes recorded by `TC-25` | yes — confirmed on the live registration form on 2026-12-09 (for an empty Last Name, `TC-06`) |
| "E-Mail Address does not appear to be valid!" | `TC-07` message (empty E-Mail); a possible outcome recorded by `TC-35` | yes — confirmed on the live registration form on 2026-12-09 |
| "Password must be between 6 and 40 characters!" | `TC-09` / `TC-15` / `TC-17` / `TC-20` message; must not appear in `TC-18`, `TC-19` | yes — confirmed on the live registration form on 2026-12-09 |
| "Warning: E-Mail Address is already registered!" | `TC-13` message; one of the outcomes recorded by `TC-23` | yes — confirmed on the live registration form on 2026-12-09 (shown as a short-lived alert) |
| `qa.reg.<random>@example.com` | unique e-mail pattern for `TC-22`, `TC-23`, `TC-27`, `TC-34` and `TC-37` (`<random>` is generated per run) | not yet — needs a live check; the 2026-12-09 probes used the similar `qa.runner.prac28.<random>@example.com` |
| `QA.REG.<RANDOM>@EXAMPLE.COM` | the `TC-23` precondition address written in upper case | not yet — needs a live check (behaviour is Open question 9) |
| "My Account" | `TC-22` signed-in check: account page heading after login | yes — the "My Account" heading after login is recorded in `TestCases/PRAC-29-test-cases.md` `TC-01`; whether it is the agreed proof of "signed in" is Open question 14 |
| `"   "` (three spaces) | whitespace-only First Name (`TC-24`) / Last Name (`TC-25`) | not yet — needs a live check (behaviour is Open question 10) |
| `<script>alert(1)</script>` | 25-character Last Name with a script tag, for `TC-26` and `TC-37` | not yet — needs a live check (whether the store accepts it is Open question 15) |
| `<b>Jo</b>` | 9-character First Name with an HTML tag, for `TC-27` | not yet — needs a live check (whether the store accepts it is Open question 15) |
| "Continue" button on the account success page, and the "Edit your account information" link on the "My Account" page | how `TC-27` and `TC-37` reach the account edit page and its "First Name" / "Last Name" fields | not yet — needs a live check: neither label is recorded in the repo (Open question 15) |
| `AbcdefghijAbcdefghijAbcdefghijAb` | 32-character name (the maximum), for `TC-28` (First Name) and `TC-29` (Last Name) | not yet — needs a live check; the rule (1-32 characters) was confirmed 2026-12-09 |
| `AbcdefghijAbcdefghijAbcdefghijAbc` | 33-character Last Name (one above the maximum), for `TC-30` | not yet — needs a live check; the rule was confirmed 2026-12-09 |
| `José` | non-ASCII First Name, for `TC-31` | not yet — needs a live check |
| `Ünal-Zoë` | non-ASCII Last Name with a hyphen, for `TC-32` | not yet — needs a live check |
| `éééééééééééééééééééééééééééééééé` | First Name of 32 `é` characters (U+00E9; 64 bytes in UTF-8), for `TC-33` | not yet — needs a live check |
| `"  qa.reg.<random>@example.com  "` | e-mail with two spaces before and after, for `TC-34` | not yet — needs a live check (behaviour is Open question 11) |
| `qa.reg.<random>@example` | e-mail without a top-level domain, for `TC-35` | not yet — needs a live check (behaviour is Open question 12) |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Create an account with all required fields filled in and the Privacy Policy accepted | P1 |
| TC-02 | Block registration when the Privacy Policy is not accepted | P1 |
| TC-03 | Show the country-code message for a telephone number without a country code | P1 |
| TC-04 | Create an account without a newsletter subscription by choosing "No" | P1 |
| TC-22 | Log in with the e-mail and password of a newly registered account (not in Jira yet) | P1 |
| TC-05 | Block registration when First Name is empty | P2 |
| TC-06 | Block registration when Last Name is empty | P2 |
| TC-07 | Block registration when E-Mail is empty | P2 |
| TC-08 | Block registration when Telephone is empty | P2 |
| TC-09 | Block registration when Password is empty | P2 |
| TC-10 | Block registration when Password Confirm is empty | P2 |
| TC-11 | Block registration when Password and Password Confirm do not match | P2 |
| TC-12 | Block registration for an e-mail address without "@" | P2 |
| TC-13 | Block registration with an e-mail address that is already registered | P2 |
| TC-14 | Create an account with a newsletter subscription by choosing "Yes" | P2 |
| TC-23 | Register with an already registered e-mail address written in upper case (not in Jira yet) | P2 |
| TC-24 | Submit registration with a First Name of three spaces (not in Jira yet) | P2 |
| TC-25 | Submit registration with a Last Name of three spaces (not in Jira yet) | P2 |
| TC-26 | Register with a script-tag Last Name without running the script (not in Jira yet) | P2 |
| TC-27 | Show a First Name containing an HTML tag as plain text (not in Jira yet) | P2 |
| TC-36 | Accept a telephone number with a country code without the country-code message (not in Jira yet) | P2 |
| TC-37 | Show a Last Name containing a script tag as plain text (not in Jira yet) | P2 |
| TC-15 | Reject a one-character password | P3 |
| TC-16 | Check the newsletter control's default state on page load | P3 |
| TC-17 | Reject a 5-character password, one below the minimum (not in Jira yet) | P3 |
| TC-18 | Accept a 6-character password, the minimum (not in Jira yet) | P3 |
| TC-19 | Accept a 40-character password, the maximum (not in Jira yet) | P3 |
| TC-20 | Reject a 41-character password, one above the maximum (not in Jira yet) | P3 |
| TC-21 | Reject a 33-character First Name, one above the maximum (not in Jira yet) | P3 |
| TC-28 | Accept a 32-character First Name, the maximum (not in Jira yet) | P3 |
| TC-29 | Accept a 32-character Last Name, the maximum (not in Jira yet) | P3 |
| TC-30 | Reject a 33-character Last Name, one above the maximum (not in Jira yet) | P3 |
| TC-31 | Accept a non-ASCII First Name "José" (not in Jira yet) | P3 |
| TC-32 | Accept a non-ASCII Last Name "Ünal-Zoë" (not in Jira yet) | P3 |
| TC-33 | Accept a First Name of 32 "é" characters (not in Jira yet) | P3 |
| TC-34 | Submit registration with spaces around the e-mail address (not in Jira yet) | P3 |
| TC-35 | Submit registration with an e-mail address without a top-level domain (not in Jira yet) | P3 |

---

## Test cases

### TC-01 — Create an account with all required fields filled in and the Privacy Policy accepted

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Account Registration |
| **Summary** | Create an account with all required fields filled in and the Privacy Policy accepted |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

1. The account is created
2. The visitor is signed in and taken to the account success page, which shows "Your Account Has Been Created!"

---

### TC-02 — Block registration when the Privacy Policy is not accepted

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Account Registration |
| **Summary** | Block registration when the Privacy Policy is not accepted |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Leave the "I have read and agree to the Privacy Policy" toggle switched off
8. Click the "Continue" button

**Expected Result:**

1. Registration is blocked
2. The visitor is prompted to accept the Privacy Policy with the message "Warning: You must agree to the Privacy Policy!"

---

### TC-03 — Show the country-code message for a telephone number without a country code

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Account Registration |
| **Summary** | Show the country-code message for a telephone number without a country code |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "07911123456" (no country code) in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

The system shows the validation message "Enter valid phone number with country code!"

---

### TC-04 — Create an account without a newsletter subscription by choosing "No"

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Account Registration |
| **Summary** | Create an account without a newsletter subscription by choosing "No" |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Select "No" for the newsletter subscription radio
8. Switch on the "I have read and agree to the Privacy Policy" toggle
9. Click the "Continue" button

**Expected Result:**

**Blocked — Open question 1.** The story describes a Yes/No radio, but on 2026-12-09 the live
form has a single "Subscribe" toggle that is off by default, so step 7 (Select "No") cannot be
done as written until the team decides how `AC-04` maps to that toggle. Once decided:

1. The account is created
2. The account has no newsletter subscription — see Open question 1 on the radio's default state and Open question 6 on how to confirm the subscription state

---

### TC-05 — Block registration when First Name is empty

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Account Registration |
| **Summary** | Block registration when First Name is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Leave First Name empty
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and First Name is flagged as required with the message "First Name must be between 1 and 32 characters!"

---

### TC-06 — Block registration when Last Name is empty

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Account Registration |
| **Summary** | Block registration when Last Name is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Leave Last Name empty
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Last Name is flagged as required with the message "Last Name must be between 1 and 32 characters!"

---

### TC-07 — Block registration when E-Mail is empty

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Account Registration |
| **Summary** | Block registration when E-Mail is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Leave E-Mail empty
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and E-Mail is flagged as required with the message "E-Mail Address does not appear to be valid!"

---

### TC-08 — Block registration when Telephone is empty

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Account Registration |
| **Summary** | Block registration when Telephone is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Leave Telephone empty
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Telephone is flagged as required — the message wording is not known yet, see Open question 7.

---

### TC-09 — Block registration when Password is empty

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Account Registration |
| **Summary** | Block registration when Password is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Leave Password empty
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Password is flagged as required with the message "Password must be between 6 and 40 characters!"

---

### TC-10 — Block registration when Password Confirm is empty

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Account Registration |
| **Summary** | Block registration when Password Confirm is empty |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Leave Password Confirm empty
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Password Confirm is flagged as required — the message wording is not known yet, see Open question 8.

---

### TC-11 — Block registration when Password and Password Confirm do not match

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Account Registration |
| **Summary** | Block registration when Password and Password Confirm do not match |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "DifferentPass456!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and the system indicates the password confirmation does not match the password — exact message wording unconfirmed, see Open question 4.

---

### TC-12 — Block registration for an e-mail address without "@"

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Account Registration |
| **Summary** | Block registration for an e-mail address without "@" |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter "testuser.example.com" (missing "@") in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and the E-Mail field is flagged as not valid by the browser's native e-mail validation (the wording comes from the browser, e.g. Chrome: "Please include an '@' in the email address.") — see Open question 5.

---

### TC-13 — Block registration with an e-mail address that is already registered

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Account Registration |
| **Summary** | Block registration with an e-mail address that is already registered |
| **Preconditions** | A customer account was registered for a freshly generated address of the form "testuser+<timestamp>@example.com" (through the Register Account page, with "John", "Smith" and "SecurePass123!"), the visitor then logged out, and is now on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter the same address registered in the precondition in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and the system shows the message "Warning: E-Mail Address is already registered!"

---

### TC-14 — Create an account with a newsletter subscription by choosing "Yes"

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Account Registration |
| **Summary** | Create an account with a newsletter subscription by choosing "Yes" |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Select "Yes" for the newsletter subscription radio
8. Switch on the "I have read and agree to the Privacy Policy" toggle
9. Click the "Continue" button

**Expected Result:**

**Blocked — Open question 1.** The story describes a Yes/No radio, but on 2026-12-09 the live
form has a single "Subscribe" toggle that is off by default, so step 7 (Select "Yes") cannot be
done as written until the team decides how `AC-04` maps to that toggle. Once decided:

1. The account is created
2. The account has a newsletter subscription — see Open question 6 on how to confirm the subscription state

---

### TC-15 — Reject a one-character password

| | |
|---|---|
| **ID** | TC-15 |
| **Feature** | Account Registration |
| **Summary** | Reject a one-character password |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "a" (one character) in Password
6. Enter "a" (one character) in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and the system shows the message "Password must be between 6 and 40 characters!" — see Open question 2.

---

### TC-16 — Check the newsletter control's default state on page load

| | |
|---|---|
| **ID** | TC-16 |
| **Feature** | Account Registration |
| **Summary** | Check the newsletter control's default state on page load |
| **Preconditions** | Visitor has just navigated to the Register Account page and has not touched the form |

**Steps:**

1. Look at the newsletter subscription control

**Expected Result:**

**Blocked — Open question 1.** The story describes a Yes/No radio, but on 2026-12-09 the live
form has a single "Subscribe" toggle that is off by default. Once the team decides how `AC-04`
maps to that toggle, the check is: on page load the newsletter control is in the default state
agreed in Open question 1 (for the toggle: switched on, or switched off).

---

### TC-17 — Reject a 5-character password, one below the minimum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-17 |
| **Feature** | Account Registration |
| **Summary** | Reject a 5-character password, one below the minimum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "Pass1" (5 characters) in Password
6. Enter "Pass1" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Password shows the message "Password must be between 6 and 40 characters!"

---

### TC-18 — Accept a 6-character password, the minimum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-18 |
| **Feature** | Account Registration |
| **Summary** | Accept a 6-character password, the minimum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "Pass12" (6 characters) in Password
6. Enter "Pass12" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for Password — the message "Password must be between 6 and 40 characters!" does not appear.

---

### TC-19 — Accept a 40-character password, the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-19 |
| **Feature** | Account Registration |
| **Summary** | Accept a 40-character password, the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!" (40 characters) in Password
6. Enter "Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for Password — the message "Password must be between 6 and 40 characters!" does not appear.

---

### TC-20 — Reject a 41-character password, one above the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-20 |
| **Feature** | Account Registration |
| **Summary** | Reject a 41-character password, one above the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!A" (41 characters) in Password
6. Enter "Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!A" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Password shows the message "Password must be between 6 and 40 characters!"

---

### TC-21 — Reject a 33-character First Name, one above the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-21 |
| **Feature** | Account Registration |
| **Summary** | Reject a 33-character First Name, one above the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "AbcdefghijAbcdefghijAbcdefghijAbc" (33 characters) in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and First Name shows the message "First Name must be between 1 and 32 characters!"

---

### TC-22 — Log in with the e-mail and password of a newly registered account

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-22 |
| **Feature** | Account Registration |
| **Summary** | Log in with the e-mail and password of a newly registered account |
| **Preconditions** | A customer account was registered on the Register Account page with "John", "Smith", a freshly generated address of the form "qa.reg.<random>@example.com", "+12025550123" and "SecurePass123!" in Password and Password Confirm; the visitor then logged out (`account/logout`) and is now on the Login page (`account/login`) |

**Steps:**

1. Enter the address registered in the precondition in the "E-Mail Address" field
2. Enter "SecurePass123!" in the "Password" field
3. Click the "Login" button

**Expected Result:**

After step 3 the account page opens with the heading "My Account". (Open question 14 asks whether this heading is the agreed proof of "signed in"; if the team picks another check, this case changes.)

---

### TC-23 — Register with an already registered e-mail address written in upper case

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-23 |
| **Feature** | Account Registration |
| **Summary** | Register with an already registered e-mail address written in upper case |
| **Preconditions** | A customer account was registered on the Register Account page for a freshly generated address of the form "qa.reg.<random>@example.com" (with "John", "Smith" and "SecurePass123!"), the visitor then logged out, and is now on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter the address registered in the precondition, written entirely in upper case (form "QA.REG.<RANDOM>@EXAMPLE.COM"), in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Pending Open question 9 - record: whether registration is blocked with "Warning: E-Mail Address is already registered!" (as in `TC-13`) or a second account is created and "Your Account Has Been Created!" is shown.

---

### TC-24 — Submit registration with a First Name of three spaces

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-24 |
| **Feature** | Account Registration |
| **Summary** | Submit registration with a First Name of three spaces |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "   " (three spaces) in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Pending Open question 10 - record: whether registration is blocked with "First Name must be between 1 and 32 characters!" (as for an empty First Name, `TC-05`) or the account is created with a blank-looking First Name.

---

### TC-25 — Submit registration with a Last Name of three spaces

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-25 |
| **Feature** | Account Registration |
| **Summary** | Submit registration with a Last Name of three spaces |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "   " (three spaces) in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Pending Open question 10 - record: whether registration is blocked with "Last Name must be between 1 and 32 characters!" (as for an empty Last Name, `TC-06`) or the account is created with a blank-looking Last Name.

---

### TC-26 — Register with a script-tag Last Name without running the script

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-26 |
| **Feature** | Account Registration |
| **Summary** | Register with a script-tag Last Name without running the script |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter `"<script>alert(1)</script>"` (25 characters) in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

After step 8 no JavaScript alert dialog appears. (Whether the store accepts this Last Name is Open question 15; how it is displayed afterwards is `TC-37`.)

---

### TC-27 — Show a First Name containing an HTML tag as plain text

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-27 |
| **Feature** | Account Registration |
| **Summary** | Show a First Name containing an HTML tag as plain text |
| **Preconditions** | A customer account was just registered on the Register Account page with First Name `"<b>Jo</b>"` (9 characters), Last Name "Smith", a freshly generated address of the form "qa.reg.<random>@example.com", "+12025550123" in Telephone and "SecurePass123!" in Password and Password Confirm, and the visitor is on the account success page ("Your Account Has Been Created!") |

**Steps:**

1. Click the "Continue" button on the account success page (label needs a live check; it should open the "My Account" page)
2. Click the "Edit your account information" link on the "My Account" page (label needs a live check)

**Expected Result:**

**Pending Open question 15** (the precondition can only be met if the store accepts a First Name with an HTML tag; the two labels above need a live check). Once settled: after step 2 the "First Name" field on the account edit page contains the literal text `"<b>Jo</b>"`.

---

### TC-28 — Accept a 32-character First Name, the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-28 |
| **Feature** | Account Registration |
| **Summary** | Accept a 32-character First Name, the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "AbcdefghijAbcdefghijAbcdefghijAb" (32 characters) in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for First Name — the message "First Name must be between 1 and 32 characters!" does not appear.

---

### TC-29 — Accept a 32-character Last Name, the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-29 |
| **Feature** | Account Registration |
| **Summary** | Accept a 32-character Last Name, the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "AbcdefghijAbcdefghijAbcdefghijAb" (32 characters) in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for Last Name — the message "Last Name must be between 1 and 32 characters!" does not appear.

---

### TC-30 — Reject a 33-character Last Name, one above the maximum

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-30 |
| **Feature** | Account Registration |
| **Summary** | Reject a 33-character Last Name, one above the maximum |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "AbcdefghijAbcdefghijAbcdefghijAbc" (33 characters) in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Registration is blocked and Last Name shows the message "Last Name must be between 1 and 32 characters!"

---

### TC-31 — Accept a non-ASCII First Name "José"

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-31 |
| **Feature** | Account Registration |
| **Summary** | Accept a non-ASCII First Name "José" |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "José" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for First Name — the message "First Name must be between 1 and 32 characters!" does not appear.

---

### TC-32 — Accept a non-ASCII Last Name "Ünal-Zoë"

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-32 |
| **Feature** | Account Registration |
| **Summary** | Accept a non-ASCII Last Name "Ünal-Zoë" |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Ünal-Zoë" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for Last Name — the message "Last Name must be between 1 and 32 characters!" does not appear.

---

### TC-33 — Accept a First Name of 32 "é" characters

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-33 |
| **Feature** | Account Registration |
| **Summary** | Accept a First Name of 32 "é" characters |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "éééééééééééééééééééééééééééééééé" (32 characters, 64 bytes in UTF-8) in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

No field error is shown for First Name — the message "First Name must be between 1 and 32 characters!" does not appear (the limit is counted in characters, as the message says, not in bytes).

---

### TC-34 — Submit registration with spaces around the e-mail address

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-34 |
| **Feature** | Account Registration |
| **Summary** | Submit registration with spaces around the e-mail address |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "qa.reg.<random>@example.com" with two spaces before and two spaces after it ("  qa.reg.<random>@example.com  ") in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Pending Open question 11 - record: whether the account is created ("Your Account Has Been Created!") or registration is blocked, and the exact message shown. (Whether a created account stores the trimmed address is a separate case, to be added once Open question 11 is answered.)

---

### TC-35 — Submit registration with an e-mail address without a top-level domain

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-35 |
| **Feature** | Account Registration |
| **Summary** | Submit registration with an e-mail address without a top-level domain |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "qa.reg.<random>@example" (no top-level domain) in E-Mail
4. Enter "+12025550123" in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

Pending Open question 12 - record: whether the browser lets the form be sent, and then whether the store blocks registration (and with which message, e.g. "E-Mail Address does not appear to be valid!") or creates the account.

---

### TC-36 — Accept a telephone number with a country code without the country-code message

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-36 |
| **Feature** | Account Registration |
| **Summary** | Accept a telephone number with a country code without the country-code message |
| **Preconditions** | Visitor is on the Register Account page |

**Steps:**

1. Enter "John" in First Name
2. Enter "Smith" in Last Name
3. Enter a freshly generated address of the form "testuser+<timestamp>@example.com" in E-Mail
4. Enter "+12025550123" (with country code "+1") in Telephone
5. Enter "SecurePass123!" in Password
6. Enter "SecurePass123!" in Password Confirm
7. Switch on the "I have read and agree to the Privacy Policy" toggle
8. Click the "Continue" button

**Expected Result:**

The message "Enter valid phone number with country code!" does not appear — see Open question 13 on what counts as a valid country code. Blocked by PRAC-108 (no Telephone field on the live form), so step 4 cannot be done until the field is added.

---

### TC-37 — Show a Last Name containing a script tag as plain text

*Not in Jira yet.*

| | |
|---|---|
| **ID** | TC-37 |
| **Feature** | Account Registration |
| **Summary** | Show a Last Name containing a script tag as plain text |
| **Preconditions** | A customer account was just registered on the Register Account page with First Name "John", Last Name `"<script>alert(1)</script>"` (25 characters), a freshly generated address of the form "qa.reg.<random>@example.com", "+12025550123" in Telephone and "SecurePass123!" in Password and Password Confirm, and the visitor is on the account success page ("Your Account Has Been Created!") |

**Steps:**

1. Click the "Continue" button on the account success page (label needs a live check; it should open the "My Account" page)
2. Click the "Edit your account information" link on the "My Account" page (label needs a live check)

**Expected Result:**

**Pending Open question 15** (the precondition can only be met if the store accepts a Last Name with a script tag; the two labels above need a live check). Once settled: after step 2 the "Last Name" field on the account edit page contains the literal text `"<script>alert(1)</script>"`.

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - negative, P1
TC-03 -> AC-03 - negative, P1
TC-04 -> AC-04 - data, P1        (blocked - see Open question 1 and 6)
TC-05 -> AC-01 (implied required field) - negative, P2
TC-06 -> AC-01 (implied required field) - negative, P2
TC-07 -> AC-01 (implied required field) - negative, P2
TC-08 -> AC-01 (implied required field) - negative, P2  (message - see Open question 7)
TC-09 -> AC-01 (implied required field) - negative, P2
TC-10 -> AC-01 (implied required field) - negative, P2  (message - see Open question 8)
TC-11 -> inferred (no AC) - negative, P2  (blocked - see Open question 4)
TC-12 -> inferred (no AC) - negative, P2  (native browser validation - see Open question 5)
TC-13 -> inferred (no AC) - negative, P2  (message confirmed 2026-12-09)
TC-14 -> AC-04 - data, P2        (the "Yes" counterpart to AC-04; blocked - see Open question 6)
TC-15 -> inferred (no AC) - boundary, P3  (minimum confirmed 2026-12-09 - see Open question 2)
TC-16 -> AC-04 - state, P3       (blocked - see Open question 1)
TC-17 -> inferred (no AC) - boundary, P3  (not in Jira yet)
TC-18 -> inferred (no AC) - boundary, P3  (not in Jira yet)
TC-19 -> inferred (no AC) - boundary, P3  (not in Jira yet)
TC-20 -> inferred (no AC) - boundary, P3  (not in Jira yet)
TC-21 -> inferred (no AC) - boundary, P3  (not in Jira yet)
TC-22 -> AC-01 - state, P1       (registered account can log in; not in Jira yet - see Open question 14)
TC-23 -> inferred (no AC) - data, P2  (case of the duplicate e-mail; pending Open question 9)
TC-24 -> AC-01 (implied required field) - edge, P2  (pending Open question 10)
TC-25 -> AC-01 (implied required field) - edge, P2  (pending Open question 10)
TC-26 -> inferred (no AC) - security, P2  (not in Jira yet)
TC-27 -> inferred (no AC) - security, P2  (not in Jira yet; pending Open question 15)
TC-28 -> AC-01 (implied field limit) - boundary, P3  (not in Jira yet)
TC-29 -> AC-01 (implied field limit) - boundary, P3  (not in Jira yet)
TC-30 -> AC-01 (implied field limit) - boundary, P3  (not in Jira yet)
TC-31 -> inferred (no AC) - data, P3  (not in Jira yet)
TC-32 -> inferred (no AC) - data, P3  (not in Jira yet)
TC-33 -> inferred (no AC) - data/boundary, P3  (not in Jira yet)
TC-34 -> inferred (no AC) - data, P3  (pending Open question 11)
TC-35 -> inferred (no AC) - negative, P3  (pending Open question 12)
TC-36 -> AC-03 - positive, P2    (blocked by PRAC-108 - see Open question 13)
TC-37 -> inferred (no AC) - security, P2  (not in Jira yet; pending Open question 15)
```

Every acceptance criterion is covered by at least one P1 case. Three groups are not stated by the
story — raise them with the team, since they may be gaps in the acceptance criteria rather than
extra tests:

- nine `inferred` cases: `TC-11`, `TC-12`, `TC-13`, `TC-15` and the new boundary cases `TC-17` to
  `TC-21` (limits confirmed on the live form 2026-12-09: names 1-32, password 6-40 characters);
- six required-field cases implied by `AC-01`: `TC-05` to `TC-10`;
- *2026-12-16:* eight more `inferred` cases from the coverage audit: `TC-23`, `TC-26`, `TC-27`,
  `TC-31` to `TC-35` (plus `TC-37`, split from `TC-26` in the review fixes); and five cases tied to `AC-01` only through implied rules (whitespace-only
  names `TC-24` / `TC-25`, name length limits `TC-28` to `TC-30`).

In total 18 cases are traced `inferred (no AC)`: `TC-11`, `TC-12`, `TC-13`, `TC-15`, `TC-17` to
`TC-21`, `TC-23`, `TC-26`, `TC-27`, `TC-31` to `TC-35` and `TC-37`.

## Open questions for the team

1. **`AC-04`'s default newsletter state is not specified.** The AC only describes choosing
   "No"; it never says what the radio defaults to when the form first loads. `TC-16` exists
   solely to pin this down. Until it is answered, `TC-04` and `TC-14` cannot be told apart from
   "the visitor didn't touch the control" in an automated run.
   *Live site 2026-12-09:* the form no longer has a Yes/No radio. Newsletter is a single
   "Subscribe" toggle switch (`#input-newsletter`), **off (not subscribed) by default**. Whether
   switching it on/off meets `AC-04` is for the team to decide; `TC-04` and `TC-14` still
   describe the radio until then, and `TC-16` is blocked on this decision.
2. **No password complexity or minimum-length rule is published on the live registration
   form.** `TC-15` assumes some minimum exists and picks an extreme (`"a"`) to probe it; the
   exact boundary needs confirming before `TC-15` can assert a precise message or length.
   *Live site 2026-12-09:* a one-character password is rejected with "Password must be between
   6 and 40 characters!" (minimum 6, maximum 40). No complexity rule was observed.
3. **The exact text of the "account success" page (`AC-01` / `TC-01`) is unconfirmed.** The AC
   says the visitor is "signed in / taken to the account success page" but gives no literal
   heading or message to assert on.
   *Live site 2026-12-09:* submitting First Name, Last Name, E-Mail, Password and the Privacy
   Policy toggle creates the account and shows the heading "Your Account Has Been Created!";
   the account menu then shows Logout.
4. **Password/Password-Confirm mismatch message (`TC-11`) is not given anywhere in the
   story.** A message is assumed to exist; its exact wording must be confirmed on the live
   site before the case can assert precise text.
   *Live site 2026-12-09:* still open — the form has no Password Confirm field (PRAC-109), so
   no mismatch can be entered.
5. **Invalid e-mail format message (`TC-12`) is not given anywhere in the story.** Confirm
   whether this is native browser (HTML5) validation or a custom OpenCart message, and its
   exact wording.
   *Live site 2026-12-09:* the E-Mail input is `type="email"`, so a value without `@` is
   blocked by the browser's native validation before the form is sent (Chrome: "Please include
   an '@' in the email address. 'testuser.example.com' is missing an '@'."). An empty E-Mail
   reaches the store and shows "E-Mail Address does not appear to be valid!".
6. **Duplicate-email behaviour (`TC-13`) and how to verify a newsletter subscription after
   the fact (`TC-04`, `TC-14`) are both unconfirmed.** Confirm the exact message shown when
   registering with an e-mail already on file, and confirm where the newsletter
   subscription state can be observed after registration (e.g. Account -> Newsletter).
   *Live site 2026-12-09:* the duplicate-email message is "Warning: E-Mail Address is already
   registered!" (shown as a short-lived alert). Where to verify the subscription afterwards is
   still open; the account menu has a "Newsletter" entry.
7. **The required-field message for an empty Telephone (`TC-08`) is not given anywhere in the
   story.** `AC-03` only gives the country-code message. Confirm the exact text shown when
   Telephone is left empty.
   *Live site 2026-12-09:* cannot be checked — the form has no Telephone field (PRAC-108).
8. **The required-field message for an empty Password Confirm (`TC-10`) is not given anywhere in
   the story.** Confirm the exact text shown when Password Confirm is left empty.
   *Live site 2026-12-09:* cannot be checked — the form has no Password Confirm field (PRAC-109).
9. **Is the duplicate-e-mail check case-insensitive (`TC-23`)?** `TC-13` covers an exact
   duplicate only. Confirm whether registering "QA.REG.<RANDOM>@EXAMPLE.COM" after
   "qa.reg.<random>@example.com" must be blocked with "Warning: E-Mail Address is already
   registered!" or may create a second account.
10. **Does a whitespace-only name count as "filled in" for `AC-01` (`TC-24`, `TC-25`)?** Confirm
    whether First Name / Last Name of three spaces must be rejected with the same message as an
    empty field ("First Name must be between 1 and 32 characters!" / "Last Name must be between 1
    and 32 characters!").
11. **Are spaces around the e-mail address trimmed or rejected (`TC-34`)?** Confirm whether
    "  qa.reg.<random>@example.com  " must create the account for the trimmed address, or be
    rejected, and with which message.
12. **Is an e-mail address without a top-level domain valid (`TC-35`)?** "qa.reg.<random>@example"
    is *assumed* to pass the browser's `type="email"` check, so that the store decides — this
    needs a live check (Open question 5 records only that a value without "@" is blocked). Confirm
    whether it must be rejected (e.g. with "E-Mail Address does not appear to be valid!") or
    accepted.
13. **`AC-03` does not define a valid telephone country code (`TC-03`, `TC-36`).** Confirm the
    rule: is only a leading "+" accepted, or also an international prefix such as "0044"? What
    are the minimum and maximum digit counts? Are spaces, dashes or brackets allowed? Until then
    "+12025550123" is the assumed valid value and "07911123456" the assumed invalid one.
    *Live site 2026-12-09:* cannot be checked — the form has no Telephone field (PRAC-108).
14. **What observable check proves "signed in" in `AC-01` (`TC-01`, `TC-22`)?** Candidates: the
    account menu shows "Logout", the "My Account" page opens, or `account/account` can be reached
    without being sent to the Login page. Confirm which one (or which combination) the team
    accepts.
    *Live site 2026-12-09:* after registration the account menu shows "Logout" (Open question 3).
    Until this is answered `TC-22` asserts only the "My Account" heading.
15. **Does the store accept a name containing HTML or a script tag (`TC-26`, `TC-27`, `TC-37`)?**
    The story says nothing about allowed characters in First Name / Last Name. Confirm whether
    `"<b>Jo</b>"` and `"<script>alert(1)</script>"` must be accepted (and then shown as literal text)
    or rejected, and with which message. `TC-27` and `TC-37` can only run if they are accepted.
    Also confirm on the live site the labels these cases use to reach the account edit page: the
    "Continue" button on the account success page and the "Edit your account information" link
    on the "My Account" page (neither is recorded in the repo).
    Note that `TC-27` and `TC-37` only read the name back from an input field (the account edit
    page's "First Name" / "Last Name"), and an input field shows the text literally whether or
    not the server escapes it, so these cases cannot catch a name rendered unescaped as HTML.
    Where does the store show the customer's name as page text? Once that place is confirmed on
    the live site, a check for unescaped rendering can be added there.

## Revision 2026-12-09

The site was redesigned after these cases were written (2026-09-11). Changes are from the live
form on 2026-12-09 (`TestRuns/PRAC-28/20261209-revised/`).

- `TC-01` — "Register" → "Continue"; Privacy Policy is a toggle; success page text "Your Account Has Been Created!".
- `TC-02` — "Register" → "Continue"; Privacy Policy toggle left off; message "Warning: You must agree to the Privacy Policy!".
- `TC-03` — "Register" → "Continue"; Privacy Policy is a toggle.
- `TC-04` — "Register" → "Continue"; Privacy Policy is a toggle (newsletter radio kept — Open question 1).
- `TC-05` — "Register" → "Continue"; Privacy Policy is a toggle; message "First Name must be between 1 and 32 characters!".
- `TC-06` — "Register" → "Continue"; Privacy Policy is a toggle; message "Last Name must be between 1 and 32 characters!".
- `TC-07` — "Register" → "Continue"; Privacy Policy is a toggle; message "E-Mail Address does not appear to be valid!".
- `TC-08` — "Register" → "Continue"; Privacy Policy is a toggle.
- `TC-09` — "Register" → "Continue"; Privacy Policy is a toggle; message "Password must be between 6 and 40 characters!".
- `TC-10` — "Register" → "Continue"; Privacy Policy is a toggle.
- `TC-11` — "Register" → "Continue"; Privacy Policy is a toggle.
- `TC-12` — "Register" → "Continue"; Privacy Policy is a toggle; the malformed e-mail is blocked by native browser validation.
- `TC-13` — "Register" → "Continue"; Privacy Policy is a toggle; message "Warning: E-Mail Address is already registered!".
- `TC-14` — "Register" → "Continue"; Privacy Policy is a toggle (newsletter radio kept — Open question 1).
- `TC-15` — "Register" → "Continue"; Privacy Policy is a toggle; message "Password must be between 6 and 40 characters!".
- `TC-16` — not changed; the radio vs "Subscribe" toggle is Open question 1.
- Test data — Telephone and its `AC-03` message are absent from the live form on 2026-12-09 (PRAC-108), so the earlier "confirmed on the live form" note no longer holds; Password Confirm is absent (PRAC-109); verified messages added.
- Open questions 1-6 — live behaviour on 2026-12-09 recorded under each question.

**Kept on purpose (the story still requires these fields):** Telephone (PRAC-108) and
Password Confirm (PRAC-109) stay in the steps, test data and expected results of `TC-01` to
`TC-15`. Each of these cases fills at least one of the two fields, so it is expected to fail
until the site adds them. `TC-03` and `TC-08` test Telephone itself. `TC-10` and `TC-11` test
Password Confirm itself.
*2026-12-14:* the same applies to the new boundary cases `TC-17` to `TC-21` — each fills
Telephone ("+12025550123") and Password Confirm in steps 4 and 6, so they are kept on purpose too
and are expected to fail until the site adds both fields.

## Revision 2026-12-14

Review fixes. No site behaviour was re-checked; every value comes from the 2026-12-09 records
above. Telephone and Password Confirm are still kept (team decision, PRAC-108 / PRAC-109). No
existing id was renumbered or removed.

- Header — case count 16 → 21 and split into 4 from AC, 2 more for `AC-04`, 6 required-field cases implied by `AC-01`, 9 `inferred`.
- Summaries and headings of `TC-01` to `TC-16` — reworded to start with a verb; meaning unchanged.
- `TC-02` to `TC-15` — "Fill in … with valid values" replaced by one step per field with the test-data values ("John", "Smith", a fresh "testuser+<timestamp>@example.com" address, "+12025550123", "SecurePass123!"); the empty field is a "Leave … empty" step. Step numbers changed accordingly.
- `TC-01` — E-Mail step reworded to "a freshly generated address of the form …" to match the other cases.
- `TC-08` — expected result now points to new Open question 7 for the Telephone required-field message.
- `TC-10` — expected result now points to new Open question 8 for the Password Confirm required-field message.
- `TC-13` — no longer depends on `TC-01`: its own precondition registers a fresh `@example.com` account and logs out; step 3 re-uses that address.
- `TC-16` — expected result marked "Blocked — Open question 1", records the live "Subscribe" toggle (off by default) and states the observable check once the team decides; step 1 says "newsletter subscription control" instead of "radio buttons".
- `TC-17` to `TC-21` — new boundary cases (not in Jira yet): password 5 / 6 / 40 / 41 characters and a 33-character First Name, using the limits and messages confirmed on 2026-12-09.
- Test data — added `DifferentPass456!` (`TC-11`), `Pass1`, `Pass12`, the 40- and 41-character passwords and the 33-character First Name; message rows list the new cases.
- Traceability — `TC-05` to `TC-10` labelled "AC-01 (implied required field)"; new cases added; the note now says nine `inferred` cases (`TC-11`, `TC-12`, `TC-13`, `TC-15`, `TC-17` to `TC-21`) plus six required-field cases (`TC-05` to `TC-10`) instead of "six `inferred`".
- Open questions 7 and 8 — added (Telephone and Password Confirm required-field messages; fields absent on the live form, PRAC-108 / PRAC-109).
- `TC-`/`AC-` ids in prose backticked.
- Revision 2026-12-09 — the "Kept on purpose" range for Telephone / Password Confirm (`TC-01` to `TC-15`) extended by a dated 2026-12-14 note to `TC-17` to `TC-21`, which fill both fields in steps 4 and 6.
- `TC-04`, `TC-14` — expected result now starts "Blocked — Open question 1" (as `TC-16`): the live form has a "Subscribe" toggle, not the Yes/No radio of step 7.
- Test data — "Confirm on the live store" column made explicit: every row now reads "yes — confirmed …" or "not yet — …" (the old bare "yes"/"no" were ambiguous). `John` / `Smith` cite the 2026-12-09 probe run `probe2/` P-03; the Telephone rows, Password Confirm and the boundary values are "not yet".
- Test data — `TC-12`'s browser message added: Chrome's "Please include an '@' in the email address. 'testuser.example.com' is missing an '@'." (from Open question 5, 2026-12-09).

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. No site behaviour was re-checked and
no existing id was renumbered or changed. Telephone and Password Confirm are kept in every new
case (steps 4 and 6, or the precondition), as in `TC-01` to `TC-21`, so the new cases are expected
to fail until the site adds both fields (PRAC-108 / PRAC-109).

- Cases added (15, all "not in Jira yet"):
  - `TC-22` (P1, `AC-01` state) — log in with the e-mail and password of a newly registered account.
  - `TC-23` (P2) — register again with the duplicate e-mail in upper case; pending Open question 9.
  - `TC-24`, `TC-25` (P2, `AC-01` edge) — First Name / Last Name of three spaces, split one field per case; pending Open question 10.
  - `TC-26`, `TC-27` (P2, security) — script tag in Last Name (no alert runs) and HTML tag in First Name (shown as text), split one field per case; both values are within the 1-32 limit (25 and 9 characters).
  - `TC-28`, `TC-29`, `TC-30` (P3, `AC-01` boundary) — First Name 32, Last Name 32, Last Name 33 characters (`TC-21` already covers First Name 33).
  - `TC-31`, `TC-32`, `TC-33` (P3, data) — "José", "Ünal-Zoë", and 32 "é" characters (length in characters).
  - `TC-34` (P3) — spaces around the e-mail address; pending Open question 11.
  - `TC-35` (P3) — e-mail without a top-level domain; pending Open question 12. It uses "qa.reg.<random>@example" rather than the audit's fixed "qa.reg@example", so a second run cannot hit the duplicate-e-mail message if the store accepts it.
  - `TC-36` (P2, `AC-03` positive) — "+12025550123" gets no country-code message; blocked by PRAC-108; see Open question 13.
- Open questions added: 9 (case-insensitive duplicate e-mail), 10 (whitespace-only names), 11 (spaces around the e-mail), 12 (e-mail without a top-level domain), 13 (what a valid telephone country code is), 14 (which observable check proves "signed in" in `AC-01`).
- Test data — new rows for `qa.reg.<random>@example.com` and its upper-case form, three spaces, the script and HTML names, the 32/33-character names, "José", "Ünal-Zoë", 32 "é", the padded and TLD-less e-mails, and the "My Account" / "Logout" checks; every new value is marked "needs a live check" except the messages and checks already confirmed.
- Index, Traceability and header case count (21 → 36) updated.
- Skipped: none of the nine audit items. Items 3, 4, 5 and 6 were split into one case per field or value (one thing per case), which is why 9 items became 15 cases.
- `TC-22` to `TC-36` are not yet automated (no scenario in `SpecFlowSeleniumTests/Features/`) and not yet published to Jira.
- Review fixes (test-case-reviewer, 2026-12-16; no site behaviour re-checked, no id renumbered):
  Index reordered P1, P2, P3 (ids ascending within a priority); `TC-26` keeps only the no-alert
  check (summary reworded, conditional two-action step 9 removed) and its literal-text check moved
  to new `TC-37` (P2, `inferred`); `TC-27` now starts from a registered account and names the
  page and field it checks (account edit page, "First Name"), pending new Open question 15 (are
  tag names accepted; "Continue" / "Edit your account information" labels need a live check);
  `TC-22` asserts only the "My Account" heading (Open question 14); `TC-34` no longer asks for a
  login that is not in its steps; Open question 12 marks the browser check as an assumption;
  test-data "Used as" lists updated and the duplicate "Last Name must be between…" row merged;
  header count 36 → 37, Traceability updated.
  Re-review fixes (2026-12-16): the "not yet automated … not yet published" bullet above also
  applies to `TC-37`, which was added in the review fixes; the "Logout" check named in the "Test
  data" bullet above no longer has a row — it was removed when `TC-22` was narrowed to the "My
  Account" heading; the Traceability closing paragraph now says "Three groups" and gives the
  total of 18 `inferred` cases; Open question 15 now notes that `TC-27` / `TC-37` read the name
  back from an input field, which cannot show unescaped rendering, and asks where the name is
  shown as page text. No case added, removed or renumbered.
