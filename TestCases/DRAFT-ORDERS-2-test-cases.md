# DRAFT-ORDERS-2 — View an order's details and buy it again

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Source: `Backlog/DRAFT-ORDERS-backlog.md`, Story 2. Rename this file and its tags to the Jira key once the story is created. |
| Epic | Orders & Returns (draft) |
| Status | Draft — written and reviewed 2026-12-21 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Order Details |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 11 (7 from acceptance criteria, 4 inferred) |
| Automated in | Features/orders.feature (`@DRAFT-ORDERS-2`) |

> As a registered customer, I want to open one of my orders and see everything about it, So that I can check the address, methods and charges, and quickly buy the same items again.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | The customer has placed an order shipped to "1 Test Street, Bristol, BS1 1AA, United Kingdom" | The customer opens that order's details | The page shows Invoice No. "TBC", the Order ID, the shipping address, Shipping Method "Flat Shipping Rate" and Payment Method "Cash On Delivery". |
| `AC-02` | The customer is on the details of an order for one iMac | The customer reads the product and totals table | The iMac line shows "Model: Product 14", Quantity 1, Price $170.00, Total $170.00, and the totals read Sub-Total $140.00, Flat Shipping Rate $5.00, Eco Tax (-2.00) $4.00, VAT (20%) $29.00, Total $178.00. *(Needs verification: the cart showed Eco Tax $2.00 for the same item; confirm the extra $2.00 is eco tax on shipping.)* |
| `AC-03` | The customer is on an order's details | The customer scrolls to "Order History" | A table lists Date Added, Comment and Status for each status change; a new order shows today's date and "Pending". |
| `AC-04` | The customer is on an order's details and the cart is empty | The customer clicks "Buy Again" on the iMac line | The page shows "Success: You have added iMac to your shopping cart!" and the cart contains iMac with quantity 1 and Total $170.00. *(Needs verification: what happens when the product is already in the cart or no longer available.)* |

## Test data

Observed on the live store on 2026-12-18 (orders #45735 and #45736); evidence in
`TestRuns/DRAFT-ORDERS/20261218-explore/run-order-details-and-guest-form/X-02/`
(`07-order-info.png`, `12-order-info-products.png`, `14-order-info-end.png`, `16-cart-after-buy-again.png`).

- **Account and order:** as in `DRAFT-ORDERS-1` Test data: a fresh `qa.orders.<random>@example.com`
  account ("Qa Orders") with one iMac order shipped to "1 Test Street", "Bristol", "BS1 1AA",
  "United Kingdom", region "Bristol", with "Flat Shipping Rate" and "Cash On Delivery".
- **Opening the details:** My Account → "View your order history" → the view (eye) button on the order
  row. Reach My Account through a link that keeps the session (PRAC-111).
- **Expected order details:**

  | Part | Value |
  |---|---|
  | Invoice No. | TBC |
  | Shipping Address | Qa Orders / 1 Test Street / Bristol, Bristol BS1 1AA / United Kingdom |
  | Shipping Method | Flat Shipping Rate |
  | Payment Method | Cash On Delivery |
  | iMac line | Model: Product 14, Quantity 1, Price $170.00, Total $170.00 |
  | Totals | Sub-Total $140.00, Flat Shipping Rate $5.00, Eco Tax (-2.00) $4.00, VAT (20%) $29.00, Total $178.00 |
  | Order History | today's date (DD/MM/YYYY), empty Comment, Status "Pending" |

- **Order of two iMacs** (TC-11): the same checkout with quantity 2 on the cart page before checking out.

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Show the ordered product line with model, quantity, price and total | P1 |
| TC-02 | Show the order totals that add up to the checkout Total | P1 |
| TC-03 | Add the ordered product to an empty cart with "Buy Again" | P1 |
| TC-04 | Show the shipping address the order was sent to | P2 |
| TC-05 | Show the shipping and payment methods chosen at checkout | P2 |
| TC-06 | Show the new order's status history | P2 |
| TC-07 | Hide another customer's order from a signed-in customer | P2 |
| TC-08 | Send a signed-out visitor to the login page from an order's details address | P2 |
| TC-09 | Show the Order ID and the "TBC" invoice number | P3 |
| TC-10 | Add the product again with "Buy Again" when it is already in the cart | P3 |
| TC-11 | Show quantity 2 and its line total for an order of two iMacs | P3 |

---

## Test cases

### TC-01 — Show the ordered product line with model, quantity, price and total

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Order Details |
| **Summary** | Show the ordered product line with model, quantity, price and total |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The product table has one line: "iMac", "Model: Product 14", Quantity "1", Price "$170.00", Total "$170.00".

*Passes on 2026-12-18.*

### TC-02 — Show the order totals that add up to the checkout Total

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Order Details |
| **Summary** | Show the order totals that add up to the checkout Total |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row
2. Scroll to the totals under the product table

**Expected Result:**

The totals read Sub-Total "$140.00", Flat Shipping Rate "$5.00", Eco Tax (-2.00) "$4.00", VAT (20%) "$29.00" and Total "$178.00".

*Passes on 2026-12-18. The Eco Tax value is Open question 1.*

### TC-03 — Add the ordered product to an empty cart with "Buy Again"

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Order Details |
| **Summary** | Add the ordered product to an empty cart with "Buy Again" |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in, has one placed iMac order and an empty cart; user is on that order's details page |

**Steps:**

1. Click "Buy Again" on the iMac line
2. Open the cart page (`index.php?route=checkout/cart`; the header has no cart summary, PRAC-107)

**Expected Result:**

1. After step 1 the page shows "Success: You have added iMac to your shopping cart!".
2. The cart has one line, iMac with quantity "1", and the Total reads "$170.00".

*Passes on 2026-12-18 (`X-02/15-after-buy-again.png`, `X-02/16-cart-after-buy-again.png`).*

### TC-04 — Show the shipping address the order was sent to

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Order Details |
| **Summary** | Show the shipping address the order was sent to |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order shipped to the Test data address; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The "Shipping Address" box reads "Qa Orders", "1 Test Street", "Bristol, Bristol BS1 1AA", "United Kingdom".

*Passes on 2026-12-18.*

### TC-05 — Show the shipping and payment methods chosen at checkout

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Order Details |
| **Summary** | Show the shipping and payment methods chosen at checkout |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The "Shipping Method" box reads "Flat Shipping Rate" and the "Payment Method" box reads "Cash On Delivery".

*Passes on 2026-12-18.*

### TC-06 — Show the new order's status history

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Order Details |
| **Summary** | Show the new order's status history |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and placed one iMac order today; user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row
2. Scroll to "Order History"

**Expected Result:**

The "Order History" table has the columns Date Added, Comment and Status, and one row: today's date as DD/MM/YYYY, an empty Comment and Status "Pending".

*Passes on 2026-12-18.*

### TC-07 — Hide another customer's order from a signed-in customer

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Order Details |
| **Summary** | Hide another customer's order from a signed-in customer |
| **Preconditions** | Account A `qa.orders.a.<random>@example.com` has one placed iMac order and its Order ID was noted; a second fresh account B `qa.orders.b.<random>@example.com` with no orders is signed in; user is on B's My Account page, whose address carries B's `customer_token` |

**Steps:**

1. Open `index.php?route=account/order.info&order_id=<A's Order ID>&customer_token=<B's token>`

**Expected Result:**

Account A's order is not shown: none of A's shipping address, products or totals appear on the page. The exact message is Open question 3.

*Not run. Added because order details show a customer's address; checks that one customer can't read another's order.*

### TC-08 — Send a signed-out visitor to the login page from an order's details address

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Order Details |
| **Summary** | Send a signed-out visitor to the login page from an order's details address |
| **Preconditions** | An account `qa.orders.<random>@example.com` has one placed iMac order and its Order ID was noted; user is signed out |

**Steps:**

1. Open `index.php?route=account/order.info&order_id=<the noted Order ID>`

**Expected Result:**

The "Account Login" page opens; none of the order's address, products or totals appear.

*Not run. Added because order details show the customer's address.*

### TC-09 — Show the Order ID and the "TBC" invoice number

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Order Details |
| **Summary** | Show the Order ID and the "TBC" invoice number |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed iMac order; user is on the order history page; the row's Order ID was noted |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The "Invoice No." box reads "TBC" and the "Order ID" box shows the noted Order ID without "#".

*Passes on 2026-12-18 ("45736").*

### TC-10 — Add the product again with "Buy Again" when it is already in the cart

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Order Details |
| **Summary** | Add the product again with "Buy Again" when it is already in the cart |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in, has one placed iMac order, and has one iMac in the cart; user is on that order's details page |

**Steps:**

1. Click "Buy Again" on the iMac line
2. Open the cart page (`index.php?route=checkout/cart`)

**Expected Result:**

See Open question 2: whether the iMac quantity becomes 2 (Total $340.00) or stays 1 is not agreed.

*Not run; blocked by Open question 2.*

### TC-11 — Show quantity 2 and its line total for an order of two iMacs

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Order Details |
| **Summary** | Show quantity 2 and its line total for an order of two iMacs |
| **Preconditions** | A fresh account `qa.orders.<random>@example.com` is signed in and has one placed order for two iMacs (see Test data); user is on the order history page |

**Steps:**

1. Click the view (eye) button on the order row

**Expected Result:**

The product table has one line: "iMac", Quantity "2", Price "$170.00", Total "$340.00".

*Not run. Every other case uses quantity 1. What "Buy Again" adds for this order is Open question 2.*

---

## Traceability

- TC-01 -> `AC-02` - happy path (product line), P1
- TC-02 -> `AC-02` - happy path (totals), P1
- TC-03 -> `AC-04` - happy path (Buy Again), P1
- TC-04 -> `AC-01` - happy path (address), P2
- TC-05 -> `AC-01` - happy path (methods), P2
- TC-06 -> `AC-03` - happy path (status history), P2
- TC-07 -> inferred (no AC) - negative / security (another customer's order), P2
- TC-08 -> inferred (no AC) - negative / security (signed out), P2
- TC-09 -> `AC-01` - data (Order ID and invoice), P3
- TC-10 -> inferred (no AC) - state (product already in the cart), P3
- TC-11 -> inferred (no AC) - data (quantity 2), P3

Manual-only: none. Every case except TC-07's second account places a real cash-on-delivery order on the demo store.

## Open questions for the team

1. **Is Eco Tax $4.00 right on the order?** The cart showed Eco Tax (-2.00) $2.00 for the same iMac, and the order shows $4.00 (and VAT $29.00 instead of $28.00). If the extra $2.00 is eco tax on the $5.00 flat-rate shipping, TC-02 is right as written; if not, it is a bug and TC-02's expected values change.
2. **What should "Buy Again" do when the product is already in the cart or can no longer be bought?** With an empty cart it adds the product and shows "Success: You have added iMac to your shopping cart!" (TC-03). Whether a second click raises the quantity to 2 (TC-10) and what happens for a product that can't be bought are not agreed.
3. **What should a customer see when opening someone else's order?** TC-07 only checks that the other order's details stay hidden; the message (for example "Order not found" or a redirect to the order list) is not agreed.
4. **Can `AC-03`'s "each status change" be tested?** A new order has one status row; later changes are made in the store admin, which testers don't have. TC-06 checks only the new order's row. Either limit `AC-03` to a new order or give testers a way to change an order's status.

## Revision 2026-12-21

- Automated in `SpecFlowSeleniumTests/Features/orders.feature` (tags `@DRAFT-ORDERS-2 @TC-xx`); TC-10 is parked with `Assert.Ignore` on Open question 2.
- TC-07 observed: another customer's order, opened with the signed-in customer's own `customer_token`, shows "The page you requested cannot be found!" and none of the order's details. The exact message is still Open question 3; the scenario checks only that the details stay hidden.
