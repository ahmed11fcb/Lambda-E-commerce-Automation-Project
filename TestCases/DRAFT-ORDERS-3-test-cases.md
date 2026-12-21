# DRAFT-ORDERS-3 — Request a return for a product I bought

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Source: `Backlog/DRAFT-ORDERS-backlog.md`, Story 3. Rename this file and its tags to the Jira key once the story is created. |
| Epic | Orders & Returns (draft) |
| Status | Draft — written and reviewed 2026-12-21 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Product Returns |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 13 (9 from acceptance criteria, 4 inferred) |
| Automated in | Features/returns.feature (`@DRAFT-ORDERS-3`) |

> As a registered customer, I want to start a return from the order I bought the product in, So that I can send back a faulty or wrong item without retyping my order details.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | The customer is on the details of an order for one iMac | The customer clicks "Return Item" on the iMac line | The "Returns" form opens with Order ID, Order Date, First Name, Last Name and E-Mail already filled from the order. *(Needs verification: whether Product Name, Product Code and Quantity are prefilled too.)* |
| `AC-02` | The customer is on the prefilled return form | The customer clicks "Submit" without choosing a Reason for Return | The form is not sent and shows "You must select a return product reason!". |
| `AC-03` | The customer is on the prefilled return form | The customer chooses "Dead On Arrival", sets "Product is opened" to "No", types a comment and clicks "Submit" | The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request." |
| `AC-04` | The customer opens the return form | The customer looks at "Product is opened" | "Yes" is already selected. *(Needs verification: should the customer have to choose, rather than default to "Yes"?)* |

## Test data

Observed on the live store on 2026-12-18 (order #45735); evidence in
`TestRuns/DRAFT-ORDERS/20261218-explore/run-order-and-return/X-01/`
(`08-return-form-prefilled.png`, `09-return-no-reason.png`, `10-return-submitted.png`).

- **Account and order:** as in `DRAFT-ORDERS-1` Test data: a fresh `qa.orders.<random>@example.com`
  account, first name "Qa", last name "Orders", with one placed iMac order.
- **Opening the return form:** My Account → "View your order history" → view (eye) button → "Return Item"
  on the iMac line. Reach My Account through a link that keeps the session (PRAC-111).
- **Return reasons offered:** "Dead On Arrival", "Faulty, please supply details", "Order Error",
  "Other, please supply details", "Received Wrong Item". "Product is opened": "Yes" / "No".
- **Comment used:** "QA test: made-up return request."
- **Quantities tried:** "5" (more than the 1 ordered) and "0".
- **Field messages** (seen on the same form in `DRAFT-ORDERS-4`): First Name "First Name must be between 1 and 32 characters!".

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Send a complete return request from an order | P1 |
| TC-02 | Prefill the customer and order fields when starting a return | P1 |
| TC-03 | Refuse a return request with no reason chosen | P2 |
| TC-04 | Prefill the product fields when starting a return | P2 |
| TC-05 | Refuse a return request after the prefilled first name is cleared | P2 |
| TC-06 | Show "Yes" already selected for "Product is opened" | P3 |
| TC-07 | Send a return request with the reason "Faulty, please supply details" | P3 |
| TC-08 | Send a return request with the reason "Order Error" | P3 |
| TC-09 | Send a return request with the reason "Other, please supply details" | P3 |
| TC-10 | Send a return request with the reason "Received Wrong Item" | P3 |
| TC-11 | Send a "Faulty" return request with no details | P3 |
| TC-12 | Return more items than were ordered | P3 |
| TC-13 | Return a quantity of 0 | P3 |

---

## Test cases

### TC-01 — Send a complete return request from an order

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Product Returns |
| **Summary** | Send a complete return request from an order |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Dead On Arrival" as the Reason for Return
2. Choose "No" for "Product is opened"
3. Enter "QA test: made-up return request." in "Faulty or other details"
4. Click "Submit"

**Expected Result:**

The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request."

*Passes on 2026-12-18.*

### TC-02 — Prefill the customer and order fields when starting a return

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Product Returns |
| **Summary** | Prefill the customer and order fields when starting a return |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and placed one iMac order today; its Order ID was noted; user is on that order's details page |

**Steps:**

1. Click "Return Item" on the iMac line

**Expected Result:**

The "Returns" form opens with Order ID = the noted Order ID, Order Date = today's date (the date field showed it as "12/18/2026", month first), First Name "Qa", Last Name "Orders" and E-Mail = the account's e-mail address.

*Passes on 2026-12-18 for Order ID, Order Date, First Name and Last Name; the E-Mail field was only partly in the screenshot.*

### TC-03 — Refuse a return request with no reason chosen

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Product Returns |
| **Summary** | Refuse a return request with no reason chosen |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Click "Submit" without choosing a Reason for Return

**Expected Result:**

The form stays open and shows "You must select a return product reason!" under the reasons; no thank-you message appears.

*Passes on 2026-12-18.*

### TC-04 — Prefill the product fields when starting a return

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Product Returns |
| **Summary** | Prefill the product fields when starting a return |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on that order's details page |

**Steps:**

1. Click "Return Item" on the iMac line
2. Scroll to "Product Information"

**Expected Result:**

See Open question 1: whether Product Name ("iMac"), Product Code ("Product 14") and Quantity ("1") should be prefilled is not agreed.

*Not run; blocked by Open question 1 (the product fields were below the captured screenshot).*

### TC-05 — Refuse a return request after the prefilled first name is cleared

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Product Returns |
| **Summary** | Refuse a return request after the prefilled first name is cleared |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Clear the First Name field
2. Choose "Dead On Arrival" as the Reason for Return
3. Click "Submit"

**Expected Result:**

The form stays open and shows "First Name must be between 1 and 32 characters!" under First Name; no thank-you message appears.

*Not run on this form; the message is the one the guest form shows (`DRAFT-ORDERS-4` TC-03).*

### TC-06 — Show "Yes" already selected for "Product is opened"

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Product Returns |
| **Summary** | Show "Yes" already selected for "Product is opened" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on that order's details page |

**Steps:**

1. Click "Return Item" on the iMac line
2. Scroll to "Product is opened"

**Expected Result:**

"Yes" is selected and "No" is not.

*Passes on 2026-12-18. Whether this default is wanted is Open question 2.*

### TC-07 — Send a return request with the reason "Faulty, please supply details"

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with the reason "Faulty, please supply details" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Faulty, please supply details" as the Reason for Return
2. Enter "QA test: made-up return request." in "Faulty or other details"
3. Click "Submit"

**Expected Result:**

The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

*Not run ("Dead On Arrival" is TC-01).*

### TC-08 — Send a return request with the reason "Order Error"

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with the reason "Order Error" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Order Error" as the Reason for Return
2. Enter "QA test: made-up return request." in "Faulty or other details"
3. Click "Submit"

**Expected Result:**

The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

*Not run ("Dead On Arrival" is TC-01).*

### TC-09 — Send a return request with the reason "Other, please supply details"

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with the reason "Other, please supply details" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Other, please supply details" as the Reason for Return
2. Enter "QA test: made-up return request." in "Faulty or other details"
3. Click "Submit"

**Expected Result:**

The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

*Not run ("Dead On Arrival" is TC-01).*

### TC-10 — Send a return request with the reason "Received Wrong Item"

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Product Returns |
| **Summary** | Send a return request with the reason "Received Wrong Item" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Received Wrong Item" as the Reason for Return
2. Enter "QA test: made-up return request." in "Faulty or other details"
3. Click "Submit"

**Expected Result:**

The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

*Not run ("Dead On Arrival" is TC-01).*

### TC-11 — Send a "Faulty" return request with no details

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Product Returns |
| **Summary** | Send a "Faulty" return request with no details |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Choose "Faulty, please supply details" as the Reason for Return
2. Leave "Faulty or other details" empty
3. Click "Submit"

**Expected Result:**

See Open question 3: whether details are required for "Faulty" and "Other" is not agreed (the field has no required marker).

*Not run; blocked by Open question 3.*

### TC-12 — Return more items than were ordered

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Product Returns |
| **Summary** | Return more items than were ordered |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order for one iMac; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Replace the Quantity with "5"
2. Choose "Dead On Arrival" as the Reason for Return
3. Click "Submit"

**Expected Result:**

See Open question 4: whether the store should refuse a quantity above the 1 ordered is not agreed.

*Not run; blocked by Open question 4.*

### TC-13 — Return a quantity of 0

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Product Returns |
| **Summary** | Return a quantity of 0 |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order for one iMac; user is on the return form opened with "Return Item" from that order |

**Steps:**

1. Replace the Quantity with "0"
2. Choose "Dead On Arrival" as the Reason for Return
3. Click "Submit"

**Expected Result:**

See Open question 4: whether the store should refuse a quantity of 0 is not agreed.

*Not run; blocked by Open question 4.*

---

## Traceability

- TC-01 -> `AC-03` - happy path, P1
- TC-02 -> `AC-01` - happy path (prefill), P1
- TC-03 -> `AC-02` - negative (no reason), P2
- TC-04 -> `AC-01` - data (product prefill), P2
- TC-05 -> inferred (no AC) - negative (required field cleared), P2
- TC-06 -> `AC-04` - data (default choice), P3
- TC-07 -> `AC-03` - data (reason), P3
- TC-08 -> `AC-03` - data (reason), P3
- TC-09 -> `AC-03` - data (reason), P3
- TC-10 -> `AC-03` - data (reason), P3
- TC-11 -> inferred (no AC) - negative (details for "Faulty"), P3
- TC-12 -> inferred (no AC) - boundary (quantity above ordered), P3
- TC-13 -> inferred (no AC) - boundary (quantity below 1), P3

Manual-only: none. Every case places a real cash-on-delivery order and, when it passes, sends a real return request to the demo store.

## Open questions for the team

1. **Should the product fields be prefilled?** `AC-01` lists the customer and order fields; whether Product Name, Product Code and Quantity come from the order line was not captured. TC-04 needs the answer.
2. **Should "Product is opened" default to "Yes"?** A default of "Yes" can make customers claim an opened product by accident. TC-06 checks today's behaviour.
3. **Are details required for "Faulty, please supply details" and "Other, please supply details"?** The reason labels ask for details, but "Faulty or other details" has no required marker. TC-11 needs the answer.
4. **What quantities may a customer return?** The Quantity field accepts any value. Can a customer return more items than they ordered (TC-12), or "0" (TC-13)?
5. **Can a signed-in customer change the prefilled Order ID or E-Mail?** Both fields stay editable, so a customer could point the return at another order. Is there also a rule on returning the same item twice, or a time limit after the order (the home page advertises "30 Days Return")?

## Revision 2026-12-21

- Automated in `SpecFlowSeleniumTests/Features/returns.feature` (tags `@DRAFT-ORDERS-3 @TC-xx`); TC-04, TC-11, TC-12 and TC-13 are parked with `Assert.Ignore` on Open questions 1, 3 and 4.
- Observed for Open question 1 (still open): "Return Item" also prefills Product Name "iMac", Product Code "Product 14" and Quantity "1".
