# DRAFT-ORDERS-1 — View my order history

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Source: `Backlog/DRAFT-ORDERS-backlog.md`, Story 1. Rename this file and its tags to the Jira key once the story is created. |
| Epic | Orders & Returns (draft) |
| Status | Draft — written and reviewed 2026-12-21 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Order History |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 10 (8 from acceptance criteria, 2 inferred) |
| Automated in | Features/orders.feature (`@DRAFT-ORDERS-1`) |

> As a registered customer, I want to see a list of the orders I have placed, So that I can check what I bought, what it cost and where each order stands.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | A newly registered customer who has never placed an order is on My Account | The customer clicks "View your order history" | The "Orders" page shows "You have not made any previous orders!" and a "Continue" button. |
| `AC-02` | The customer has placed one order (one iMac, flat rate shipping, cash on delivery) | The customer opens the order history from My Account | The table shows one row with the Order ID (for example "#45735"), No. of Products "1", Status "Pending", Total "$178.00" (the checkout Total) and today's Date Added, followed by "Showing 1 to 1 of 1 (1 Pages)". |
| `AC-03` | The customer is on the order history with at least one order | The customer clicks the view (eye) button on an order row | The order details page for that order opens, with the breadcrumb "Account / Orders / Order #<id>". |
| `AC-04` | The customer is signed out | The customer opens Order History (footer "Order History" or header "My Orders") | The login page opens. *(Needs verification: after logging in, should the customer land on the order history? Header account links drop `customer_token`, see PRAC-111.)* |

## Test data

Observed on the live store on 2026-12-18; evidence in `TestRuns/DRAFT-ORDERS/20261218-explore/`
(`run-order-and-return/X-01/02-order-history-empty.png`, `06-order-history-one.png`, `07-order-info.png`).

- **Account:** a fresh account `qa.orders.<random>@example.com`, first name "Qa", last name "Orders",
  password "Qa-Orders-2026!", registered through `index.php?route=account/register`.
- **"One placed order"** means: one iMac (product 41) bought at checkout with a new shipping address
  "1 Test Street", "Bristol", postcode "BS1 1AA", country "United Kingdom", region "Bristol",
  "Flat Shipping Rate" and "Cash On Delivery". Its checkout Total is $178.00
  ($140.00 + $5.00 shipping + $4.00 Eco Tax + $29.00 VAT).
- **Reaching My Account:** use a link that keeps the session, such as "Continue" on the registration
  success page or "my account" on the order confirmation page. The header account menu links drop
  `customer_token` and sign the customer out (PRAC-111), so they are not used to open My Account.
- **Dates:** "today's date" is the date the case is run, shown as DD/MM/YYYY (for example "18/12/2026").

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | List a placed order with its ID, product count, status and checkout total | P1 |
| TC-02 | Open an order's details from the order history | P1 |
| TC-03 | Show the empty message to a customer who has never ordered | P2 |
| TC-04 | Send a signed-out customer to the login page from Order History | P2 |
| TC-05 | Send a signed-out customer to the login page from the header "My Orders" | P2 |
| TC-06 | Keep a signed-in customer signed in when opening the header "My Orders" | P2 |
| TC-07 | Show the page summary for exactly one order | P3 |
| TC-08 | Show the order date in the Date Added column | P3 |
| TC-09 | List both orders when the customer has placed two | P3 |
| TC-10 | Return to the order history after logging in from the redirect | P3 |

---

## Test cases

### TC-01 — List a placed order with its ID, product count, status and checkout total

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Order History |
| **Summary** | List a placed order with its ID, product count, status and checkout total |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order (see Test data); its Order ID was noted from the order details; user is on My Account |

**Steps:**

1. Click "View your order history"

**Expected Result:**

The "Orders" table has one row showing the noted Order ID with "#" in front, No. of Products "1", Status "Pending" and Total "$178.00".

*Passes on 2026-12-18 (order #45735).*

### TC-02 — Open an order's details from the order history

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Order History |
| **Summary** | Open an order's details from the order history |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The order details page opens and its breadcrumb reads "Account / Orders / Order #<the row's Order ID>".

*Passes on 2026-12-18 ("Order #45735").*

### TC-03 — Show the empty message to a customer who has never ordered

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Order History |
| **Summary** | Show the empty message to a customer who has never ordered |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` with no orders is signed in; user is on My Account |

**Steps:**

1. Click "View your order history"

**Expected Result:**

The "Orders" page shows "You have not made any previous orders!" and a "Continue" button, and no order table.

*Passes on 2026-12-18.*

### TC-04 — Send a signed-out customer to the login page from Order History

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Order History |
| **Summary** | Send a signed-out customer to the login page from Order History |
| **Preconditions** | User is signed out and on the store home page |

**Steps:**

1. Scroll to the footer
2. Click "Order History" in the "My Account" column

**Expected Result:**

The "Account Login" page opens with the "Returning Customer" form; no order list is shown.

*Not run through the footer link. On 2026-12-18 opening the link's address, `index.php?route=account/order`, while signed out showed the login page (checked with `TestCaseRunner inspect`; no screenshot kept).*

### TC-05 — Send a signed-out customer to the login page from the header "My Orders"

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Order History |
| **Summary** | Send a signed-out customer to the login page from the header "My Orders" |
| **Preconditions** | User is signed out and on the store home page |

**Steps:**

1. Open the "My account" menu in the header
2. Click "My Orders"

**Expected Result:**

The "Account Login" page opens with the "Returning Customer" form; no order list is shown.

*Not run. `AC-04` names both the footer link (TC-04) and this header link.*

### TC-06 — Keep a signed-in customer signed in when opening the header "My Orders"

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Order History |
| **Summary** | Keep a signed-in customer signed in when opening the header "My Orders" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on the store home page |

**Steps:**

1. Open the "My account" menu in the header
2. Click "My Orders"

**Expected Result:**

The "Orders" page opens and lists the customer's order; the customer is still signed in.

*Not run. Expected to fail: the header account links drop `customer_token` and sign the customer out (PRAC-111). If it fails, check whether PRAC-111 already covers "My Orders" before filing.* *2026-12-21 run: failed as expected; added to the PRAC-111 draft comment (`BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md`).*

### TC-07 — Show the page summary for exactly one order

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Order History |
| **Summary** | Show the page summary for exactly one order |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order; user is on My Account |

**Steps:**

1. Click "View your order history"

**Expected Result:**

Below the table the page reads "Showing 1 to 1 of 1 (1 Pages)" and no page links are shown.

*Passes on 2026-12-18.*

### TC-08 — Show the order date in the Date Added column

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Order History |
| **Summary** | Show the order date in the Date Added column |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and placed one order today; user is on My Account |

**Steps:**

1. Click "View your order history"

**Expected Result:**

The order row's Date Added is today's date as DD/MM/YYYY.

*Passes on 2026-12-18 ("18/12/2026").*

### TC-09 — List both orders when the customer has placed two

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Order History |
| **Summary** | List both orders when the customer has placed two |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has placed two orders as in Test data; both Order IDs were noted; user is on My Account |

**Steps:**

1. Click "View your order history"

**Expected Result:**

1. The table has two rows, one for each noted Order ID, each with Status "Pending" and Total "$178.00".
2. Below the table the page reads "Showing 1 to 2 of 2 (1 Pages)".

*Not run. The order of the two rows is Open question 2.*

### TC-10 — Return to the order history after logging in from the redirect

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Order History |
| **Summary** | Return to the order history after logging in from the redirect |
| **Preconditions** | An account `qa.orders.<random>@example.com` with one placed order exists; user is signed out and on the store home page |

**Steps:**

1. Click "Order History" in the footer's "My Account" column
2. Enter the account's e-mail in "E-Mail Address"
3. Enter "Qa-Orders-2026!" in "Password"
4. Click "Login"

**Expected Result:**

See Open question 1: the page the customer should land on is not agreed.

*Not run; blocked by Open question 1.*

---

## Traceability

- TC-01 -> `AC-02` - happy path, P1
- TC-02 -> `AC-03` - happy path, P1
- TC-03 -> `AC-01` - happy path (empty state), P2
- TC-04 -> `AC-04` - negative (signed out), P2
- TC-05 -> `AC-04` - negative (signed out, header link), P2
- TC-06 -> inferred (no AC) - state (session kept, header link), P2
- TC-07 -> `AC-02` - boundary (exactly one order, one page), P3
- TC-08 -> `AC-02` - data (date column), P3
- TC-09 -> inferred (no AC) - boundary (more than one order), P3
- TC-10 -> `AC-04` - state (after login), P3

Manual-only: none. TC-01, TC-02 and TC-07 to TC-09 place real cash-on-delivery orders on the public demo store, as the `@E2E` scenarios already do.

## Open questions for the team

1. **Where should a customer land after logging in from Order History?** `AC-04` only says the login page opens. Should the customer then see the order history, or My Account? TC-10 needs the answer.
2. **In what order are orders listed?** Newest first is usual but was not observed (each account had one order). TC-09 only checks that both rows are there.
3. **How many orders make a page?** Paging was not observed. Once agreed, add cases for the first page, the last page and exactly one full page.

## Revision 2026-12-21

- Automated in `SpecFlowSeleniumTests/Features/orders.feature` (tags `@DRAFT-ORDERS-1 @TC-xx`); TC-10 is parked with `Assert.Ignore` on Open question 1.
- Observed while preparing the automation (not a change to any expected result): with two orders the list showed the newer order first (#45936 above #45935). Open question 2 is still open, so TC-09 does not check the order of the rows.
- The header "My Orders" link's address is `index.php?route=account/order`, with no `customer_token` (read from the live menu).
