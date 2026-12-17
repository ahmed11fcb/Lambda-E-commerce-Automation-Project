# E2E — End-to-end shopper journeys

| | |
|---|---|
| Story | none — these journeys cross several stories and no single PRAC story owns them (Open question 1) |
| Stories crossed | PRAC-28 (registration), PRAC-1 (search), PRAC-2 (category browsing), PRAC-3 (product page), PRAC-22 (compare), PRAC-26 (cart), PRAC-27 (cart → checkout), PRAC-29 (account / order history), PRAC-30 (wishlist) |
| Status | Draft — for review |
| Feature | End-to-end Purchase |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 3 (all inferred — no acceptance criterion covers placing an order, Open question 2) |
| Automated in | `SpecFlowSeleniumTests/Features/e2e.feature` (`@E2E @E2E-TC-01` … `@E2E-TC-03`) |

> As a shopper, I want to find products, put them in my cart and place an order, as a registered
> customer or as a guest, So that I can buy what I need from the store from start to finish.
>
> *(Written for this file — not from Jira. See Open question 1.)*

The case ids are `E2E-TC-01` … `E2E-TC-03`, so a story filter such as `TestCategory=TC-01` never
picks them up. Every expected result below was observed on the live store on 2026-12-16 with
TestCaseRunner (`inspect` and `run`), placing real orders on the public demo store with made-up
`@example.com` data. Where the observed behaviour is not backed by an acceptance criterion it is
listed under the open questions.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` — **product_id=41** | the product bought in all three journeys | yes — 2026-12-16: product page h1 "iMac", price $170.00 (Sub-Total $140.00 ex tax), no required options, a "Flat Shipping Rate" and "Cash On Delivery" are offered at checkout |
| `iMac` (keyword) | the search term in `E2E-TC-01` | yes — 2026-12-16: the results list a tile titled "iMac" that opens product_id=41 |
| `Laptops` — **path=18** | the category browsed in `E2E-TC-02` | yes — 2026-12-16: "iMac" is on the first page of the listing; its title link opens the product page |
| `MacBook` — **product_id=43** | the second product compared in `E2E-TC-03` (compared only, never bought) | yes — product page has "Compare this Product"; it is offered **no payment method** at checkout (Open question 3) |
| `2` | the quantity typed into the iMac cart line before "Update" (`E2E-TC-01`) | yes — 2026-12-16: the checkout order summary then shows quantity 2 |
| a fresh account — First Name "QA", Last Name "Wishlist", e-mail `qa.wishlist.<random>@example.com`, password `QaSpecflow#2026` | the registered shopper in `E2E-TC-01` and `E2E-TC-03` (the data of the shared registration step "user is logged in to the website") | none needed — registered at `index.php?route=account/register`; the form has no Telephone or Password Confirm field (PRAC-108, PRAC-109), which does not stop registration |
| guest — First Name "Qa", Last Name "Guest", e-mail `qa.e2e.guest.<random>@example.com` | the guest in `E2E-TC-02` | none needed — test input |
| shipping address — recipient "Qa Journey" (registered shopper only), Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol" | the made-up delivery address in all three journeys | yes — accepted 2026-12-16 |
| `Flat Shipping Rate - $8.00` | the shipping method chosen | yes — the only shipping method offered for iMac to this address (2026-12-16); see Open question 4 for the amount |
| `Cash On Delivery` | the payment method chosen | yes — the only payment method offered for iMac (2026-12-16) |
| `Success: Your guest account information has been saved!` | the answer to "Continue" on the guest details (`E2E-TC-02`) | yes — 2026-12-16 |
| `Success: You have changed shipping address!` | the answer to "Continue" on a registered shopper's new shipping address | yes — 2026-12-16 |
| `Your order has been placed!` | the order confirmation heading (`route=checkout/success`) | yes — 2026-12-16, for a guest and for a registered shopper |
| `Orders` | heading of the Order History page (`route=account/order` with `customer_token`) | yes — 2026-12-16: one row per order — Order ID, No. of Products, Status, Total, Date Added, View |
| `Your shopping cart is empty!` | cart page after the order (`E2E-TC-02`, `E2E-TC-03`) | yes — 2026-12-16, after a guest order |

## Index

| ID | Summary | Priority |
|---|---|---|
| E2E-TC-01 | Register, search, adjust the cart, place an order and find it in the order history | P1 |
| E2E-TC-02 | Browse a category, check out as a guest and place an order | P1 |
| E2E-TC-03 | Compare products, buy one from the wishlist and place an order | P2 |

---

## Test cases

### E2E-TC-01 — Register, search, adjust the cart, place an order and find it in the order history

| | |
|---|---|
| **ID** | E2E-TC-01 |
| **Feature** | End-to-end Purchase |
| **Summary** | Register, search, adjust the cart, place an order and find it in the order history |
| **Preconditions** | Fresh browser session on the store home page, signed out, empty cart |

**Steps:**

1. Open the Register Account page (`index.php?route=account/register`)
2. Enter "QA" as First Name, "Wishlist" as Last Name, a new `qa.wishlist.<random>@example.com` as E-Mail and "QaSpecflow#2026" as Password
3. Turn on the Privacy Policy switch
4. Click "Continue"
5. Type "iMac" in the header search box
6. Click "Search"
7. Click the "iMac" result title
8. Click "Add to Cart"
9. Open the cart page (`index.php?route=checkout/cart`)
10. Change the "iMac" line's quantity to "2"
11. Click that line's "Update"
12. Click "Checkout"
13. Fill the shipping address: First Name "Qa", Last Name "Journey", Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol"
14. Click "Continue" under the shipping address
15. Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue"
16. Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue"
17. Note the order summary's "Total"
18. Click "Confirm Order"
19. Click the "my account" link on the confirmation page
20. Click "Order History" in the account column

**Expected Result:**

1. Step 4: "Your Account Has Been Created!" is shown and the shopper is signed in.
2. Step 7: the "iMac" product page opens (heading "iMac").
3. Step 11: the cart line reads quantity "2".
4. Step 14: "Success: You have changed shipping address!" is shown.
5. Step 16: Shipping Method reads "Flat Shipping Rate - $8.00", Payment Method reads "Cash On Delivery", and the order summary lists "iMac" at quantity 2.
6. Step 18: the page heading reads "Your order has been placed!".
7. Step 20: the "Orders" page opens with `customer_token` in the URL (still signed in) and lists exactly one order, whose Total equals the Total noted in step 17 ($348.00 on 2026-12-16).

### E2E-TC-02 — Browse a category, check out as a guest and place an order

| | |
|---|---|
| **ID** | E2E-TC-02 |
| **Feature** | End-to-end Purchase |
| **Summary** | Browse a category, check out as a guest and place an order |
| **Preconditions** | Fresh browser session on the store home page, signed out, empty cart |

**Steps:**

1. Open the "Laptops" category page (`index.php?route=product/category&path=18`)
2. Click the "iMac" tile title
3. Click "Add to Cart"
4. Open the cart page
5. Click "Checkout"
6. Select "Guest Checkout"
7. Enter "Qa" as First Name, "Guest" as Last Name and a new `qa.e2e.guest.<random>@example.com` as E-Mail
8. Fill the shipping address: Address 1 "1 Test Street", City "Bristol", Post Code "BS1 1AA", Country "United Kingdom", Region / State "Bristol"
9. Click "Continue" under the guest details
10. Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue"
11. Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue"
12. Click "Confirm Order"
13. Open the cart page

**Expected Result:**

1. Step 2: the "iMac" product page opens (heading "iMac").
2. Step 3: a "Success: You have added iMac to your shopping cart!" notification is shown.
3. Step 9: "Success: Your guest account information has been saved!" is shown.
4. Step 11: Shipping Method reads "Flat Shipping Rate - $8.00" and Payment Method reads "Cash On Delivery".
5. Step 12: the page heading reads "Your order has been placed!".
6. Step 13: the cart page shows "Your shopping cart is empty!".

### E2E-TC-03 — Compare products, buy one from the wishlist and place an order

| | |
|---|---|
| **ID** | E2E-TC-03 |
| **Feature** | End-to-end Purchase |
| **Summary** | Compare products, buy one from the wishlist and place an order |
| **Preconditions** | A freshly registered account, signed in (Register as in `E2E-TC-01` steps 1–4); empty cart and empty compare list |

**Steps:**

1. Open the "iMac" product page (`index.php?route=product/product&product_id=41`)
2. Click "Compare this Product"
3. Open the "MacBook" product page (`product_id=43`)
4. Click "Compare this Product"
5. Open the comparison page (`index.php?route=product/compare`)
6. Open the "iMac" product page
7. Click "Add to Wish List"
8. Open the Wishlist page through the "Wish List" link in the notification (it carries `customer_token`; not the header heart icon — PRAC-111)
9. Click "Add to Cart" on the "iMac" row
10. Open the cart page
11. Click "Checkout"
12. Fill the shipping address as in `E2E-TC-01` step 13
13. Click "Continue" under the shipping address
14. Click "Choose" next to Shipping Method, select "Flat Shipping Rate" and click "Continue"
15. Click "Choose" next to Payment Method, select "Cash On Delivery" and click "Continue"
16. Click "Confirm Order"
17. Open the cart page

**Expected Result:**

1. Steps 2 and 4: "Success: You have added iMac to your product comparison!" and "Success: You have added MacBook to your product comparison!" are shown.
2. Step 5: the "Product Comparison" table lists exactly "iMac" and "MacBook".
3. Step 7: "Success: You have added iMac to your wish list!" is shown.
4. Step 9: "Success: You have added iMac to your shopping cart!" is shown and the shopper is still signed in.
5. Step 13: "Success: You have changed shipping address!" is shown.
6. Step 15: Shipping Method reads "Flat Shipping Rate - $8.00" and Payment Method reads "Cash On Delivery".
7. Step 16: the page heading reads "Your order has been placed!".
8. Step 17: the cart page shows "Your shopping cart is empty!".

## Traceability

No acceptance criterion covers placing an order, so every case is inferred (Open question 2). The
stories each journey crosses:

- E2E-TC-01 -> inferred (no AC); crosses PRAC-28, PRAC-1, PRAC-3, PRAC-26, PRAC-27, PRAC-29 - happy path, P1
- E2E-TC-02 -> inferred (no AC); crosses PRAC-2 (category browsing), PRAC-26, PRAC-27 - happy path, P1
- E2E-TC-03 -> inferred (no AC); crosses PRAC-22, PRAC-30, PRAC-26, PRAC-27 - happy path, P2

## Filed bugs that affect these journeys

None of them makes a journey fail as written: each step goes around the bug, and the case says how.

| Bug | Effect | How the journey avoids it |
|---|---|---|
| PRAC-111 | the header "Wish List" heart logs a signed-in shopper out | `E2E-TC-03` step 8 and `E2E-TC-01` step 19–20 use links that carry `customer_token` |
| PRAC-105 | listing tiles have no "Compare" / "Add to Wish List" buttons | `E2E-TC-03` adds to compare and to the wishlist from product pages |
| PRAC-104 | no header Compare icon | `E2E-TC-03` step 5 opens the comparison page by its URL |
| PRAC-107 | the header cart icon always shows "0" (it still did after the orders on 2026-12-16) | cart emptiness is checked on the cart page, not the header |
| PRAC-108 / PRAC-109 | registration form has no Telephone / Password Confirm | the journeys register with the fields the form has |
| PRAC-106 | line totals for quantity > 1 are lower than unit price × quantity | `E2E-TC-01` asserts the quantity and that Order History repeats the checkout Total, not a computed line total (Open question 4) |

## Open questions for the team

1. **No Jira story or epic owns these journeys.** They cross nine stories (see the header). Which
   story or epic should own them in PRAC — a new "End-to-end purchase" story under a checkout epic,
   or sub-tasks of PRAC-27? Until then they have no Jira sub-tasks, and their ids are `E2E-TC-nn`.
2. **No acceptance criterion covers confirming an order, the confirmation page or Order History.**
   PRAC-27 stops at opening checkout. Every expected result after "Confirm Order" (the heading
   "Your order has been placed!", the Orders table, the cart emptied after the order, the success
   messages of each checkout section) is what the live store did on 2026-12-16, not an agreed
   requirement. Please confirm them, or write a story for order placement.
3. **MacBook (product_id=43) cannot be bought.** At checkout it gets no Shipping Method section and
   choosing a payment method answers "No Payment options are available. Please contact us for
   assistance!" (guest, United Kingdom and United States addresses, 2026-12-16). iMac is offered both
   methods. Is this intended (MacBook set up as not requiring shipping, with no payment method for
   such products) or a defect? Not filed yet; the journeys buy iMac instead.
4. **The checkout amounts disagree with each other.** For 2 × iMac on 2026-12-16: the method chooser
   reads "Flat Shipping Rate - $8.00" but the order summary row "Flat Shipping Rate:" reads $5.00;
   "Eco Tax (-2.00):" reads $6.00 for two items; the line reads $338.00 for 2 × $170.00 (compare
   PRAC-106); Total $348.00. Which figures are correct? The journeys assert only that Order History
   repeats the checkout Total.
5. **What does "No. of Products" in Order History count?** It read "1" for one line of quantity 2.
   Lines or items? Not asserted.
6. **Each run places real orders on the public demo store** (status "Pending"). Is that acceptable on
   every full-suite run, or should the `@E2E` scenarios run only on demand
   (`dotnet test --filter "TestCategory=E2E"`)?
