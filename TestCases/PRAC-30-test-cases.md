# PRAC-30 — Save and Manage Wishlist Items

| | |
|---|---|
| Story | [PRAC-30](https://your-domain.atlassian.net/browse/PRAC-30) — Save and Manage Wishlist Items |
| Status | To Do |
| Priority | Medium |
| Feature | Wishlist |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 22 (13 from AC, 9 inferred) — none of this story's cases is published to Jira yet (checked 2026-12-14); `TC-17`–`TC-22` added 2026-12-16 |

> As a shopper, I want to save products to a wishlist, So that I can find and buy them
> again later without re-searching.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` (product page `index.php?route=product/product&product_id=41`) | product added from the category listing page `index.php?route=product/category&path=18` (`TC-01`, `TC-14`) and from its product page as setup or step (`TC-03`–`TC-07`, `TC-09`, `TC-11`–`TC-13`, `TC-16`–`TC-22`) | confirmed — product exists (id 41) |
| `MacBook` (product page `product_id=43`) | product added from a **product detail** page (`TC-02`, `TC-15`; set-up of `TC-17`, `TC-18`) | confirmed — product exists (id 43) |
| `Add to Wish List` | heart button clicked to save a product | confirmed on the product page; listing tiles have no such button ([PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105)) |
| `Add to Cart` | button in a Wishlist row (`TC-04`, `TC-19`) | confirmed — passed 2026-12-08 and SpecFlow run 2026-12-14 |
| header heart icon (link `a[title='Wish List']`) | how `TC-03`, `TC-08` and `TC-10` open the Wishlist page — the route the runs used and the one [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111) concerns | confirmed — `TestRuns/PRAC-30/20261208-174905/plan.json` |
| `Remove` | per-row button that removes a Wishlist item (`TC-05`, `TC-06`, `TC-13`, `TC-17`) | confirmed 2026-12-09 (Open question 2 answered) |
| header Wishlist count format (e.g. "Wishlist (1)") | assertion text for count updates (`TC-06`, `TC-14`–`TC-16`) | **open** — the header heart shows no count (Open question 4) |
| `"Success: You have added iMac to your wish list!"` | confirmation after adding iMac (`TC-01`; set-up of `TC-03`–`TC-07`, `TC-11`–`TC-13`, `TC-16`–`TC-20`, `TC-22`) | partly — SpecFlow run 2026-12-14: the set-up step asserted the toast contains "You have added iMac to your wish list" and passed (`TC-07`, `TC-11`, `TC-12`); the "Success: " prefix and "!" were not asserted for iMac |
| `"Success: You have added MacBook to your wish list!"` | confirmation after adding MacBook (`TC-02`; set-up of `TC-17`, `TC-18`) | confirmed — SpecFlow run 2026-12-14 |
| `"Success: You have added iMac to your shopping cart!"` | confirmation after Add to Cart from the Wishlist (`TC-04`) | confirmed — SpecFlow run 2026-12-14 |
| `"You must login or create an account to save iMac to your wish list!"` | message shown to a guest (`TC-09`; also shown at step 1 of `TC-21`, not asserted there) | confirmed — SpecFlow run 2026-12-14 |
| `route=account/login` | address of the page a guest lands on after opening the Wishlist from the header heart (`TC-10`); Login page opened directly at step 2 of `TC-20` and `TC-21` | confirmed — SpecFlow run 2026-12-14 |
| Login form: "E-Mail Address" and "Password" fields, "Login" button; a successful login opens the "My Account" page | how `TC-20` and `TC-21` log in and reach My Account | confirmed 2026-12-09 — `TestCases/PRAC-29-test-cases.md` `TC-01` and its Test data |
| `"Your wish list is empty."` | empty-wishlist message (`TC-08`, `TC-13`, `TC-20`; possible outcome of `TC-21`) | confirmed 2026-12-09 over HTTP (Open question 3 answered) |
| a freshly registered account per case — First Name "Qa", Last Name "Runner", e-mail `qa.runner.prac30.<random>.tcNN@example.com` (`<random>` = new random string per run, `NN` = case number), password `Qa!Runner2026x` (values from `TestRuns/PRAC-30/20261208-174905/plan.json`; the SpecFlow suite uses its own `qa.wishlist.<guid>@example.com` / `QaSpecflow#2026`) | the signed-in shopper in every case except `TC-09` and `TC-10` (guests) and `TC-20` (two accounts, see below); in `TC-21` the account is registered and logged out in the precondition, then logged in at steps 2–5 | none needed — register at `index.php?route=account/register` in the precondition (Open question 5 answered) |
| guest (not signed in) session | preconditions for `TC-09`, `TC-10`, `TC-21` (`TC-21` then logs in to its own freshly registered account) | confirmed — SpecFlow run 2026-12-14 (Open question 1) |
| two freshly registered accounts, A `qa.runner.prac30.<random>.tc20a@example.com` and B `qa.runner.prac30.<random>.tc20b@example.com`, both First Name "Qa", Last Name "Runner", password `Qa!Runner2026x` | data-isolation check (`TC-20`): A saves "iMac", B logs in at steps 2–5 | none needed — both registered in the precondition |
| `index.php?route=account/logout` | logout route opened at step 1 of `TC-11` and `TC-20` | verified (CLAUDE.md "Useful routes") |
| My Account > "Wish List" link (carries `customer_token`) | how `TC-11`, `TC-18`, `TC-20`, `TC-21` open the Wishlist page | **needs a live check** — CLAUDE.md names the token-carrying link `a[href*='route=account/wishlist'][href*='customer_token']` |
| shopping cart page `index.php?route=checkout/cart`, an "iMac" line with quantity "1" | assertion after Add to Cart from the Wishlist (`TC-19`) | **needs a live check** — how the cart page shows the line and quantity |
| product name "iMac" as a link in its Wishlist row, opening an address that contains `product_id=41` | navigation from the Wishlist (`TC-22`) | **needs a live check** — that the row's name is a link to the product page |

Preconditions that say "on the Wishlist page" reach it through the confirmation's "Wish List (N)"
link or My Account > "Wish List" — those links carry the session token. The header heart icon
logs a signed-in shopper out ([PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111)).

## Index

| ID | Summary | Priority |
|---|---|---|
| `TC-01` | Add a product to the wishlist from a product listing page and see a confirmation | P1 |
| `TC-03` | List the products the shopper has saved on the Wishlist page | P1 |
| `TC-09` | Tell a guest who clicks "Add to Wish List" on a product page to log in, and save nothing | P1 |
| `TC-10` | Send a guest who opens the Wishlist page to the login page | P1 |
| `TC-17` | Keep the other saved products listed when one of several is removed (not in Jira yet) | P1 |
| `TC-02` | Add a product to the wishlist from the product detail page and see a confirmation | P2 |
| `TC-04` | Add a saved product to the cart from the Wishlist page | P2 |
| `TC-05` | Remove a saved product from the Wishlist page | P2 |
| `TC-06` | Update the header Wishlist count when a product is removed from the wishlist | P2 |
| `TC-07` | Keep a single wishlist entry when the same product is added twice | P2 |
| `TC-08` | Show an empty-state message on the Wishlist page when no products are saved | P2 |
| `TC-11` | Keep the wishlist contents after logging out and back in | P2 |
| `TC-14` | Increase the header Wishlist count by one when adding a product from a product listing page (not in Jira yet) | P2 |
| `TC-15` | Increase the header Wishlist count by one when adding a product from the product detail page (not in Jira yet) | P2 |
| `TC-16` | Keep the header Wishlist count unchanged when the same product is added a second time (not in Jira yet) | P2 |
| `TC-18` | List every product the shopper has saved on the Wishlist page (not in Jira yet) | P2 |
| `TC-19` | Put a saved product in the shopping cart when "Add to Cart" is clicked on the Wishlist page (not in Jira yet) | P2 |
| `TC-20` | Keep one account's saved products out of another account's wishlist (not in Jira yet) | P2 |
| `TC-21` | Record what a guest's "Add to Wish List" click leaves in the wishlist after logging in (not in Jira yet) | P2 |
| `TC-22` | Open a saved product's page from its Wishlist row (not in Jira yet) | P2 |
| `TC-12` | Keep the wishlist contents after refreshing the page | P3 |
| `TC-13` | Return the wishlist to the empty state when the last saved product is removed | P3 |

---

## Test cases

### TC-01 — Add a product to the wishlist from a product listing page and see a confirmation

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Wishlist |
| **Summary** | Add a product to the wishlist from a product listing page and see a confirmation |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data) and is viewing the category listing page `index.php?route=product/category&path=18` (the listing the runs used for "iMac") |

**Steps:**

1. Click "Add to Wish List" for "iMac"

**Expected Result:**

The confirmation "Success: You have added iMac to your wish list!" is shown.

---

### TC-02 — Add a product to the wishlist from the product detail page and see a confirmation

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Wishlist |
| **Summary** | Add a product to the wishlist from the product detail page and see a confirmation |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data) and is viewing the product detail page for "MacBook" |

**Steps:**

1. Click "Add to Wish List" on the product detail page

**Expected Result:**

The confirmation "Success: You have added MacBook to your wish list!" is shown.

---

### TC-03 — List the products the shopper has saved on the Wishlist page

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Wishlist |
| **Summary** | List the products the shopper has saved on the Wishlist page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data) and has added "iMac" to the wishlist from its product page |

**Steps:**

1. Open the Wishlist page by clicking the heart icon ("Wish List") in the header

**Expected Result:**

"iMac" is listed on the Wishlist page.

---

### TC-04 — Add a saved product to the cart from the Wishlist page

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Wishlist |
| **Summary** | Add a saved product to the cart from the Wishlist page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Click "Add to Cart" next to "iMac" on the Wishlist page

**Expected Result:**

The confirmation "Success: You have added iMac to your shopping cart!" is shown.

---

### TC-05 — Remove a saved product from the Wishlist page

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Wishlist |
| **Summary** | Remove a saved product from the Wishlist page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Click "Remove" on the "iMac" row of the Wishlist page

**Expected Result:**

"iMac" no longer appears on the Wishlist page.

---

### TC-06 — Update the header Wishlist count when a product is removed from the wishlist

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Wishlist |
| **Summary** | Update the header Wishlist count when a product is removed from the wishlist |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Click "Remove" on the "iMac" row of the Wishlist page

**Expected Result:**

The header Wishlist count decreases by one — see Open question 4 for the format.

---

### TC-07 — Keep a single wishlist entry when the same product is added twice

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Wishlist |
| **Summary** | Keep a single wishlist entry when the same product is added twice |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist once, and is viewing the "iMac" product page |

**Steps:**

1. Click "Add to Wish List" on the "iMac" product page again
2. Click the "Wish List (N)" link in the confirmation

**Expected Result:**

After step 2, "iMac" appears exactly once on the Wishlist page.

---

### TC-08 — Show an empty-state message on the Wishlist page when no products are saved

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Wishlist |
| **Summary** | Show an empty-state message on the Wishlist page when no products are saved |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data) that has never added a product to the wishlist |

**Steps:**

1. Open the Wishlist page by clicking the heart icon ("Wish List") in the header

**Expected Result:**

The page shows "Your wish list is empty." instead of a product list.

---

### TC-09 — Tell a guest who clicks "Add to Wish List" on a product page to log in, and save nothing

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Wishlist |
| **Summary** | Tell a guest who clicks "Add to Wish List" on a product page to log in, and save nothing |
| **Preconditions** | Shopper is **not** signed in and is viewing the "iMac" product page (`index.php?route=product/product&product_id=41`) |

**Steps:**

1. Click "Add to Wish List"

**Expected Result:**

The message "You must login or create an account to save iMac to your wish list!" is shown, and
no "Success: You have added iMac to your wish list!" confirmation appears. (Live behaviour; the
team still has to confirm it is the intended `AC-03` behaviour — Open question 1.)

---

### TC-10 — Send a guest who opens the Wishlist page to the login page

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Wishlist |
| **Summary** | Send a guest who opens the Wishlist page to the login page |
| **Preconditions** | Shopper is **not** signed in |

**Steps:**

1. Open the Wishlist page by clicking the heart icon ("Wish List") in the header

**Expected Result:**

The Account Login page opens (address contains `route=account/login`) instead of a saved-items
list. (Live behaviour; the team still has to confirm it is the intended `AC-03` behaviour — Open question 1.)

---

### TC-11 — Keep the wishlist contents after logging out and back in

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Wishlist |
| **Summary** | Keep the wishlist contents after logging out and back in |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data) and has added "iMac" to the wishlist from its product page |

**Steps:**

1. Open `index.php?route=account/logout`
2. Log back in with the same e-mail address (`qa.runner.prac30.<random>.tc11@example.com`) and password "Qa!Runner2026x"
3. Click "Wish List" on the My Account page

**Expected Result:**

After step 3, "iMac" still appears on the Wishlist page.

---

### TC-12 — Keep the wishlist contents after refreshing the page

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Wishlist |
| **Summary** | Keep the wishlist contents after refreshing the page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Refresh the browser page

**Expected Result:**

"iMac" still appears on the Wishlist page after the refresh.

---

### TC-13 — Return the wishlist to the empty state when the last saved product is removed

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Wishlist |
| **Summary** | Return the wishlist to the empty state when the last saved product is removed |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" from its product page as the only wishlist product, and is on the Wishlist page |

**Steps:**

1. Click "Remove" on the "iMac" row of the Wishlist page

**Expected Result:**

The Wishlist page shows "Your wish list is empty.".

---

### TC-14 — Increase the header Wishlist count by one when adding a product from a product listing page

*Not in Jira yet — split from `TC-01` on 2026-12-14.*

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Wishlist |
| **Summary** | Increase the header Wishlist count by one when adding a product from a product listing page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), so the wishlist is empty, and is viewing the category listing page `index.php?route=product/category&path=18` (the listing the runs used for "iMac") |

**Steps:**

1. Click "Add to Wish List" for "iMac"

**Expected Result:**

The header Wishlist count goes from 0 to 1 — see Open question 4 for the format.

---

### TC-15 — Increase the header Wishlist count by one when adding a product from the product detail page

*Not in Jira yet — split from `TC-02` on 2026-12-14.*

| | |
|---|---|
| **ID** | TC-15 |
| **Feature** | Wishlist |
| **Summary** | Increase the header Wishlist count by one when adding a product from the product detail page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), so the wishlist is empty, and is viewing the product detail page for "MacBook" |

**Steps:**

1. Click "Add to Wish List" on the product detail page

**Expected Result:**

The header Wishlist count goes from 0 to 1 — see Open question 4 for the format.

---

### TC-16 — Keep the header Wishlist count unchanged when the same product is added a second time

*Not in Jira yet — split from `TC-07` on 2026-12-14.*

| | |
|---|---|
| **ID** | TC-16 |
| **Feature** | Wishlist |
| **Summary** | Keep the header Wishlist count unchanged when the same product is added a second time |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist once, and is viewing the "iMac" product page |

**Steps:**

1. Click "Add to Wish List" on the "iMac" product page again

**Expected Result:**

The header Wishlist count stays at 1 — see Open question 4 for the format.

---

### TC-17 — Keep the other saved products listed when one of several is removed

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

*Known bug: "Remove" currently logs the shopper out and breaks the list ([PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112)); check a failure here against that bug first.*

| | |
|---|---|
| **ID** | TC-17 |
| **Feature** | Wishlist |
| **Summary** | Keep the other saved products listed when one of several is removed |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" and then "MacBook" to the wishlist from their product pages, and is on the Wishlist page with both "iMac" and "MacBook" listed there |

**Steps:**

1. Click "Remove" on the "iMac" row of the Wishlist page

**Expected Result:**

"MacBook" still appears on the Wishlist page.

---

### TC-18 — List every product the shopper has saved on the Wishlist page

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

| | |
|---|---|
| **ID** | TC-18 |
| **Feature** | Wishlist |
| **Summary** | List every product the shopper has saved on the Wishlist page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" and then "MacBook" to the wishlist from their product pages, and is on the My Account page |

**Steps:**

1. Click "Wish List" on the My Account page

**Expected Result:**

Both "iMac" and "MacBook" are listed on the Wishlist page.

---

### TC-19 — Put a saved product in the shopping cart when "Add to Cart" is clicked on the Wishlist page

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

| | |
|---|---|
| **ID** | TC-19 |
| **Feature** | Wishlist |
| **Summary** | Put a saved product in the shopping cart when "Add to Cart" is clicked on the Wishlist page |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), so the cart is empty, has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Click "Add to Cart" next to "iMac" on the Wishlist page
2. Open the shopping cart page `index.php?route=checkout/cart`

**Expected Result:**

After step 2, the cart shows one "iMac" line with quantity "1".

---

### TC-20 — Keep one account's saved products out of another account's wishlist

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

| | |
|---|---|
| **ID** | TC-20 |
| **Feature** | Wishlist |
| **Summary** | Keep one account's saved products out of another account's wishlist |
| **Preconditions** | Two freshly registered accounts exist (see Test data): account B (`qa.runner.prac30.<random>.tc20b@example.com`) was registered first, has never added a product to the wishlist, and was logged out; the shopper is then signed in to account A (`qa.runner.prac30.<random>.tc20a@example.com`) and has added "iMac" to A's wishlist from its product page |

**Steps:**

1. Open `index.php?route=account/logout`
2. Open the Login page `index.php?route=account/login`
3. Enter account B's e-mail address (`qa.runner.prac30.<random>.tc20b@example.com`) in the "E-Mail Address" field
4. Enter "Qa!Runner2026x" in the "Password" field
5. Click the "Login" button
6. Click "Wish List" on the My Account page

**Expected Result:**

After step 6, account B's Wishlist page shows "Your wish list is empty.".

---

### TC-21 — Record what a guest's "Add to Wish List" click leaves in the wishlist after logging in

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

| | |
|---|---|
| **ID** | TC-21 |
| **Feature** | Wishlist |
| **Summary** | Record what a guest's "Add to Wish List" click leaves in the wishlist after logging in |
| **Preconditions** | A freshly registered account (see Test data) exists and has never added a product to the wishlist; the shopper has logged out of it, is **not** signed in, and is viewing the "iMac" product page (`index.php?route=product/product&product_id=41`) |

**Steps:**

1. Click "Add to Wish List"
2. Open the Login page `index.php?route=account/login`
3. Enter that account's e-mail address (`qa.runner.prac30.<random>.tc21@example.com`) in the "E-Mail Address" field
4. Enter "Qa!Runner2026x" in the "Password" field
5. Click the "Login" button
6. Click "Wish List" on the My Account page

**Expected Result:**

Pending Open question 1 - record: after step 6, whether "iMac" is listed on the Wishlist page or
the page shows "Your wish list is empty.".

---

### TC-22 — Open a saved product's page from its Wishlist row

*Not in Jira yet — added by the coverage audit on 2026-12-16.*

| | |
|---|---|
| **ID** | TC-22 |
| **Feature** | Wishlist |
| **Summary** | Open a saved product's page from its Wishlist row |
| **Preconditions** | Shopper is signed in to a freshly registered account (see Test data), has added "iMac" to the wishlist from its product page, and is on the Wishlist page with "iMac" listed there |

**Steps:**

1. Click the product name "iMac" in its Wishlist row

**Expected Result:**

The "iMac" product page opens (address contains `product_id=41`).

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-01 - data variation (product page vs listing page), P2
TC-03 -> AC-02 - happy path, P1
TC-04 -> AC-02 - happy path (add-to-cart option), P2
TC-05 -> AC-02 - happy path (remove option), P2
TC-06 -> inferred (no AC) - state, P2
TC-07 -> inferred (no AC) - negative/idempotence, P2
TC-08 -> inferred (no AC) - boundary, P2
TC-09 -> AC-03 - negative, P1  (live behaviour 2026-12-14; intent to be confirmed - Open question 1)
TC-10 -> AC-03 - negative, P1  (live behaviour 2026-12-14; intent to be confirmed - Open question 1)
TC-11 -> inferred (no AC) - state/persistence, P2
TC-12 -> inferred (no AC) - state/persistence, P3
TC-13 -> inferred (no AC) - boundary, P3
TC-14 -> AC-01 - happy path (header count), P2  (not in Jira yet; Open question 4)
TC-15 -> AC-01 - data variation (header count), P2  (not in Jira yet; Open question 4)
TC-16 -> inferred (no AC) - negative/idempotence (header count), P2  (not in Jira yet; Open question 4)
TC-17 -> AC-02 - boundary (remove one of many; PRAC-112), P1  (not in Jira yet)
TC-18 -> AC-02 - data variation (several saved products), P2  (not in Jira yet; row contents - Open question 7)
TC-19 -> AC-02 - happy path (add-to-cart result in the cart), P2  (not in Jira yet; Open question 6)
TC-20 -> inferred (no AC) - security/data isolation between accounts, P2  (not in Jira yet)
TC-21 -> AC-03 - negative (guest add, then log in), P2  (not in Jira yet; expected pending Open question 1)
TC-22 -> inferred (story "so that I can find and buy them again") - navigation, P2  (not in Jira yet)
```

Every acceptance criterion is covered by at least one P1 case. The nine `inferred` cases
(`TC-06`, `TC-07`, `TC-08`, `TC-11`, `TC-12`, `TC-13`, `TC-16`, `TC-20`, `TC-22`) are not required by the story —
raise them with the team, since they may be gaps in the acceptance criteria themselves rather
than extra tests.

## Open questions for the team

1. **`AC-03` behavior is entirely unconfirmed.** The story itself says: "The system's
   behavior is unconfirmed. (Needs verification: whether it prompts login, redirects to the
   login page, or keeps a guest wishlist)." `TC-09` and `TC-10` are written to the most likely
   reading (the shopper is asked to log in before the wishlist is used), but this is a guess,
   not a confirmed spec. If the live site actually keeps a guest wishlist (e.g. in a cookie
   or local storage) instead, both cases are written to the wrong expectation and need to be
   rewritten once the team confirms the intended behavior.
   *Live site 2026-12-09 (superseded by the 2026-12-14 note):* a guest opening the Wishlist page
   is redirected to the login page (`route=account/login`). A guest clicking "Add to Wish List" on
   a product page got **no visible feedback at all** — no prompt, no redirect, no toast — although
   the server answered "You must login or create an account to save <product> to your wish list!";
   nothing was saved to an account.
   *SpecFlow run 2026-12-14:* a guest clicking "Add to Wish List" on the iMac product page
   (`product_id=41`) **sees** "You must login or create an account to save iMac to your wish list!"
   and nothing is saved (`TC-09` passed). A guest opening the Wishlist page from the header heart
   is sent to `route=account/login` (`TC-10` passed). `TC-09` and `TC-10` now assert this live
   behaviour. Still open: the team has to confirm it is the intended `AC-03` behaviour (not a guest
   wishlist).
   *2026-12-16:* `TC-21` (guest clicks "Add to Wish List", then logs in) depends on this question:
   should the product the guest tried to save be in the account's wishlist after login, or should
   the wishlist stay empty? Its Expected Result is pending this answer and only records what happens.
2. **Answered — the "remove from wishlist" control.** Originally: is it a text link, an
   icon-only button, or a column of checkboxes with a bulk "Remove" action?
   *Live site 2026-12-09:* each row of the Wishlist page has its own red "Remove" button
   (per-row action, as `TC-05` assumes). Removing currently logs the shopper out and breaks the list
   (filed as [PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112)). `TC-05`, `TC-06` and
   `TC-13` now say: Click "Remove" on the "iMac" row.
3. **Answered — the empty-wishlist message text.**
   *Live site 2026-12-09:* the empty Wishlist page reads "Your wish list is empty." (captured
   over HTTP; in the browser the page is not reachable from the header link because of
   [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111)). `TC-08` and `TC-13` now quote it.
   *SpecFlow run 2026-12-14:* after Remove (`TC-13`) the message does not appear; the list area
   shows the site's menu items instead (PRAC-112).
4. **The header Wishlist count's exact display format is unconfirmed** (e.g. a bare number,
   "Wishlist (1)", or a badge with no visible text). `TC-06`, `TC-14`, `TC-15` and `TC-16` assume the count
   is readable as a number that increases/decreases by one; confirm the actual markup/format
   before automating the assertion.
   *Live site 2026-12-09:* the header heart icon (`title="Wish List"`) shows **no count at all**,
   before or after adding or removing. The count is shown only in the confirmation toast, as
   "Wish List (N)" (e.g. "Success: You have added MacBook to your wish list!" with a
   "Wish List (1)" link). `TC-01`, `TC-02`, `TC-06` and `TC-07` fail on the header count until the team
   decides whether to reword the AC to the toast (as PRAC-22 did for Compare) or raise a bug.
   *2026-12-14:* unchanged — the SpecFlow run 2026-12-14 still shows no count on the header heart.
   The count checks of `TC-01`, `TC-02` and `TC-07` were split out into `TC-14`, `TC-15` and
   `TC-16`, so those three cases now check only the confirmation / single entry.
5. **Answered — test accounts.** Originally: "`TC-11` needs a provisioned test account."
   *2026-12-14:* every case except `TC-09` and `TC-10` needs a signed-in shopper (`TC-01`–`TC-08`,
   `TC-11`–`TC-16`), not only `TC-11`. No provisioned account is needed: the runs register a fresh
   made-up `@example.com` account per case in the precondition (runner run executed 2026-12-08,
   e.g. `qa.runner.prac30.<rnd>.tcNN@example.com`). The preconditions and Test data now say so.
6. **Does a product stay in the wishlist after "Add to Cart" from the Wishlist page?** `AC-02`
   offers an add-to-cart option but does not say whether the product then leaves the wishlist
   (moved) or stays there (copied). `TC-04` and `TC-19` check only the confirmation and the cart,
   not the wishlist afterwards. Once the team decides, add a case that checks the Wishlist page
   after "Add to Cart". *(Raised by the coverage audit, 2026-12-16.)*
7. **What must a Wishlist row show?** `AC-02` says the saved products are listed but not which
   details each row carries (name, price, stock status, image). `TC-03`, `TC-18` and the other
   cases check only the product name. Confirm the required row contents so they can be tested.
   *(Raised by the coverage audit, 2026-12-16.)*

## Revision 2026-12-09

The store was re-themed after these cases were written. Run reviewed: `TestRuns/PRAC-30/20261208-174905/`
(executed 2026-12-08, reviewed 2026-12-09; `TC-12` and `TC-13` re-run on 2026-12-09 in its
`rerun-TC-12/` and `rerun-TC-13/` folders).

Changed: none. Every non-pass in the run traces to a filed bug or an open question, and the
passing cases (`TC-04`, `TC-05`, `TC-10`, `TC-11`, `TC-12`) still match the live site. Open questions 1–4
are updated above with what the live site does on 2026-12-09; they are not resolved in the cases.

Why `TC-05` passes despite [PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112): its
Expected Result is only that "iMac" no longer appears — the iMac row is gone and the "My Wishlist"
heading stays, both of which hold. The broken list area (site menu items, no "Your wish list is
empty.") is what `TC-13` checks, so `TC-13` is the case that exposes PRAC-112.

Left unchanged because of a filed bug:

- `TC-01` — listing tiles have no "Add to Wish List" control, [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105) (header count is also Open question 4).
- `TC-03` — opening the Wishlist page from the header logs the shopper out, [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111).
- `TC-08` — same header Wish List link, [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111) (wording is Open question 3).
- `TC-13` — Remove logs the shopper out and breaks the list, [PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112).

Left unchanged because of an open question:

- `TC-02`, `TC-06`, `TC-07` — header Wishlist count does not exist (Open question 4; `TC-06` is also affected by PRAC-112).
- `TC-09` — guest add gave no feedback in that run (Open question 1). *Superseded:* the SpecFlow run
  2026-12-14 shows the "You must login or create an account…" message — see Revision 2026-12-14.

## Revision 2026-12-14

Sources: SpecFlow run 2026-12-14 (`wishlist.feature`, Chrome 158 headless), the runner run
`TestRuns/PRAC-30/20261208-174905/` (executed 2026-12-08) and the review of this file. No TC id
was renumbered or deleted.

Cases changed:

- `TC-01` — header-count check moved to new `TC-14`; Expected Result now quotes "Success: You have added iMac to your wish list!". Summary/heading reworded to match. Still blocked by PRAC-105.
- `TC-02` — header-count check moved to new `TC-15`; Expected Result now quotes "Success: You have added MacBook to your wish list!". Summary/heading reworded to match.
- `TC-03` — precondition no longer depends on `TC-01` (blocked by PRAC-105): iMac is added from its product page. Still fails on PRAC-111.
- `TC-04` — precondition states how iMac got on the wishlist; Expected Result now quotes "Success: You have added iMac to your shopping cart!".
- `TC-05`, `TC-06` — step is now Click "Remove" on the "iMac" row (Open question 2 answered); precondition states the setup; `TC-05` drops the Open question 2 pointer.
- `TC-07` — precondition no longer depends on `TC-01`; step 1 names the iMac product page; new step 2 opens the Wishlist page from the confirmation's "Wish List (1)" link; header-count check moved to new `TC-16`.
- `TC-08` — Expected Result quotes "Your wish list is empty." (Open question 3 answered).
- `TC-09` — precondition names the iMac product page (listing tiles have no button, PRAC-105); Expected Result quotes "You must login or create an account to save iMac to your wish list!"; summary in the index, block and heading made identical.
- `TC-10` — summary in the index, block and heading made identical ("is sent to the login page"); Expected Result names `route=account/login`.
- `TC-11` — precondition no longer depends on `TC-01`; new step 3 opens the Wishlist page from My Account > "Wish List".
- `TC-12` — precondition states the setup.
- `TC-13` — own setup (signed in; iMac added from its product page); step is Click "Remove"; Expected Result quotes "Your wish list is empty." instead of pointing to `TC-08`.
- `TC-01`–`TC-08`, `TC-11`–`TC-13` — preconditions say "signed in to a freshly registered account" (Open question 5).

New cases (not in Jira yet): `TC-14` (from `TC-01`), `TC-15` (from `TC-02`), `TC-16` (from `TC-07`) — header Wishlist count checks, kept apart while Open question 4 is open.

File-level changes:

- Header: case count corrected to "16 (9 from AC, 7 inferred)" to match the Traceability (it said "4 from AC, 9 added"; the 13 original cases were 7 from AC, 6 inferred).
- Traceability: `TC-14`–`TC-16` added; `TC-09`/`TC-10` notes updated. Text below it now lists the seven `inferred` cases (it said "seven" when there were six).
- Index: reordered P1 first, then P2, then P3 (ids unchanged); summaries match the blocks.
- Test data: rows for Remove, empty message, guest session and test account updated from "not specified"/"unconfirmed"; a note added on how preconditions reach the Wishlist page.
- Open questions: 1 has a dated 2026-12-14 note (2026-12-09 note marked superseded); 2, 3 and 5 marked answered; 4 updated (still open).
- Revision 2026-12-09: run execution date added; explanation of why `TC-05` passes despite PRAC-112; stale `TC-09` line marked superseded.
- Summaries (index, heading, Summary field) of all 16 cases reworded to start with a verb (skill rule); meaning unchanged.
- `TC-07` — step 2 now clicks the "Wish List (N)" link in the confirmation (was "Wish List (1)"); the single Expected Result is no longer numbered "2." and reads "After step 2, …".
- `TC-11` — step 2 names the account's e-mail pattern and password "Qa!Runner2026x"; the single Expected Result is no longer numbered "3." and reads "After step 3, …".
- `TC-03`, `TC-08`, `TC-10` — "Open the Wishlist page" now names the route: the heart icon ("Wish List") in the header — what the runs did (`plan.json`) and what PRAC-111 concerns.
- `TC-01`, `TC-14` — precondition names the listing page used by the runs, `index.php?route=product/category&path=18` (from `plan.json`).
- Test data: added the header heart icon row; the five confirmation/guest messages and `route=account/login`, each with its source (SpecFlow run 2026-12-14; the iMac add-to-wishlist text is only partly confirmed — the run asserted "You have added iMac to your wish list"); the account row now gives the exact password `Qa!Runner2026x` and the generated address pattern `qa.runner.prac30.<random>.tcNN@example.com` (verified in `plan.json`); the iMac row names the category URL.

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. No TC id was renumbered or
deleted; existing cases are unchanged.

Cases added (not yet automated in `wishlist.feature` and not yet published to Jira):

- `TC-17` (P1, `AC-02`) — remove "iMac" when "MacBook" is also saved; "MacBook" must stay listed. `TC-05` uses a single item, and PRAC-112 says Remove breaks the list.
- `TC-18` (P2, `AC-02`) — two saved products, both listed (opened from My Account > "Wish List").
- `TC-19` (P2, `AC-02`) — "Add to Cart" from the Wishlist puts one "iMac" (quantity "1") in the cart; `TC-04` checks only the confirmation.
- `TC-20` (P2, inferred) — data isolation: account B's wishlist does not show account A's "iMac". The audit proposed `qa.wishlist.a.<random>@example.com` / `qa.wishlist.b.<random>@example.com`; the case uses this file's account pattern (`...tc20a` / `...tc20b`) instead.
- `TC-21` (P2, `AC-03`) — guest clicks "Add to Wish List", then logs in; expected result pending Open question 1 (guest wishlist).
- `TC-22` (P2, inferred from the story's "so that") — clicking the product name in a Wishlist row opens the product page (`product_id=41`).

New open questions: 6 (does a product stay in the wishlist after "Add to Cart"), 7 (what a Wishlist row must show).

Skipped / narrowed:

- The audit's `TC-22` said "click its name or image". Only the name is checked (one thing per case); clicking the image can be added as its own case if the team wants it, after Open question 7 settles whether a row shows an image.
- No proposed case was dropped as a duplicate.

Review fixes:

- Test-case-reviewer, 2026-12-16: `TC-18` precondition now ends on the My Account page; `TC-20` registers both accounts in the precondition (B first, then logged out) and switches to B in one-action steps (open Login page, e-mail, password, Login) that end on My Account, so "After step 6"; `TC-21` step 2 split the same way (opens `index.php?route=account/login`), "After step 6"; `TC-17` notes PRAC-112; Open question 1 has a dated note for `TC-21`; Test data "Used as" lists updated (iMac/MacBook/guest toasts, login route, account rows) and a Login-form row added (source: PRAC-29 `TC-01`). Re-review fixes (2026-12-16): `TC-11` and `TC-20` step 1 "Log out" now opens `index.php?route=account/logout`, with a Test data row for that route; this list now has its own "Review fixes:" lead-in so it is not read as part of "Skipped / narrowed"; the My Account > "Wish List" row keeps "needs a live check", since the repo does not show that this link is the token-carrying one CLAUDE.md names. No case added, removed or renumbered.

File-level changes: header case count, Index, Traceability (and the list of `inferred` cases)
and Test data updated for `TC-17`–`TC-22`; new Test data rows are marked "needs a live check".
