# DRAFT-ORDERS-5 — Track my return requests

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Source: `Backlog/DRAFT-ORDERS-backlog.md`, Story 5. Rename this file and its tags to the Jira key once the story is created. |
| Epic | Orders & Returns (draft) |
| Status | Draft — written and reviewed 2026-12-21 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Product Returns |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 7 (3 from acceptance criteria, 4 inferred) |
| Automated in | Features/returns.feature (`@DRAFT-ORDERS-5`) |

> As a registered customer, I want to see the return requests I have made and their status, So that I know whether a return was accepted without contacting the store.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | The customer is signed in and has submitted a return | The customer looks on My Account for their returns | My Account offers a link to the returns list. *(Needs verification: today neither the My Account page nor its sidebar has a Returns link.)* |
| `AC-02` | The customer is signed in | The customer clicks "Returns" in the footer's Customer Service column | The returns list opens and the customer stays signed in. *(Needs verification: today the login page opens with "Warning: Invalid token session. Please login again!" and the customer is signed out, the same pattern as PRAC-111.)* |
| `AC-03` | The customer has submitted a return and reached the returns list | The customer reads the list | Each return shows its return ID, status, date added and order ID. *(Needs verification: not observed, because the list could not be reached while signed in.)* |

## Test data

Observed on the live store on 2026-12-18; evidence in `TestRuns/DRAFT-ORDERS/20261218-explore/`:
`run-returns-link/X-01/03a-account-sidebar.png` (My Account and its sidebar, no Returns link),
`run-returns-link/X-01/03-returns-empty.png` (footer "Returns" → login page with the token warning),
`run-returns-link/X-01/03b-account-menu-after-returns.png` (account menu shows "Login" / "Register" afterwards),
`returns-list-guest.png` (signed out: login page).

- **Account:** a fresh account `qa.orders.<random>@example.com`, as in `DRAFT-ORDERS-1` Test data.
- **"Has submitted a return"** means: one placed iMac order and one return request sent from it as in
  `DRAFT-ORDERS-3` TC-01.
- **My Account sidebar links seen:** My Account, Edit Account, Password, Address Book, Wish List,
  Notification, Order History, Transactions, Newsletter, Logout.
- **Warning text:** "Warning: Invalid token session. Please login again!"
- **Not tried yet:** opening `index.php?route=account/returns&customer_token=<token>` directly, with the token
  copied from the My Account address, might reach the list. Try it before marking TC-03, TC-05, TC-06 and
  TC-07 blocked; a direct address is not a way a customer would find the list, so TC-01 and TC-02 stay as they are.

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Keep the customer signed in when opening "Returns" from the footer | P1 |
| TC-02 | Offer a link to the returns list on My Account | P1 |
| TC-03 | List a submitted return with its ID, status, date and order ID | P2 |
| TC-04 | Send a signed-out visitor to the login page from "Returns" | P2 |
| TC-05 | Hide another customer's return from a signed-in customer | P2 |
| TC-06 | Show the empty returns list to a customer with no returns | P3 |
| TC-07 | Open a return's details from the returns list | P3 |

---

## Test cases

### TC-01 — Keep the customer signed in when opening "Returns" from the footer

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Product Returns |
| **Summary** | Keep the customer signed in when opening "Returns" from the footer |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in; user is on My Account |

**Steps:**

1. Scroll to the footer
2. Click "Returns" in the "Customer Service" column

**Expected Result:**

The returns list page opens and the customer is still signed in; "Warning: Invalid token session. Please login again!" is not shown.

*Fails on 2026-12-18: the "Account Login" page opens with "Warning: Invalid token session. Please login again!" and the account menu then offers "Login" and "Register". Same defect as PRAC-111: drafted as a comment on PRAC-111 (`BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md`), not a new bug.*

### TC-02 — Offer a link to the returns list on My Account

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Product Returns |
| **Summary** | Offer a link to the returns list on My Account |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in; user is on My Account |

**Steps:**

1. Look through the "My Account" and "My Orders" sections and the sidebar

**Expected Result:**

The page offers a link to the customer's returns (the wording is Open question 1).

*Fails on 2026-12-18: "My Orders" offers only "View your order history" and "Your Transactions", and the sidebar has no Returns link (`run-returns-link/X-01/03a-account-sidebar.png`). Draft bug `BugReports/DRAFT-ORDERS/BUG-02`; replace it with the Jira key once filed.*

### TC-03 — List a submitted return with its ID, status, date and order ID

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Product Returns |
| **Summary** | List a submitted return with its ID, status, date and order ID |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has submitted one return for its iMac order; the Order ID was noted; user is on the returns list |

**Steps:**

1. Read the returns list

**Expected Result:**

One row shows a return ID, a status, today's date as the date added and the noted Order ID. The status a new return should have is Open question 2.

*Blocked: the returns list can't be reached while signed in (TC-01, TC-02).*

### TC-04 — Send a signed-out visitor to the login page from "Returns"

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Product Returns |
| **Summary** | Send a signed-out visitor to the login page from "Returns" |
| **Preconditions** | User is signed out and on the store home page |

**Steps:**

1. Scroll to the footer
2. Click "Returns" in the "Customer Service" column

**Expected Result:**

The "Account Login" page opens; no returns list is shown.

*Passes on 2026-12-18. If the team decides the footer link should open the guest return form instead (`DRAFT-ORDERS-4` Open question 2), this case changes.*

### TC-05 — Hide another customer's return from a signed-in customer

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Product Returns |
| **Summary** | Hide another customer's return from a signed-in customer |
| **Preconditions** | Account A `qa.orders.a.<random>@example.com` has submitted one return and its return ID was noted; a second fresh account B `qa.orders.b.<random>@example.com` with no returns is signed in; user is on B's My Account page, whose address carries B's `customer_token` |

**Steps:**

1. Open `index.php?route=account/returns.info&return_id=<A's return ID>&customer_token=<B's token>`

**Expected Result:**

Account A's return is not shown: none of A's name, order ID, product or reason appear on the page.

*Not run; A's return ID can only be read from the returns list (see the Test data note). Story 2 checks the same for orders (`DRAFT-ORDERS-2` TC-07).*

### TC-06 — Show the empty returns list to a customer with no returns

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Product Returns |
| **Summary** | Show the empty returns list to a customer with no returns |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` with no returns is signed in; user is on My Account |

**Steps:**

1. Open the returns list (no link reaches it while signed in today; see TC-01, TC-02 and the Test data note)

**Expected Result:**

The list shows an empty message and no return rows. The exact text is Open question 3.

*Blocked: the returns list can't be reached while signed in (TC-01, TC-02).*

### TC-07 — Open a return's details from the returns list

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Product Returns |
| **Summary** | Open a return's details from the returns list |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has submitted one return for its iMac order with reason "Dead On Arrival"; user is on the returns list |

**Steps:**

1. Click the view button on the return's row

**Expected Result:**

The return details page opens and shows the product "iMac", the reason "Dead On Arrival" and the return's Order ID.

*Blocked: the returns list can't be reached while signed in. Which details the page should show is Open question 4.*

---

## Traceability

- TC-01 -> `AC-02` - happy path (footer link keeps the session), P1
- TC-02 -> `AC-01` - happy path (link on My Account), P1
- TC-03 -> `AC-03` - happy path (list row), P2
- TC-04 -> inferred (no AC) - negative (signed out), P2
- TC-05 -> inferred (no AC) - negative / security (another customer's return), P2
- TC-06 -> inferred (no AC) - data (empty state), P3
- TC-07 -> inferred (no AC) - happy path (return details), P3

Manual-only: none. TC-03 and TC-07 send a real return request to the demo store.

## Open questions for the team

1. **Where on My Account should the returns link be, and what should it say?** Neither the page nor the sidebar has one today (TC-02).
2. **What status should a new return have?** Not observed (TC-03).
3. **What should the empty returns list say?** Not observed (TC-06).
4. **What should a return's details page show?** Not observed (TC-07); the story names only the list.

## Revision 2026-12-21

- **The returns list can be reached by its address.** The Test data note asked to try `index.php?route=account/returns&customer_token=<token>` before marking cases blocked. It works: the list opens and the customer stays signed in. TC-03, TC-05, TC-06 and TC-07 are therefore runnable this way (a customer still has no link to it: TC-01 and TC-02 stay as they are). Their steps "user is on the returns list" / "Open the returns list" are done by that address.
- Observed (the open questions stay open): a new return's status is "Awaiting Products" (Open question 2); the empty list reads "You have not made any previous returns!" (Open question 3); the return details show Return ID, Date Added, Order ID, Order Date, Product / Model / Quantity, Reason for Return, Opened, Action and Comment (Open question 4); another customer's return opened with one's own token shows "The page you requested cannot be found!".
- Automated in `SpecFlowSeleniumTests/Features/returns.feature` (tags `@DRAFT-ORDERS-5 @TC-xx`). TC-01 and TC-02 are expected to fail (PRAC-111 draft comment; draft BUG-02).
