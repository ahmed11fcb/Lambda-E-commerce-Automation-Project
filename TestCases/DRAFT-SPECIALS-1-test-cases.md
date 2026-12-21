# DRAFT-SPECIALS-1 — Browse all special offers on one page

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Rename this file and its tags to the Jira key once the story is created. |
| Epic | Specials & Promotions (draft) |
| Status | Draft — reviewed 2026-12-18 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Special Offers |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 11 (9 from acceptance criteria, 2 inferred) |
| Automated in | not yet |

> As a shopper, I want to see every product currently on special offer on one page, So that I can find discounted products without browsing every category.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | Products are on special offer (the home page shows sale-badged products) | The shopper clicks "Special" in the header or "Specials" in the footer | The "Special Offers" page opens and lists the products on special, each with its original price struck through and its special price. *(Needs verification: on 2026-12-18 the page listed no products while the home page showed 8 sale-badged products)* |
| `AC-02` | No product is on special offer | The shopper opens the Special Offers page | The page shows "There are no special offer products to list." and a "Continue" button. |
| `AC-03` | The Special Offers page lists several products | The shopper changes "Sort By" or "Show" | The list re-sorts or re-paginates the same way a category listing does. *(Needs verification: the controls are not shown while the list is empty)* |

Values marked "yes" in the test data were captured on the live store on 2026-12-18 in headed Chrome with
TestCaseRunner. Evidence: `TestRuns/DRAFT-SPECIALS/20261218-verify/run-1/` (`V-01` footer link and
"Continue", `V-02` page title and empty state) and `TestRuns/NO-STORY/20261218-bug-repro/` (`BUG-02c`).
Cases that knowingly fail point to draft bug `BugReports/NO-STORY/BUG-02`; replace it with the PRAC key
once the bug is filed.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| "Special" (with a "HOT" badge) | header navigation link | yes — opens `index.php?route=product/special` |
| "Specials" | footer link under "Extras" | yes — opens the same page (`run-1/V-01`) |
| "Special Offers" | page title and heading | yes (`run-1/V-02`) |
| "There are no special offer products to list." | empty-state text | yes — the page is empty on 2026-12-18 (`run-1/V-02`) |
| "Continue" | empty-state button | yes — opens `?route=common/home` (`run-1/V-01`) |
| HTC Touch HD, Canon EOS 5D, iPod Touch, iPhone, iPod Shuffle, iPod Nano, iMac, Nikon D300 | the 8 products with a sale badge on the home page ("Deals of the Day" and "Featured") | yes; whether they are "on special" is Open question 1 |
| "Sort By", option "Price (Low > High)" | sort control and option used in TC-08, TC-10 | **not confirmed on this page** — hidden while the list is empty; label taken from the category listing (PRAC-21), Open question 2 |
| "Show", value "25" | page-size control and value used in TC-09 | **not confirmed on this page** — hidden while the list is empty; category listings offer 10, 25, 50, 75, 100 (PRAC-103), Open question 2 |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Open the Special Offers page from the header "Special" link | P1 |
| TC-02 | List the sale-badged home-page products on the Special Offers page | P1 |
| TC-03 | Open the Special Offers page from the footer "Specials" link | P2 |
| TC-04 | Show the original and special price for each listed product | P2 |
| TC-05 | Charge the Special Offers page price in the cart | P2 |
| TC-06 | Show the empty-state message when no product is on special | P2 |
| TC-07 | Return to the home page with "Continue" from the empty Special Offers page | P3 |
| TC-08 | Sort the special offers by price, low to high | P3 |
| TC-09 | Show 25 special offers per page | P3 |
| TC-10 | Keep the chosen sort on page 2 of the special offers | P3 |
| TC-11 | Open the Special Offers page directly by its address | P3 |

---

## Test cases

### TC-01 — Open the Special Offers page from the header "Special" link

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Special Offers |
| **Summary** | Open the Special Offers page from the header "Special" link |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Click "Special" in the header navigation

**Expected Result:**

The page titled "Special Offers" opens, with the heading "Special Offers".

---

### TC-02 — List the sale-badged home-page products on the Special Offers page

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Special Offers |
| **Summary** | List the sale-badged home-page products on the Special Offers page |
| **Preconditions** | User is on the store home page; the home page shows products with a sale badge ("Deals of the Day" and "Featured") |

**Steps:**

1. Click "Special" in the header navigation

**Expected Result:**

The Special Offers page lists every product that has a sale badge on the home page: HTC Touch HD, Canon EOS 5D, iPod Touch, iPhone, iPod Shuffle, iPod Nano, iMac and Nikon D300.

*Fails on 2026-12-18: the page shows "There are no special offer products to list." (draft bug `NO-STORY/BUG-02`, Open question 1).*

---

### TC-03 — Open the Special Offers page from the footer "Specials" link

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Special Offers |
| **Summary** | Open the Special Offers page from the footer "Specials" link |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to the page footer
2. Click "Specials" under "Extras"

**Expected Result:**

The page titled "Special Offers" opens, with the heading "Special Offers".

---

### TC-04 — Show the original and special price for each listed product

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Special Offers |
| **Summary** | Show the original and special price for each listed product |
| **Preconditions** | User is on the store home page; at least one product is listed on the Special Offers page |

**Steps:**

1. Click "Special" in the header navigation

**Expected Result:**

Every listed product shows its original price struck through and a lower special price next to it.

*Blocked on 2026-12-18: the page lists no products (Open question 1).*

---

### TC-05 — Charge the Special Offers page price in the cart

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Special Offers |
| **Summary** | Charge the Special Offers page price in the cart |
| **Preconditions** | User is on the store home page; the cart is empty; at least one product is listed on the Special Offers page |

**Steps:**

1. Click "Special" in the header navigation
2. Note the special price of the first listed product
3. Click the first listed product
4. Click "Add to Cart"
5. Open the shopping cart

**Expected Result:**

The cart's "Total" row equals the special price noted in step 2.

*Blocked on 2026-12-18: the page lists no products (Open question 1). Added because the home-page tiles show a price the cart does not charge (draft bug `NO-STORY/BUG-02`).*

---

### TC-06 — Show the empty-state message when no product is on special

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Special Offers |
| **Summary** | Show the empty-state message when no product is on special |
| **Preconditions** | User is on the store home page; no product is on special offer |

**Steps:**

1. Click "Special" in the header navigation

**Expected Result:**

1. The page shows "There are no special offer products to list."
2. A "Continue" button is shown below the message

*Depends on store data: it holds only while no product is on special (Open question 1). It passes on 2026-12-18.*

---

### TC-07 — Return to the home page with "Continue" from the empty Special Offers page

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Special Offers |
| **Summary** | Return to the home page with "Continue" from the empty Special Offers page |
| **Preconditions** | User is on the Special Offers page; no product is on special offer |

**Steps:**

1. Click "Continue"

**Expected Result:**

The store home page opens; the address contains `route=common/home`.

---

### TC-08 — Sort the special offers by price, low to high

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Special Offers |
| **Summary** | Sort the special offers by price, low to high |
| **Preconditions** | User is on the Special Offers page; at least two products are listed |

**Steps:**

1. Select "Price (Low > High)" in "Sort By"

**Expected Result:**

The listed products are ordered from the lowest to the highest special price.

*Blocked on 2026-12-18: no products are listed, so "Sort By" is not shown (Open questions 1 and 2).*

---

### TC-09 — Show 25 special offers per page

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Special Offers |
| **Summary** | Show 25 special offers per page |
| **Preconditions** | User is on the Special Offers page; more than 25 products are on special |

**Steps:**

1. Select "25" in "Show"

**Expected Result:**

The page lists exactly 25 products.

*Blocked on 2026-12-18: no products are listed, so "Show" is not shown (Open questions 1 and 2).*

---

### TC-10 — Keep the chosen sort on page 2 of the special offers

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Special Offers |
| **Summary** | Keep the chosen sort on page 2 of the special offers |
| **Preconditions** | User is on the Special Offers page; more products are on special than fit on one page |

**Steps:**

1. Select "Price (Low > High)" in "Sort By"
2. Click the page "2" link below the list

**Expected Result:**

"Sort By" still shows "Price (Low > High)", and every price on page 2 is equal to or higher than the last price on page 1.

*Blocked on 2026-12-18: no products are listed (Open questions 1 and 2).*

---

### TC-11 — Open the Special Offers page directly by its address

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Special Offers |
| **Summary** | Open the Special Offers page directly by its address |
| **Preconditions** | None |

**Steps:**

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/special

**Expected Result:**

The page titled "Special Offers" opens, with the heading "Special Offers".

---

## Traceability

- TC-01 -> `AC-01` - happy path (header link), P1
- TC-02 -> `AC-01` - happy path (products listed), P1
- TC-03 -> `AC-01` - happy path (footer link), P2
- TC-04 -> `AC-01` - happy path (prices), P2
- TC-05 -> `AC-01` - state (price carried to the cart), P2
- TC-06 -> `AC-02` - empty state, P2
- TC-07 -> inferred (no AC) - navigation, P3
- TC-08 -> `AC-03` - data (sort), P3
- TC-09 -> `AC-03` - boundary (page size), P3
- TC-10 -> `AC-03` - state (sort kept across pages), P3
- TC-11 -> inferred (no AC) - state (direct address), P3

Manual-only: none. TC-04, TC-05 and TC-08 to TC-10 can't run until the page lists products.

## Open questions for the team

1. **Are the home page's sale-badged products meant to be "on special"?** The home page shows 8 products with a sale badge, but none has a special price: the product page and cart charge the regular price, and the Special Offers page is empty. Either those products should have special prices (then TC-02 is right and draft bug `NO-STORY/BUG-02` stands), or the badges are wrong. Also note that `AC-01` and `AC-02` need opposite store data: TC-02, TC-04 and TC-05 need products on special, TC-06 and TC-07 need none, and without store admin access only one set can run at a time.
2. **What should "Sort By" and "Show" offer on this page?** `AC-03` says "the same way a category listing does", but the controls are hidden while the list is empty, so the option labels and page sizes can't be confirmed.
