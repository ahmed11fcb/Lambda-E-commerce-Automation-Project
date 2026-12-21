# Draft backlog: Orders & Returns (explored 2026-12-18)

Not in Jira yet (mcp-atlassian cannot connect: JIRA_URL unset). Create only after the connector works
and the user approves the named Epic and Stories.

Evidence: `TestRuns/DRAFT-ORDERS/20261218-explore/` (three runner runs, Chrome headed; made-up
`qa.orders.<n>@example.com` accounts; orders #45735 and #45736 placed with iMac, flat rate, cash on delivery).

Existing coverage checked: PRAC-27 (checkout) and E2E-TC-01 only check that a new order appears in the
history with the checkout Total. No existing story covers order details, Buy Again or returns.

---

## Epic: Orders & Returns

Everything a shopper does after placing an order: looking back at past orders, opening an order's
details, buying the same items again, and asking the store to take a product back. These pages are how
a customer checks what they paid and where an order stands, and how they start a return, so mistakes
here cost the store trust and support time.

---

## Story 1: View my order history

As a registered customer, I want to see a list of the orders I have placed, So that I can check what I bought, what it cost and where each order stands.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|A newly registered customer who has never placed an order is on My Account|The customer clicks "View your order history"|The "Orders" page shows "You have not made any previous orders!" and a "Continue" button.|
|`AC-02`|The customer has placed one order (one iMac, flat rate shipping, cash on delivery)|The customer opens the order history from My Account|The table shows one row with the Order ID (for example "#45735"), No. of Products "1", Status "Pending", Total "$178.00" (the checkout Total) and today's Date Added, followed by "Showing 1 to 1 of 1 (1 Pages)".|
|`AC-03`|The customer is on the order history with at least one order|The customer clicks the view (eye) button on an order row|The order details page for that order opens, with the breadcrumb "Account / Orders / Order #<id>".|
|`AC-04`|The customer is signed out|The customer opens Order History (footer "Order History" or header "My Orders")|The login page opens. *(Needs verification: after logging in, should the customer land on the order history? Header account links drop `customer_token`, see PRAC-111.)*|

## Story 2: View an order's details and buy it again

As a registered customer, I want to open one of my orders and see everything about it, So that I can check the address, methods and charges, and quickly buy the same items again.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The customer has placed an order shipped to "1 Test Street, Bristol, BS1 1AA, United Kingdom"|The customer opens that order's details|The page shows Invoice No. "TBC", the Order ID, the shipping address, Shipping Method "Flat Shipping Rate" and Payment Method "Cash On Delivery".|
|`AC-02`|The customer is on the details of an order for one iMac|The customer reads the product and totals table|The iMac line shows "Model: Product 14", Quantity 1, Price $170.00, Total $170.00, and the totals read Sub-Total $140.00, Flat Shipping Rate $5.00, Eco Tax (-2.00) $4.00, VAT (20%) $29.00, Total $178.00. *(Needs verification: the cart showed Eco Tax $2.00 for the same item; confirm the extra $2.00 is eco tax on shipping.)*|
|`AC-03`|The customer is on an order's details|The customer scrolls to "Order History"|A table lists Date Added, Comment and Status for each status change; a new order shows today's date and "Pending".|
|`AC-04`|The customer is on an order's details and the cart is empty|The customer clicks "Buy Again" on the iMac line|The page shows "Success: You have added iMac to your shopping cart!" and the cart contains iMac with quantity 1 and Total $170.00. *(Needs verification: what happens when the product is already in the cart or no longer available.)*|

## Story 3: Request a return for a product I bought

As a registered customer, I want to start a return from the order I bought the product in, So that I can send back a faulty or wrong item without retyping my order details.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The customer is on the details of an order for one iMac|The customer clicks "Return Item" on the iMac line|The "Returns" form opens with Order ID, Order Date, First Name, Last Name and E-Mail already filled from the order. *(Needs verification: whether Product Name, Product Code and Quantity are prefilled too.)*|
|`AC-02`|The customer is on the prefilled return form|The customer clicks "Submit" without choosing a Reason for Return|The form is not sent and shows "You must select a return product reason!".|
|`AC-03`|The customer is on the prefilled return form|The customer chooses "Dead On Arrival", sets "Product is opened" to "No", types a comment and clicks "Submit"|The "Returns" page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of your request."|
|`AC-04`|The customer opens the return form|The customer looks at "Product is opened"|"Yes" is already selected. *(Needs verification: should the customer have to choose, rather than default to "Yes"?)*|

## Story 4: Request a return without signing in

As a guest who bought without an account, I want to fill in a return form with my order and product details, So that I can return a product even though I have no account.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|A signed-out visitor|The visitor opens the return form (`index.php?route=account/returns.add`)|The "Returns" form shows "Please complete the form below to request an RMA number." with Order ID, Order Date, First Name, Last Name, E-Mail, Product Name, Product Code, Quantity, Reason for Return, Product is opened and details fields. *(Needs verification: how a guest is meant to reach it; the footer "Returns" link opens the login page.)*|
|`AC-02`|The visitor is on the empty return form|The visitor clicks "Submit"|The form shows "Order ID required!", "First Name must be between 1 and 32 characters!", "Last Name must be between 1 and 32 characters!", "E-Mail Address does not appear to be valid!", "Product Name must be greater than 3 and less than 255 characters!", "Product Model must be greater than 3 and less than 64 characters!" and "You must select a return product reason!".|
|`AC-03`|The visitor has filled every required field|The visitor types "not-an-email" in E-Mail and clicks "Submit"|The form is not sent and shows "E-Mail Address does not appear to be valid!" under E-Mail.|
|`AC-04`|The visitor has filled every field with made-up data and Order ID "999999999", which no order has|The visitor clicks "Submit"|The thank-you message from Story 3 `AC-03` is shown. *(Needs verification: should the store check that the order exists and matches the e-mail? Today it accepts any Order ID.)*|

## Story 5: Track my return requests

As a registered customer, I want to see the return requests I have made and their status, So that I know whether a return was accepted without contacting the store.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The customer is signed in and has submitted a return|The customer looks on My Account for their returns|My Account offers a link to the returns list. *(Needs verification: today neither the My Account page nor its sidebar has a Returns link.)*|
|`AC-02`|The customer is signed in|The customer clicks "Returns" in the footer's Customer Service column|The returns list opens and the customer stays signed in. *(Needs verification: today the login page opens with "Warning: Invalid token session. Please login again!" and the customer is signed out, the same pattern as PRAC-111.)*|
|`AC-03`|The customer has submitted a return and reached the returns list|The customer reads the list|Each return shows its return ID, status, date added and order ID. *(Needs verification: not observed, because the list could not be reached while signed in.)*|

---

## Findings to raise separately (not filed)

2026-12-21: the first is drafted as a comment on PRAC-111 (same defect), the second as draft bug `BugReports/DRAFT-ORDERS/BUG-02`. The 2026-12-21 test run added two more: the return form accepts a 1–2 character Product Name and Product Code (draft `BUG-03`), and the header "My Orders" link signs the customer out (added to the PRAC-111 comment).

- **Footer "Returns" signs the customer out.** It leads to the login page with "Warning: Invalid token
  session. Please login again!" (evidence `run-returns-link/X-01/03-returns-empty.png`, `03b-...`). It looks
  like PRAC-111/PRAC-112 (links without `customer_token`). Check whether it is a duplicate before filing.
- **No Returns entry in My Account.** The returns list can't be reached while signed in.
- **Guest returns accept any Order ID** (`999999999`). Needs a product decision before calling it a bug.
- **Empty Quantity is accepted** on the guest form with no message. Seen once, not checked on its own.

## Left out

- Pagination of the order list (needs more than one page of orders: not observed).
- Downloads, Reward Points and Transactions (separate account features).
- Invoice printing (Invoice No. shows "TBC"; no invoice link observed).
