# PRAC-28 — Register a New Customer Account

| | |
|---|---|
| Story | [PRAC-28](https://your-domain.atlassian.net/browse/PRAC-28) — Register a New Customer Account |
| Status | To Do |
| Priority | Medium |
| Feature | Account Registration |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 21 (4 from AC, 17 added: 2 more for `AC-04`, 6 required-field cases implied by `AC-01`, 9 `inferred`) — none of this story's cases is published to Jira yet (checked 2026-12-14) |

> As a new visitor, I want to create a customer account, So that I can check out faster and
> track my orders on future visits.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `John` | First Name (valid) | yes — confirmed: an account was created with it on 2026-12-09 (`TestRuns/PRAC-28/20261209-revised/probe2/` P-03, which then got the duplicate-e-mail message) |
| `Smith` | Last Name (valid) | yes — confirmed: an account was created with it on 2026-12-09 (`TestRuns/PRAC-28/20261209-revised/probe2/` P-03, which then got the duplicate-e-mail message) |
| `testuser+<timestamp>@example.com` | unique placeholder e-mail pattern — real automation must generate a fresh e-mail per run, this exact string cannot be reused | not yet — placeholder pattern only; the 2026-12-09 probes registered with `qa.runner.prac28.<random>@example.com` instead |
| `+12025550123` | Telephone with a country code (valid, for `AC-01`) | not yet — the live form had no Telephone field on 2026-12-09 (PRAC-108); confirm the accepted format once it is added |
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
| "Enter valid phone number with country code!" | `AC-03` validation message | not yet — the live form had no Telephone field on 2026-12-09 (PRAC-108), so this message cannot be shown; the earlier "confirmed on the live form" no longer holds |
| "Please include an '@' in the email address. 'testuser.example.com' is missing an '@'." | `TC-12` browser message (Chrome's native e-mail validation; other browsers word it differently) | yes — confirmed in Chrome on 2026-12-09, see Open question 5 |
| "Your Account Has Been Created!" | account success page heading after `AC-01` / `TC-01` | yes — confirmed on the live store on 2026-12-09, see Open question 3 |
| "Warning: You must agree to the Privacy Policy!" | `TC-02` message | yes — confirmed on the live registration form on 2026-12-09 (shown as a short-lived alert) |
| "First Name must be between 1 and 32 characters!" | `TC-05` / `TC-21` message | yes — confirmed on the live registration form on 2026-12-09 |
| "Last Name must be between 1 and 32 characters!" | `TC-06` message | yes — confirmed on the live registration form on 2026-12-09 |
| "E-Mail Address does not appear to be valid!" | `TC-07` message (empty E-Mail) | yes — confirmed on the live registration form on 2026-12-09 |
| "Password must be between 6 and 40 characters!" | `TC-09` / `TC-15` / `TC-17` / `TC-20` message | yes — confirmed on the live registration form on 2026-12-09 |
| "Warning: E-Mail Address is already registered!" | `TC-13` message | yes — confirmed on the live registration form on 2026-12-09 (shown as a short-lived alert) |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Create an account with all required fields filled in and the Privacy Policy accepted | P1 |
| TC-02 | Block registration when the Privacy Policy is not accepted | P1 |
| TC-03 | Show the country-code message for a telephone number without a country code | P1 |
| TC-04 | Create an account without a newsletter subscription by choosing "No" | P1 |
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
| TC-15 | Reject a one-character password | P3 |
| TC-16 | Check the newsletter control's default state on page load | P3 |
| TC-17 | Reject a 5-character password, one below the minimum (not in Jira yet) | P3 |
| TC-18 | Accept a 6-character password, the minimum (not in Jira yet) | P3 |
| TC-19 | Accept a 40-character password, the maximum (not in Jira yet) | P3 |
| TC-20 | Reject a 41-character password, one above the maximum (not in Jira yet) | P3 |
| TC-21 | Reject a 33-character First Name, one above the maximum (not in Jira yet) | P3 |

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
```

Every acceptance criterion is covered by at least one P1 case. Two groups are not stated by the
story — raise them with the team, since they may be gaps in the acceptance criteria rather than
extra tests:

- nine `inferred` cases: `TC-11`, `TC-12`, `TC-13`, `TC-15` and the new boundary cases `TC-17` to
  `TC-21` (limits confirmed on the live form 2026-12-09: names 1-32, password 6-40 characters);
- six required-field cases implied by `AC-01`: `TC-05` to `TC-10`.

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
