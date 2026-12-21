# DRAFT-ORDERS-4 — Request a return without signing in

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Source: `Backlog/DRAFT-ORDERS-backlog.md`, Story 4. Rename this file and its tags to the Jira key once the story is created. |
| Epic | Orders & Returns (draft) |
| Status | Draft — written and reviewed 2026-12-21 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Product Returns |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 17 (5 from acceptance criteria, 12 inferred) |
| Automated in | Features/returns.feature (`@DRAFT-ORDERS-4`) |

> As a guest who bought without an account, I want to fill in a return form with my order and product details, So that I can return a product even though I have no account.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | A signed-out visitor | The visitor opens the return form (`index.php?route=account/returns.add`) | The "Returns" form shows "Please complete the form below to request an RMA number." with Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and details fields. *(Needs verification: how a guest is meant to reach it; the footer "Returns" link opens the login page.)* |
| `AC-02` | The visitor is on the empty return form | The visitor clicks "Submit" | The form shows "Order ID required!", "First Name must be between 1 and 32 characters!", "Last Name must be between 1 and 32 characters!", "E-Mail Address does not appear to be valid!", "Product Name must be greater than 3 and less than 255 characters!", "Product Model must be greater than 3 and less than 64 characters!" and "You must select a return product reason!". |
| `AC-03` | The visitor has filled every required field | The visitor types "not-an-email" in E-Mail and clicks "Submit" | The form is not sent and shows "E-Mail Address does not appear to be valid!" under E-Mail. |
| `AC-04` | The visitor has filled every field with made-up data and Order ID "999999999", which no order has | The visitor clicks "Submit" | The thank-you message from Story 3 `AC-03` is shown. *(Needs verification: should the store check that the order exists and matches the e-mail? Today it accepts any Order ID.)* |

## Test data

Observed on the live store on 2026-12-18; evidence in
`TestRuns/DRAFT-ORDERS/20261218-explore/run-order-details-and-guest-form/X-03/`
(`20-guest-empty-top.png`, `21-guest-empty-mid.png`, `23-guest-bad-email.png`, `24-guest-unknown-order.png`)
and `TestRuns/DRAFT-ORDERS/20261218-explore/returns-add-guest.png`, `returns-list-guest.png`.

- **Opening the form:** `index.php?route=account/returns.add`, signed out. Quantity starts at "1";
  "Product is opened" starts at "Yes".
- **"Valid guest return details"** (only TC-01) means a real guest order:

  | Field | Value |
  |---|---|
  | Order ID | the Order ID of a guest order for one iMac placed with `qa.guest.<random>@example.com`: checkout as "Guest Checkout", name "Qa" "Guest", address "1 Test Street", "Bristol", "BS1 1AA", "United Kingdom", region "Bristol", "Flat Shipping Rate", "Cash On Delivery" (how the guest learns the Order ID is Open question 5) |
  | First Name / Last Name | "Qa" / "Guest" |
  | E-Mail | the same `qa.guest.<random>@example.com` |
  | Product Name / Product Code | "iMac" / "Product 14" |
  | Quantity | "1" |
  | Reason for Return | "Dead On Arrival" |

- **"Form-check details"** (every other case that fills the form) are the same values with Order ID
  "999999999" and E-Mail `qa.guest.return@example.com`, so no order is needed. Order Date is left empty
  and "Product is opened" is left at "Yes". Each case then changes one field as its steps say.
- **Thank-you message:** "Thank you for submitting your return request. Your request has been sent to the
  relevant department for processing."
- **Invalid values:** E-Mail "not-an-email"; Product Name "TV"; Product Code "P1"; Order ID "ABC";
  First Name of three spaces "   ".
- **Length values:**

  | Value | Length |
  |---|---|
  | `QaFirstNameThirtyTwoCharsLongAbc` | 32 |
  | `QaFirstNameThirtyThreeCharsLongAb` | 33 |
  | "iMac" followed by 250 "x" | 254 |
  | "iMac" followed by 252 "x" | 256 |
  | "Product 14" followed by 53 "x" | 63 |
  | "Product 14" followed by 55 "x" | 65 |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Send a complete return request as a guest | P1 |
| TC-02 | Open the empty return form as a guest | P1 |
| TC-03 | Show a message for every required field on an empty submit | P2 |
| TC-04 | Refuse an e-mail address without "@" | P2 |
| TC-05 | Accept a return request for an order ID that no order has | P2 |
| TC-06 | Reach the return form from the footer "Returns" link as a guest | P2 |
| TC-07 | Accept a 32-character first name | P3 |
| TC-08 | Refuse a 33-character first name | P3 |
| TC-09 | Refuse a 2-character product name | P3 |
| TC-10 | Refuse a 2-character product code | P3 |
| TC-11 | Send a return request with Quantity left empty | P3 |
| TC-12 | Send a return request with letters in Order ID | P3 |
| TC-13 | Accept a 254-character product name | P3 |
| TC-14 | Refuse a 256-character product name | P3 |
| TC-15 | Accept a 63-character product code | P3 |
| TC-16 | Refuse a 65-character product code | P3 |
| TC-17 | Send a return request with a first name of only spaces | P3 |

---

## Test cases

### TC-01 — Send a complete return request as a guest

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Product Returns |
| **Summary** | Send a complete return request as a guest |
| **Preconditions** | A guest order for one iMac was placed with `qa.guest.<random>@example.com` (see Test data) and its Order ID is known; user is signed out and on the return form |

**Steps:**

1. Fill the form with the valid guest return details from Test data
2. Click "Submit"

**Expected Result:**

The "Returns" page shows the thank-you message.

*Not run; blocked by Open question 5 (how a guest learns the Order ID). The 2026-12-18 run used a made-up Order ID (TC-05).*

### TC-02 — Open the empty return form as a guest

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Product Returns |
| **Summary** | Open the empty return form as a guest |
| **Preconditions** | User is signed out |

**Steps:**

1. Open `index.php?route=account/returns.add`

**Expected Result:**

The "Returns" page shows "Please complete the form below to request an RMA number." and the fields Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and "Faulty or other details", with every text field empty except Quantity "1", and "Yes" selected for "Product is opened".

*Passes on 2026-12-18.*

### TC-03 — Show a message for every required field on an empty submit

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Product Returns |
| **Summary** | Show a message for every required field on an empty submit |
| **Preconditions** | User is signed out and on the empty return form |

**Steps:**

1. Click "Submit"

**Expected Result:**

The form stays open and shows:
1. "Order ID required!" under Order ID
2. "First Name must be between 1 and 32 characters!" under First Name
3. "Last Name must be between 1 and 32 characters!" under Last Name
4. "E-Mail Address does not appear to be valid!" under E-Mail
5. "Product Name must be greater than 3 and less than 255 characters!" under Product Name
6. "Product Model must be greater than 3 and less than 64 characters!" under Product Code
7. "You must select a return product reason!" under Reason for Return

*Passes on 2026-12-18.*

### TC-04 — Refuse an e-mail address without "@"

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Product Returns |
| **Summary** | Refuse an e-mail address without "@" |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the E-Mail with "not-an-email"
3. Click "Submit"

**Expected Result:**

The form stays open and shows "E-Mail Address does not appear to be valid!" under E-Mail; no thank-you message appears.

*Passes on 2026-12-18.*

### TC-05 — Accept a return request for an order ID that no order has

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Product Returns |
| **Summary** | Accept a return request for an order ID that no order has |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Click "Submit"

**Expected Result:**

The "Returns" page shows the thank-you message (as `AC-04` states today's behaviour).

*Passes on 2026-12-18. Whether the store should refuse it is Open question 1; if the team decides it should, this case's expected result changes.*

### TC-06 — Reach the return form from the footer "Returns" link as a guest

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Product Returns |
| **Summary** | Reach the return form from the footer "Returns" link as a guest |
| **Preconditions** | User is signed out and on the store home page |

**Steps:**

1. Scroll to the footer
2. Click "Returns" in the "Customer Service" column

**Expected Result:**

See Open question 2: how a guest should reach the return form is not agreed.

*Blocked by Open question 2. On 2026-12-18 the link opens the "Account Login" page, so a guest can reach the form only by typing its address.*

### TC-07 — Accept a 32-character first name

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Product Returns |
| **Summary** | Accept a 32-character first name |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but enter First Name `QaFirstNameThirtyTwoCharsLongAbc` (32 characters)
2. Click "Submit"

**Expected Result:**

No message appears under First Name.

*Not run.*

### TC-08 — Refuse a 33-character first name

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Product Returns |
| **Summary** | Refuse a 33-character first name |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but enter First Name `QaFirstNameThirtyThreeCharsLongAb` (33 characters)
2. Click "Submit"

**Expected Result:**

The form stays open and shows "First Name must be between 1 and 32 characters!" under First Name.

*Not run.*

### TC-09 — Refuse a 2-character product name

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Product Returns |
| **Summary** | Refuse a 2-character product name |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but enter Product Name "TV"
2. Click "Submit"

**Expected Result:**

The form stays open and shows "Product Name must be greater than 3 and less than 255 characters!" under Product Name.

*Whether exactly 3 characters is allowed is Open question 3.* *2026-12-21 run: failed, "TV" was accepted (draft `BugReports/DRAFT-ORDERS/BUG-03`).*

### TC-10 — Refuse a 2-character product code

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Product Returns |
| **Summary** | Refuse a 2-character product code |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but enter Product Code "P1"
2. Click "Submit"

**Expected Result:**

The form stays open and shows "Product Model must be greater than 3 and less than 64 characters!" under Product Code.

*Whether exactly 3 characters is allowed is Open question 3.* *2026-12-21 run: failed, "P1" was accepted (draft `BugReports/DRAFT-ORDERS/BUG-03`).*

### TC-11 — Send a return request with Quantity left empty

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with Quantity left empty |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but clear Quantity
2. Click "Submit"

**Expected Result:**

See Open question 4: whether an empty Quantity should be refused is not agreed.

*Blocked by Open question 4. On 2026-12-18 an empty Quantity showed no message on the empty-form submit.*

### TC-12 — Send a return request with letters in Order ID

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with letters in Order ID |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data, but enter Order ID "ABC"
2. Click "Submit"

**Expected Result:**

See Open question 1: whether the store checks the Order ID at all (and so refuses "ABC") is not agreed.

*Not run; blocked by Open question 1.*

### TC-13 — Accept a 254-character product name

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Product Returns |
| **Summary** | Accept a 254-character product name |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the Product Name with "iMac" followed by 250 "x" (254 characters)
3. Click "Submit"

**Expected Result:**

No message appears under Product Name.

*Not run.*

### TC-14 — Refuse a 256-character product name

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Product Returns |
| **Summary** | Refuse a 256-character product name |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the Product Name with "iMac" followed by 252 "x" (256 characters)
3. Click "Submit"

**Expected Result:**

The form stays open and shows "Product Name must be greater than 3 and less than 255 characters!" under Product Name.

*Not run. Exactly 255 characters is Open question 3.*

### TC-15 — Accept a 63-character product code

| | |
|---|---|
| **ID** | TC-15 |
| **Feature** | Product Returns |
| **Summary** | Accept a 63-character product code |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the Product Code with "Product 14" followed by 53 "x" (63 characters)
3. Click "Submit"

**Expected Result:**

No message appears under Product Code.

*Not run.*

### TC-16 — Refuse a 65-character product code

| | |
|---|---|
| **ID** | TC-16 |
| **Feature** | Product Returns |
| **Summary** | Refuse a 65-character product code |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the Product Code with "Product 14" followed by 55 "x" (65 characters)
3. Click "Submit"

**Expected Result:**

The form stays open and shows "Product Model must be greater than 3 and less than 64 characters!" under Product Code.

*Not run. Exactly 64 characters is Open question 3.*

### TC-17 — Send a return request with a first name of only spaces

| | |
|---|---|
| **ID** | TC-17 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with a first name of only spaces |
| **Preconditions** | User is signed out and on the return form |

**Steps:**

1. Fill the form with the form-check details from Test data
2. Replace the First Name with three spaces "   "
3. Click "Submit"

**Expected Result:**

See Open question 6: whether a name of only spaces should be refused is not agreed.

*Not run; blocked by Open question 6.*

---

## Traceability

- TC-01 -> inferred (no AC) - happy path (real guest order), P1
- TC-02 -> `AC-01` - happy path (form opens), P1
- TC-03 -> `AC-02` - negative (empty submit), P2
- TC-04 -> `AC-03` - negative (invalid e-mail), P2
- TC-05 -> `AC-04` - negative (unknown order), P2
- TC-06 -> `AC-01` - state (entry point), P2
- TC-07 -> inferred (no AC) - boundary (first name max), P3
- TC-08 -> inferred (no AC) - boundary (first name max + 1), P3
- TC-09 -> inferred (no AC) - boundary (product name too short), P3
- TC-10 -> inferred (no AC) - boundary (product code too short), P3
- TC-11 -> inferred (no AC) - negative (empty quantity), P3
- TC-12 -> inferred (no AC) - negative (non-numeric order ID), P3
- TC-13 -> inferred (no AC) - boundary (product name max), P3
- TC-14 -> inferred (no AC) - boundary (product name too long), P3
- TC-15 -> inferred (no AC) - boundary (product code max), P3
- TC-16 -> inferred (no AC) - boundary (product code too long), P3
- TC-17 -> inferred (no AC) - negative (blank name), P3

Manual-only: none. TC-01 places a real guest order; TC-01, TC-05 and TC-07 send real return requests to the demo store.

## Open questions for the team

1. **Should the store check the Order ID?** Today it accepts "999999999", which no order has (TC-05), and doesn't check that the order belongs to the e-mail entered. If it should check, TC-05 and TC-12 expect a refusal, and its message needs agreeing.
2. **How should a guest reach the return form?** The footer "Returns" link opens the login page (TC-06), so the form can only be reached by typing its address. Should the link open the form for guests?
3. **What are the exact length limits for Product Name and Product Code?** The messages say "greater than 3" and "less than 255" / "less than 64". Read literally, Product Name allows 4 to 254 characters and Product Code 4 to 63, but it isn't confirmed whether exactly 3, 255 (name) or 64 (code) characters is accepted. TC-09, TC-10 and TC-13 to TC-16 use only values outside that doubt; once agreed, add cases at 3, 255 and 64.
4. **Should an empty Quantity be refused?** Quantity has no required marker and showed no message when empty (TC-11).
5. **How does a guest learn their Order ID?** A return needs it, but it is not known whether the guest's order confirmation page or e-mail shows it. TC-01 needs the answer.
6. **Should a name made only of spaces be refused?** TC-17 needs the answer.

## Revision 2026-12-21

- Automated in `SpecFlowSeleniumTests/Features/returns.feature` (tags `@DRAFT-ORDERS-4 @TC-xx`); TC-01, TC-06, TC-11, TC-12 and TC-17 are parked with `Assert.Ignore` on Open questions 5, 2, 4, 1 and 6. TC-09 and TC-10 are expected to fail (draft `BugReports/DRAFT-ORDERS/BUG-03`).
