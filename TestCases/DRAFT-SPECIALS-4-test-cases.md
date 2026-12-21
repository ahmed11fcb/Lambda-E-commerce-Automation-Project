# DRAFT-SPECIALS-4 — Apply a promotional coupon code in the cart

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Rename this file and its tags to the Jira key once the story is created. |
| Epic | Specials & Promotions (draft) |
| Status | Draft — reviewed 2026-12-18 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Coupon Code |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 14 (8 from acceptance criteria, 6 inferred) |
| Automated in | not yet |

> As a shopper, I want to apply a promotional coupon code in my cart, So that the advertised discount is taken off my order.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | The cart holds at least one product and the shopper has a valid coupon code | The shopper opens "Use Coupon Code", enters the code and clicks "Apply Coupon" | A success message appears and the totals show a coupon discount line that reduces the total. *(Needs verification: no valid code is known)* |
| `AC-02` | The site-wide banner reads "Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more" with the code "SAVE60" | The shopper applies "SAVE60" to a qualifying product | The advertised discount is applied. *(Needs verification: on 2026-12-18 "SAVE60" on an iMac gave "Warning: Coupon is either invalid, expired or reached its usage limit!"; which products qualify is not stated)* |
| `AC-03` | The cart holds at least one product | The shopper applies a code that does not exist | The warning "Coupon is either invalid, expired or reached its usage limit!" appears and the totals do not change. |
| `AC-04` | A coupon has been applied | The shopper clicks "Remove" | The coupon discount line disappears and the totals return to the undiscounted amounts. *(Needs verification: not observed, no valid code)* |

Values marked "yes" in the test data were captured on the live store on 2026-12-18 in headed Chrome with
TestCaseRunner. Evidence: `TestRuns/DRAFT-SPECIALS/20261218-verify/run-1/V-03` (empty field, made-up code,
lower case) and `run-2/V-06` (Enter key, markup); the first "SAVE60" attempt is in
`BugReports/NO-STORY/README.md`. The coupon panel is shown only while the cart holds items; that is
already covered by PRAC-26.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| iMac (product_id=41) | the product in the cart; cart Total $170.00 (Sub-Total $140.00, Eco Tax (-2.00) $2.00, VAT (20%) $28.00) | yes |
| "Use Coupon Code" / "Enter your coupon here" / "Apply Coupon" / "Remove" | coupon panel heading, field label and placeholder, buttons | yes |
| "Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more" + "SAVE60" | the site-wide banner advertising the code | yes |
| `SAVE60` | the banner code | yes — rejected on an iMac cart (Open question 2) |
| `save60` | the banner code in lower case (TC-10) | yes — typed and applied on an iMac cart; the result was not captured before the warning vanished |
| `  SAVE60  ` (two spaces before and after) | the banner code with spaces (TC-11) | not yet tried |
| `QA-NOCODE-2026` | a made-up code that does not exist | yes — rejected |
| `<b>QA</b><script>alert(1)</script>` | a code containing markup (TC-13) | yes — rejected with the standard warning; no dialog, nothing rendered |
| `Warning: Coupon is either invalid, expired or reached its usage limit!` | the warning for a rejected code; it vanishes after about 3 s | yes — for `SAVE60`, `QA-NOCODE-2026`, the markup code, an empty field and Enter |
| `<code from Open question 1>` | a valid coupon code and its discount | **unknown** — Open question 1 |
| `<qualifying product from Open question 2>` | a product "SAVE60" applies to | **unknown** — Open question 2 |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Apply a valid coupon code and see the discount in the totals | P1 |
| TC-02 | Apply the banner code "SAVE60" to a qualifying product | P1 |
| TC-03 | Reject a coupon code that does not exist | P2 |
| TC-04 | Keep the totals unchanged when a code is rejected | P2 |
| TC-05 | Remove an applied coupon and restore the totals | P2 |
| TC-06 | Carry the coupon discount into the checkout totals | P2 |
| TC-07 | Apply "SAVE60" to a product outside the advertised categories | P2 |
| TC-08 | Reject "Apply Coupon" with an empty coupon field | P3 |
| TC-09 | Keep an applied coupon after reloading the cart | P3 |
| TC-10 | Apply the banner code typed in lower case | P3 |
| TC-11 | Apply the banner code with leading and trailing spaces | P3 |
| TC-12 | Apply a coupon code with the Enter key | P3 |
| TC-13 | Reject a coupon code containing markup without rendering it | P3 |
| TC-14 | Recalculate the coupon discount after changing the quantity | P3 |

---

## Test cases

### TC-01 — Apply a valid coupon code and see the discount in the totals

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Coupon Code |
| **Summary** | Apply a valid coupon code and see the discount in the totals |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter `<code from Open question 1>` in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

1. A success message appears (exact text: Open question 5)
2. The totals show a coupon discount line and the Total is lower than $170.00

*Blocked: no valid code is known (Open question 1).*

---

### TC-02 — Apply the banner code "SAVE60" to a qualifying product

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Coupon Code |
| **Summary** | Apply the banner code "SAVE60" to a qualifying product |
| **Preconditions** | The cart holds one `<qualifying product from Open question 2>`; user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "SAVE60" in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

1. A success message appears (exact text: Open question 5)
2. The totals show a coupon discount line for "SAVE60" (amount: Open question 2)

*Blocked: which products qualify, and by how much, is not stated (Open question 2).*

---

### TC-03 — Reject a coupon code that does not exist

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Coupon Code |
| **Summary** | Reject a coupon code that does not exist |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "QA-NOCODE-2026" in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

The warning "Warning: Coupon is either invalid, expired or reached its usage limit!" appears.

---

### TC-04 — Keep the totals unchanged when a code is rejected

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Coupon Code |
| **Summary** | Keep the totals unchanged when a code is rejected |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "QA-NOCODE-2026" in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

The totals still read Sub-Total $140.00, Eco Tax (-2.00) $2.00, VAT (20%) $28.00, Total $170.00, with no coupon line.

---

### TC-05 — Remove an applied coupon and restore the totals

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Coupon Code |
| **Summary** | Remove an applied coupon and restore the totals |
| **Preconditions** | The cart holds one "iMac" (product_id=41); `<code from Open question 1>` has been applied; user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Click "Remove"

**Expected Result:**

The coupon discount line disappears and the Total reads $170.00 again.

*Blocked: no valid code is known (Open question 1).*

---

### TC-06 — Carry the coupon discount into the checkout totals

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Coupon Code |
| **Summary** | Carry the coupon discount into the checkout totals |
| **Preconditions** | The cart holds one "iMac" (product_id=41); `<code from Open question 1>` has been applied; user is on the shopping cart page |

**Steps:**

1. Note the cart's Total
2. Click "Checkout"
3. Select "Guest Checkout" and complete the guest details, shipping ("Flat Shipping Rate") and payment ("Cash On Delivery") as in `E2E-TC-02`
4. Read the order summary before "Confirm Order"

**Expected Result:**

The order summary shows the coupon discount line, and its Total equals the cart Total from step 1 plus the shipping charge.

*Blocked: no valid code is known (Open question 1). Do not click "Confirm Order": the case checks the totals only.*

---

### TC-07 — Apply "SAVE60" to a product outside the advertised categories

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Coupon Code |
| **Summary** | Apply "SAVE60" to a product outside the advertised categories |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "SAVE60" in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

Blocked by Open question 2: whether an iMac qualifies for "SAVE60" is not stated.

*On 2026-12-18 the code was rejected with "Warning: Coupon is either invalid, expired or reached its usage limit!" and the Total stayed $170.00.*

---

### TC-08 — Reject "Apply Coupon" with an empty coupon field

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Coupon Code |
| **Summary** | Reject "Apply Coupon" with an empty coupon field |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Leave "Enter your coupon here" empty
3. Click "Apply Coupon"

**Expected Result:**

The warning "Warning: Coupon is either invalid, expired or reached its usage limit!" appears.

*Observed on 2026-12-18. Whether an empty field should get its own message is Open question 3.*

---

### TC-09 — Keep an applied coupon after reloading the cart

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Coupon Code |
| **Summary** | Keep an applied coupon after reloading the cart |
| **Preconditions** | The cart holds one "iMac" (product_id=41); `<code from Open question 1>` has been applied; user is on the shopping cart page |

**Steps:**

1. Reload the shopping cart page

**Expected Result:**

The coupon discount line is still shown and the Total is still the discounted amount.

*Blocked: no valid code is known (Open question 1).*

---

### TC-10 — Apply the banner code typed in lower case

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Coupon Code |
| **Summary** | Apply the banner code typed in lower case |
| **Preconditions** | The cart holds one `<qualifying product from Open question 2>`; user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "save60" in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

Blocked by Open questions 2 and 4: the result depends on whether codes are case-sensitive and which products qualify.

---

### TC-11 — Apply the banner code with leading and trailing spaces

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Coupon Code |
| **Summary** | Apply the banner code with leading and trailing spaces |
| **Preconditions** | The cart holds one `<qualifying product from Open question 2>`; user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "  SAVE60  " (two spaces before and after) in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

A success message appears and the totals show a coupon discount line for "SAVE60", the same as without spaces.

*Blocked by Open question 2. Not tried yet.*

---

### TC-12 — Apply a coupon code with the Enter key

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Coupon Code |
| **Summary** | Apply a coupon code with the Enter key |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter "QA-NOCODE-2026" in "Enter your coupon here"
3. Press Enter

**Expected Result:**

The warning "Warning: Coupon is either invalid, expired or reached its usage limit!" appears and the cart page stays open.

*Passes on 2026-12-18.*

---

### TC-13 — Reject a coupon code containing markup without rendering it

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Coupon Code |
| **Summary** | Reject a coupon code containing markup without rendering it |
| **Preconditions** | The cart holds one "iMac" (product_id=41); user is on the shopping cart page |

**Steps:**

1. Click "Use Coupon Code"
2. Enter `<b>QA</b><script>alert(1)</script>` in "Enter your coupon here"
3. Click "Apply Coupon"

**Expected Result:**

The warning "Warning: Coupon is either invalid, expired or reached its usage limit!" appears; no browser dialog opens and no bold text appears on the page.

*Passes on 2026-12-18.*

---

### TC-14 — Recalculate the coupon discount after changing the quantity

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Coupon Code |
| **Summary** | Recalculate the coupon discount after changing the quantity |
| **Preconditions** | The cart holds one "iMac" (product_id=41); `<code from Open question 1>` has been applied; user is on the shopping cart page |

**Steps:**

1. Enter "2" in the iMac quantity field
2. Click the update button next to the quantity

**Expected Result:**

The coupon discount line is recalculated for two iMacs, and the Total equals the undiscounted Total for two iMacs minus the new discount.

*Blocked: no valid code is known (Open question 1); the exact discount depends on the code's terms.*

---

## Traceability

- TC-01 -> `AC-01` - happy path (valid code), P1
- TC-02 -> `AC-02` - happy path (banner code), P1
- TC-03 -> `AC-03` - negative (unknown code: message), P2
- TC-04 -> `AC-03` - negative (unknown code: totals), P2
- TC-05 -> `AC-04` - happy path (remove), P2
- TC-06 -> inferred (no AC) - state (carried into checkout), P2
- TC-07 -> `AC-02` - negative (non-qualifying product), P2
- TC-08 -> inferred (no AC) - negative (empty field), P3
- TC-09 -> inferred (no AC) - state (reload), P3
- TC-10 -> inferred (no AC) - data (case), P3
- TC-11 -> inferred (no AC) - data (spaces), P3
- TC-12 -> inferred (no AC) - non-functional (keyboard), P3
- TC-13 -> `AC-03` - non-functional (security: markup in the code), P3
- TC-14 -> `AC-01` - state (quantity change), P3

Manual-only: none. Runnable today: TC-03, TC-04, TC-08, TC-12, TC-13. The rest are blocked until a valid code and the qualifying products are known.

## Open questions for the team

1. **Which coupon codes are valid on the store?** No valid code is known, so TC-01, TC-05, TC-06, TC-09 and TC-14 can't run. A test code and its discount are needed.
2. **Which products does "SAVE60" apply to, by how much, and is it still active?** The banner promises "Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more". "Upto 60%" gives no exact amount, so `AC-02`'s "the advertised discount is applied" can't be checked. The code was rejected on an iMac on 2026-12-18. If it has expired, the banner should not advertise it.
3. **Should an empty coupon field get its own message?** Today it gets the same "invalid, expired or reached its usage limit" warning as a wrong code.
4. **Are coupon codes case-sensitive?** TC-10 depends on the answer.
5. **What is the success message for an accepted code?** `AC-01` says "a success message appears" without its text, so TC-01 and TC-02 can't quote it.
