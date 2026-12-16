# PRAC-1 — Keyword Search with Category Filtering

| | |
|---|---|
| Story | [PRAC-1](https://your-domain.atlassian.net/browse/PRAC-1) — Keyword Search with Category Filtering |
| Status | To Do |
| Priority | Medium |
| Feature | Product Search |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 25 (4 from AC, 21 added) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-5 … PRAC-19 (`TC-01`–`TC-15`); `TC-16`–`TC-25` not yet published |

> As a shopper, I want to search for products using keywords and refine my search by
> category, so that I can quickly find specific items available in the store without
> browsing through manual catalog lists.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` | keyword that matches products (from AC-01) | yes — product must exist; 8 tiles, all named "iMac", on 2026-12-08 (run `TestRuns/PRAC-1/20261208-174905/`, `TC-01`) |
| "Search - iMac" | results-page heading after searching "iMac" (`TC-01`, `TC-06`, `TC-14`, `TC-15`, `TC-24`, `TC-25`) | confirmed live 2026-12-08 |
| `imac` | all-lowercase keyword for `TC-08` | no |
| `Mac` | partial keyword for `TC-09` (matches "iMac" and the "MacBook" products) | confirmed live 2026-12-08 — 10 tiles |
| `"  iMac  "` | keyword with two leading and two trailing spaces, for `TC-12` | no |
| `@#$%&` | special-characters-only keyword, for `TC-13` | confirmed live 2026-12-08 — heading "Search - @#$%&" |
| `MacBook` | keyword inside the Laptops category | yes |
| `iPhone` | keyword **outside** the Laptops category, for `TC-07` | yes — see the 2026-12-08 note under Open question 4: "iPhone" within Laptops & Notebooks still returned products |
| `Laptops & Notebooks` | category label in the "All Categories" dropdown (`TC-02`, `TC-07`, `TC-18`) | **needs a live check** — `TestCases/PRAC-2-test-cases.md` records the category as "Laptops" on 2026-12-09 (only the browser title still says "Laptops & Notebooks"); not re-checked in a PRAC-1 run |
| "All Categories" | default label of the header category dropdown; the option `TC-11` selects | yes — no such option in the list on 2026-12-08 (PRAC-95) |
| "Blog" | top-navigation link used to leave the home page in `TC-06` | confirmed live 2026-12-08 |
| "Search in subcategories" | checkbox in the results page's "Search Criteria" panel, for `TC-05` | confirmed live 2026-12-09 — disabled while the category is "All Categories" (Open question 2) |
| `zzznonexistentproduct123` | keyword that matches nothing | no |
| `There is no product that matches the search criteria.` | empty-state message | confirmed live 2026-12-09 (Open question 1 live note) |
| `<script>alert('qa')</script>` | script-tag keyword, for `TC-16` | no — needs a live check |
| `"><img src=x onerror=alert('qa')>` | image-onerror keyword, for `TC-17` | no — needs a live check |
| `Laptops & Notebooks` has subcategories | parent category for `TC-18` | no — category tree needs a live check |
| `"   "` | keyword of three spaces only, for `TC-19` | no |
| `Sony VAIO` | full product name for `TC-20` (product id 46, $1,202.00, in CLAUDE.md) | product exists per CLAUDE.md; that it is the only tile returned needs a live check |
| "Search - Sony VAIO" | results-page heading after searching "Sony VAIO" (`TC-20`) | no — follows the "Search - &lt;keyword&gt;" pattern confirmed for "iMac"; needs a live check |
| `MacBook Pro` | multi-word keyword for `TC-21` | no — product existence needs a live check |
| `a` | one-letter keyword for `TC-22`; must return more than one results page | no — pagination needs a live check |
| "Search - a" | results-page heading after searching "a", on page 2 (`TC-22`) | no — follows the "Search - &lt;keyword&gt;" pattern confirmed for "iMac"; needs a live check |
| `iMac` + 300 × `x` | 304-character keyword for `TC-23` | no |
| `index.php?route=product/product&product_id=43` | MacBook product page, start page for `TC-24` | route and id from CLAUDE.md |
| `index.php?route=checkout/cart` | cart page, start page for `TC-25` | route from CLAUDE.md |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-5](https://your-domain.atlassian.net/browse/PRAC-5) | Search by keyword returns matching products | P1 |
| TC-02 | [PRAC-6](https://your-domain.atlassian.net/browse/PRAC-6) | Search by keyword with a category returns only products in that category | P1 |
| TC-03 | [PRAC-7](https://your-domain.atlassian.net/browse/PRAC-7) | Search with a keyword matching no products shows the empty-state message | P1 |
| TC-04 | [PRAC-8](https://your-domain.atlassian.net/browse/PRAC-8) | Empty search submission prompts the user to enter search criteria | P1 |
| TC-16 | not published | Search with a script-tag keyword displays it as text without running it | P1 |
| TC-17 | not published | Search with an image-onerror keyword displays it as text without running it | P1 |
| TC-05 | [PRAC-9](https://your-domain.atlassian.net/browse/PRAC-9) | Empty results page offers the option to search in subcategories | P2 |
| TC-06 | [PRAC-10](https://your-domain.atlassian.net/browse/PRAC-10) | Search works from a store page other than the home page | P2 |
| TC-07 | [PRAC-11](https://your-domain.atlassian.net/browse/PRAC-11) | Keyword filtered by a category it does not belong to returns no results | P2 |
| TC-08 | [PRAC-12](https://your-domain.atlassian.net/browse/PRAC-12) | Search is case-insensitive | P2 |
| TC-09 | [PRAC-13](https://your-domain.atlassian.net/browse/PRAC-13) | Partial keyword returns every product whose name contains it | P2 |
| TC-10 | [PRAC-14](https://your-domain.atlassian.net/browse/PRAC-14) | Search term is retained in the search box on the results page | P2 |
| TC-18 | not published | Tick "Search in subcategories" for a keyword in a parent category and search again | P2 |
| TC-19 | not published | Search with a keyword of only spaces | P2 |
| TC-20 | not published | Search by a full product name returns that product | P2 |
| TC-21 | not published | Search with a multi-word keyword | P2 |
| TC-11 | [PRAC-15](https://your-domain.atlassian.net/browse/PRAC-15) | Selecting "All Categories" searches across every category | P3 |
| TC-12 | [PRAC-16](https://your-domain.atlassian.net/browse/PRAC-16) | Leading and trailing spaces in the keyword are ignored | P3 |
| TC-13 | [PRAC-17](https://your-domain.atlassian.net/browse/PRAC-17) | Search with only special characters shows the empty state without an error | P3 |
| TC-14 | [PRAC-18](https://your-domain.atlassian.net/browse/PRAC-18) | Refreshing the results page keeps the same results | P3 |
| TC-15 | [PRAC-19](https://your-domain.atlassian.net/browse/PRAC-19) | Pressing Enter in the search box submits the search | P3 |
| TC-22 | not published | Open the second page of search results and keep the search term | P3 |
| TC-23 | not published | Search with a very long keyword shows the empty state without an error | P3 |
| TC-24 | not published | Search from a product page returns matching products | P3 |
| TC-25 | not published | Search from the cart page returns matching products | P3 |

---

## Test cases

### TC-01 — Search by keyword returns matching products

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-5](https://your-domain.atlassian.net/browse/PRAC-5) |
| **Feature** | Product Search |
| **Summary** | Search by keyword returns matching products |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "iMac" in the header search box
2. Leave the category dropdown on "All Categories"
3. Click the "Search" button

**Expected Result:**

1. The search results page opens
2. The page heading reads "Search - iMac"
3. Every product tile shown has "iMac" in its name

---

### TC-02 — Search by keyword with a category returns only products in that category

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-6](https://your-domain.atlassian.net/browse/PRAC-6) |
| **Feature** | Product Search |
| **Summary** | Search by keyword with a category returns only products in that category |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Open the "All Categories" dropdown
2. Select "Laptops & Notebooks"
3. Enter "MacBook" in the header search box
4. Click the "Search" button

**Expected Result:**

1. The search results page opens
2. Every product shown has "MacBook" in its name **and** belongs to "Laptops & Notebooks"
3. No product from any other category appears

---

### TC-03 — Search with a keyword matching no products shows the empty-state message

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-7](https://your-domain.atlassian.net/browse/PRAC-7) |
| **Feature** | Product Search |
| **Summary** | Search with a keyword matching no products shows the empty-state message |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "zzznonexistentproduct123" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The results page shows "There is no product that matches the search criteria."
2. No product tiles are displayed

---

### TC-04 — Empty search submission prompts the user to enter search criteria

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-8](https://your-domain.atlassian.net/browse/PRAC-8) |
| **Feature** | Product Search |
| **Summary** | Empty search submission prompts the user to enter search criteria |
| **Preconditions** | User is on the store home page and the header search box is empty |

**Steps:**

1. Leave the header search box empty
2. Click the "Search" button

**Expected Result:**

1. The search results page loads
2. The page prompts the user to enter search criteria
3. The full product catalogue is **not** listed — see Open question 1

---

### TC-05 — Empty results page offers the option to search in subcategories

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-9](https://your-domain.atlassian.net/browse/PRAC-9) |
| **Feature** | Product Search |
| **Summary** | Empty results page offers the option to search in subcategories |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "zzznonexistentproduct123" in the header search box
2. Click the "Search" button
3. Click the "Search in subcategories" checkbox on the results page

**Expected Result:**

1. After step 2, a "Search in subcategories" option is shown alongside "There is no product that matches the search criteria."
2. After step 3, the "Search in subcategories" checkbox is checked

---

### TC-06 — Search works from a store page other than the home page

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-10](https://your-domain.atlassian.net/browse/PRAC-10) |
| **Feature** | Product Search |
| **Summary** | Search works from a store page other than the home page |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Click "Blog" in the top navigation bar
2. Enter "iMac" in the header search box
3. Click the "Search" button

**Expected Result:**

1. The search results page opens with the heading "Search - iMac"
2. Every product tile shown has "iMac" in its name — the same products a home-page search returns (8 tiles on 2026-12-08)

---

### TC-07 — Keyword filtered by a category it does not belong to returns no results

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-11](https://your-domain.atlassian.net/browse/PRAC-11) |
| **Feature** | Product Search |
| **Summary** | Keyword filtered by a category it does not belong to returns no results |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Open the "All Categories" dropdown
2. Select "Laptops & Notebooks"
3. Enter "iPhone" in the header search box
4. Click the "Search" button

**Expected Result:**

1. The results page shows "There is no product that matches the search criteria."
2. No product tiles are displayed, even though "iPhone" matches products in other categories

---

### TC-08 — Search is case-insensitive

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-12](https://your-domain.atlassian.net/browse/PRAC-12) |
| **Feature** | Product Search |
| **Summary** | Search is case-insensitive |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "imac" (all lowercase) in the header search box
2. Click the "Search" button

**Expected Result:**

Every product tile shown has "iMac" in its name — the same products a search for "iMac" returns (8 tiles on 2026-12-08).

---

### TC-09 — Partial keyword returns every product whose name contains it

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-13](https://your-domain.atlassian.net/browse/PRAC-13) |
| **Feature** | Product Search |
| **Summary** | Partial keyword returns every product whose name contains it |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "Mac" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The results include both "iMac" and the "MacBook" products
2. Every tile shown has "Mac" somewhere in its name

---

### TC-10 — Search term is retained in the search box on the results page

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-14](https://your-domain.atlassian.net/browse/PRAC-14) |
| **Feature** | Product Search |
| **Summary** | Search term is retained in the search box on the results page |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "iMac" in the header search box
2. Click the "Search" button
3. Look at the header search box on the results page

**Expected Result:**

The header search box on the results page still contains "iMac".

---

### TC-11 — Selecting "All Categories" searches across every category

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | [PRAC-15](https://your-domain.atlassian.net/browse/PRAC-15) |
| **Feature** | Product Search |
| **Summary** | Selecting "All Categories" searches across every category |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Open the "All Categories" dropdown
2. Select "All Categories"
3. Enter "iMac" in the header search box
4. Click the "Search" button

**Expected Result:**

1. Every product tile shown has "iMac" in its name — the same products a search for "iMac" with no category chosen returns (8 tiles on 2026-12-08)
2. No category restriction is applied

---

### TC-12 — Leading and trailing spaces in the keyword are ignored

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | [PRAC-16](https://your-domain.atlassian.net/browse/PRAC-16) |
| **Feature** | Product Search |
| **Summary** | Leading and trailing spaces in the keyword are ignored |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "  iMac  " (two spaces before and after the word) in the header search box
2. Click the "Search" button

**Expected Result:**

1. Every product tile shown has "iMac" in its name — the same products a search for "iMac" without spaces returns (8 tiles on 2026-12-08)
2. The empty-state message is not shown

---

### TC-13 — Search with only special characters shows the empty state without an error

| | |
|---|---|
| **ID** | TC-13 |
| **Jira** | [PRAC-17](https://your-domain.atlassian.net/browse/PRAC-17) |
| **Feature** | Product Search |
| **Summary** | Search with only special characters shows the empty state without an error |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "@#$%&" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The results page shows "There is no product that matches the search criteria."
2. No server error or stack trace is displayed
3. The heading shows "Search - @#$%&" with the characters displayed literally, and no script runs (no dialog or pop-up appears)

---

### TC-14 — Refreshing the results page keeps the same results

| | |
|---|---|
| **ID** | TC-14 |
| **Jira** | [PRAC-18](https://your-domain.atlassian.net/browse/PRAC-18) |
| **Feature** | Product Search |
| **Summary** | Refreshing the results page keeps the same results |
| **Preconditions** | User has searched for "iMac" and is on the search results page |

**Steps:**

1. Refresh the browser page
2. Compare the results with what was shown before the refresh

**Expected Result:**

1. The same products are listed in the same order
2. The page heading still reads "Search - iMac"
3. No form re-submission warning appears

---

### TC-15 — Pressing Enter in the search box submits the search

| | |
|---|---|
| **ID** | TC-15 |
| **Jira** | [PRAC-19](https://your-domain.atlassian.net/browse/PRAC-19) |
| **Feature** | Product Search |
| **Summary** | Pressing Enter in the search box submits the search |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "iMac" in the header search box
2. Press the Enter key

**Expected Result:**

1. The search results page opens with the heading "Search - iMac"
2. Every product tile shown has "iMac" in its name — the same products clicking the "Search" button returns (8 tiles on 2026-12-08)

---

### TC-16 — Search with a script-tag keyword displays it as text without running it

| | |
|---|---|
| **ID** | TC-16 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search with a script-tag keyword displays it as text without running it |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter `<script>alert('qa')</script>` in the header search box
2. Click the "Search" button

**Expected Result:**

1. No alert dialog or pop-up appears
2. The heading reads `Search - <script>alert('qa')</script>` with the characters displayed literally
3. The results page shows "There is no product that matches the search criteria."

---

### TC-17 — Search with an image-onerror keyword displays it as text without running it

| | |
|---|---|
| **ID** | TC-17 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search with an image-onerror keyword displays it as text without running it |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter `"><img src=x onerror=alert('qa')>` (exactly as shown, starting with a double quote) in the header search box
2. Click the "Search" button

**Expected Result:**

1. No alert dialog or pop-up appears
2. The heading reads `Search - "><img src=x onerror=alert('qa')>` with the characters displayed literally
3. The results page shows "There is no product that matches the search criteria."

---

### TC-18 — Tick "Search in subcategories" for a keyword in a parent category and search again

| | |
|---|---|
| **ID** | TC-18 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Tick "Search in subcategories" for a keyword in a parent category and search again |
| **Preconditions** | User is on the store home page and the header search bar is visible |

> **Blocked by PRAC-94** (header category dropdown), like `TC-02`, `TC-07` and `TC-11`: steps 1-2 use that control.

**Steps:**

1. Open the "All Categories" dropdown
2. Select "Laptops & Notebooks"
3. Enter "MacBook" in the header search box
4. Click the "Search" button
5. Note the product tiles shown
6. Click the "Search in subcategories" checkbox in the "Search Criteria" panel
7. Click the "Search" button in the "Search Criteria" panel

**Expected Result:**

Pending Open question 6 (and Open question 2) - record: the names and count of the tiles after step 4 and after step 7, whether any tile after step 7 belongs to a subcategory of "Laptops & Notebooks" rather than to the category itself, and whether the checkbox is still checked after step 7.

---

### TC-19 — Search with a keyword of only spaces

| | |
|---|---|
| **ID** | TC-19 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search with a keyword of only spaces |
| **Preconditions** | User is on the store home page and the header search box is empty |

**Steps:**

1. Enter "   " (three spaces, nothing else) in the header search box
2. Click the "Search" button

**Expected Result:**

Pending Open question 1 - record: the page heading, whether a prompt to enter search criteria is shown, whether "There is no product that matches the search criteria." is shown, and how many product tiles are listed. It should behave the same as `TC-04` (empty submission) once Open question 1 is settled.

---

### TC-20 — Search by a full product name returns that product

| | |
|---|---|
| **ID** | TC-20 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search by a full product name returns that product |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "Sony VAIO" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The page heading reads "Search - Sony VAIO"
2. Exactly one product tile is shown, named "Sony VAIO" (data needs a live check — see Test data)

---

### TC-21 — Search with a multi-word keyword

| | |
|---|---|
| **ID** | TC-21 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search with a multi-word keyword |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "MacBook Pro" in the header search box
2. Click the "Search" button

**Expected Result:**

Pending Open question 7 - record: the page heading, the names and count of the tiles shown, and whether any tile contains only one of the words ("MacBook" without "Pro", or "Pro" without "MacBook").

---

### TC-22 — Open the second page of search results and keep the search term

| | |
|---|---|
| **ID** | TC-22 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Open the second page of search results and keep the search term |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "a" in the header search box
2. Click the "Search" button
3. Click page "2" in the pagination below the results

**Expected Result:**

1. The page heading still reads "Search - a"
2. Every product tile on page 2 has "a" (any case) in its name — if a tile matches only on its description, record it under Open question 5

---

### TC-23 — Search with a very long keyword shows the empty state without an error

| | |
|---|---|
| **ID** | TC-23 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search with a very long keyword shows the empty state without an error |
| **Preconditions** | User is on the store home page and the header search bar is visible |

**Steps:**

1. Enter "iMac" followed directly by 300 lowercase "x" characters (304 characters, no spaces) in the header search box
2. Click the "Search" button

**Expected Result:**

1. The results page shows "There is no product that matches the search criteria."
2. No server error or stack trace is displayed

---

### TC-24 — Search from a product page returns matching products

| | |
|---|---|
| **ID** | TC-24 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search from a product page returns matching products |
| **Preconditions** | User is on the MacBook product page (`index.php?route=product/product&product_id=43`) and the header search bar is visible |

**Steps:**

1. Enter "iMac" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The search results page opens with the heading "Search - iMac"
2. Every product tile shown has "iMac" in its name — the same products a home-page search returns (8 tiles on 2026-12-08)

---

### TC-25 — Search from the cart page returns matching products

| | |
|---|---|
| **ID** | TC-25 |
| **Jira** | not published |
| **Feature** | Product Search |
| **Summary** | Search from the cart page returns matching products |
| **Preconditions** | User is on the shopping cart page (`index.php?route=checkout/cart`) with an empty cart and the header search bar is visible |

**Steps:**

1. Enter "iMac" in the header search box
2. Click the "Search" button

**Expected Result:**

1. The search results page opens with the heading "Search - iMac"
2. Every product tile shown has "iMac" in its name — the same products a home-page search returns (8 tiles on 2026-12-08)

---

## Traceability

- `TC-01` -> `AC-01` - happy path, P1
- `TC-02` -> `AC-02` - happy path, P1
- `TC-03` -> `AC-03` - negative, P1
- `TC-04` -> `AC-04` - negative, P1 (blocked - see Open question 1)
- `TC-05` -> `AC-03` - negative, P2 (blocked - see Open question 2)
- `TC-06` -> `AC-01` - state, P2 ("any store page" half of `AC-01`)
- `TC-07` -> `AC-02` - negative, P2 (the "and" half of `AC-02`; data premise - see Open question 4)
- `TC-08` -> inferred (no AC) - data, P2
- `TC-09` -> inferred (no AC) - data, P2
- `TC-10` -> inferred (no AC) - state, P2
- `TC-11` -> `AC-02` - boundary, P3
- `TC-12` -> inferred (no AC) - data, P3
- `TC-13` -> inferred (no AC) - boundary, P3
- `TC-14` -> inferred (no AC) - state, P3
- `TC-15` -> inferred (no AC) - data, P3
- `TC-16` -> inferred (no AC) - non-functional (security), P1
- `TC-17` -> inferred (no AC) - non-functional (security), P1
- `TC-18` -> `AC-02` - data, P2 (blocked by PRAC-94; see Open questions 2 and 6)
- `TC-19` -> `AC-04` - negative, P2 (blocked - see Open question 1)
- `TC-20` -> `AC-01` - data, P2
- `TC-21` -> `AC-01` - data, P2 (blocked - see Open question 7)
- `TC-22` -> inferred (no AC) - boundary, P3
- `TC-23` -> inferred (no AC) - boundary, P3
- `TC-24` -> `AC-01` - state, P3 ("any store page" half of `AC-01`)
- `TC-25` -> `AC-01` - state, P3 ("any store page" half of `AC-01`)

Every acceptance criterion is covered by at least one P1 case. The eleven `inferred` cases
(`TC-08`, `TC-09`, `TC-10`, `TC-12`, `TC-13`, `TC-14`, `TC-15`, `TC-16`, `TC-17`, `TC-22`, `TC-23`)
are not required by the story — raise them with the team, since they may be gaps in the
acceptance criteria themselves rather than extra tests.

## Open questions for the team

1. **AC-04 does not match the live site.** On https://ecommerce-playground.lambdatest.io/ an
   empty search submission returns the full product listing, not a prompt to enter search
   criteria. TC-04 is written to the AC, so it will fail as specified. Either the AC is
   wrong or the site is — the automated step for this case is already parked at
   `Assert.Inconclusive` in [homePageSteps.cs:64-71](../SpecFlowSeleniumTests/StepDefinitions/homePageSteps.cs#L64-L71).
   *Live site 2026-12-09:* an empty submission no longer lists the catalogue — the results page
   shows the heading "Search -" and "There is no product that matches the search criteria."
   (0 products), but still no prompt to enter search criteria.
   *Corrected 2026-12-16:* the automated step is no longer parked at `Assert.Inconclusive`; it
   now calls `Assert.Ignore` (reported as skipped) in
   `SpecFlowSeleniumTests/StepDefinitions/homePageSteps.cs`.
2. **"Option to search subcategories" (AC-03, TC-05)** is not described precisely — is it a
   checkbox on the results page, a link, or a suggestion list? TC-05 needs the exact
   control and its label before it can be run as written.
   *Live site 2026-12-09:* the results page's "Search Criteria" panel has a "Search in
   subcategories" checkbox next to the category select; it is disabled (greyed out) while the
   category is "All Categories", so with the default search it cannot be selected.
3. **AC-02 does not say what happens when the keyword matches nothing in the chosen
   category** (TC-07). The case assumes the same empty-state message as AC-03; confirm.
4. **`TC-07`'s data premise is unconfirmed.** `TC-07` assumes no "iPhone" product belongs to
   "Laptops & Notebooks". *Noted 2026-12-08* (`BugReports/PRAC-1/README.md`, PRAC-94 report):
   searching "iPhone" with Laptops & Notebooks chosen in the results page's "Search Criteria"
   category select still returned products. Not investigated: either the catalogue puts an
   iPhone product in that category (then `TC-07` needs a different keyword) or the category
   filter does not restrict results (a bug). Confirm against the catalogue before running `TC-07`.
5. **What does "matching" mean in `AC-01`?** The AC says the search returns products matching
   the keyword but not which fields are searched: product name only, or also tags and
   description. `TC-01`, `TC-09` and `TC-22` assert on the name; a tile that matches only on its
   description would fail them. Confirm which fields count.
6. **Does `AC-02` with a parent category include its subcategories?** When the chosen category
   (e.g. "Laptops & Notebooks") has subcategories, should products that sit only in a
   subcategory be returned by default, only when "Search in subcategories" is ticked, or never?
   `TC-18` records the behaviour until this is settled.
7. **How is a multi-word keyword matched?** The story does not say whether "MacBook Pro" must
   match products containing every word, any word, or the exact phrase. `TC-21` records the
   behaviour until this is settled.

## Revision 2026-12-09

Reviewed against the redesigned site (run `TestRuns/PRAC-1/20261208-174905/`, reviewer notes). No case needed a presentation-drift change: all passing cases still match the live site.

- Open questions 1 and 2 — added what the live site does on 2026-12-09 (empty search now shows the empty-state message; "Search in subcategories" checkbox is disabled under "All Categories"); not resolved in the cases.
- Left unchanged because of a filed bug: TC-02 (PRAC-94), TC-07 (PRAC-94), TC-11 (PRAC-94, PRAC-95), TC-10 (PRAC-96).
- Left unchanged because of an open question: TC-04 (Open question 1), TC-05 (Open question 2).

## Revision 2026-12-14

Review fixes. No TC id was added, removed or renumbered; facts come from run `TestRuns/PRAC-1/20261208-174905/` and the existing live notes.

- `TC-05` — made independent: precondition is now the home page (no longer "a search that returned no products (`TC-03`)"); steps are now user actions (search "zzznonexistentproduct123", click "Search", click the "Search in subcategories" checkbox); ER reworded to quote the empty-state message and to check that the checkbox becomes checked. Still blocked by Open question 2.
- `TC-06` — ER: "same as `TC-01`" replaced with the observable result: heading "Search - iMac" and every tile named "iMac" (8 tiles on 2026-12-08).
- `TC-08` — ER: "same set as `TC-01`" replaced with every tile named "iMac" (8 tiles on 2026-12-08).
- `TC-11` — ER1: "results match `TC-01` exactly" replaced with every tile named "iMac" (8 tiles on 2026-12-08).
- `TC-12` — ER1: "same set as `TC-01`" replaced with every tile named "iMac" (8 tiles on 2026-12-08).
- `TC-13` — ER3: unobservable "raw input is not rendered back into the page markup" replaced with heading "Search - @#$%&" shown literally and no script runs (no dialog or pop-up).
- `TC-15` — ER: "same results as `TC-01`" replaced with heading "Search - iMac" and every tile named "iMac" (8 tiles on 2026-12-08); split into two numbered outcomes.
- `TC-07` — unchanged; its data premise is now Open question 4 (the 2026-12-08 note that "iPhone" in Laptops & Notebooks still returned products).
- Test data — added `imac`, `Mac`, `"  iMac  "`, `@#$%&`, "Search - iMac", "All Categories", "Blog" and "Search in subcategories"; `iMac` and `iPhone` rows annotated.
- Traceability — list lines now start with "- "; ids backticked; note corrected from "eight" to "seven" `inferred` cases and lists them.
- Open questions — added question 4 (`TC-07` data premise).
- Test data — `There is no product that matches the search criteria.` row: "no — already asserted in the suite" replaced with "confirmed live 2026-12-09", per the live note under Open question 1.

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. Cases were added only; no existing
TC id was changed, removed or renumbered.

- Added `TC-16` (P1, `<script>` keyword) and `TC-17` (P1, `<img onerror>` keyword) — security:
  no dialog, heading shows the term literally (heading echo recorded live for "Search - @#$%&"),
  empty-state message shown. Split into two cases, one payload each.
- Added `TC-18` (P2) — "Search in subcategories" with `MacBook` in `Laptops & Notebooks`; expected
  result pending Open questions 2 and 6; category tree needs a live check.
- Added `TC-19` (P2) — keyword of three spaces; pending Open question 1, same outcome as `TC-04`.
- Added `TC-20` (P2) — `Sony VAIO` (product 46 per CLAUDE.md) returns exactly one tile; the
  single-tile premise needs a live check.
- Added `TC-21` (P2) — multi-word keyword `MacBook Pro`; pending Open question 7; product
  existence needs a live check.
- Added `TC-22` (P3) — keyword `a`, page 2 keeps "Search - a" and name matches; pagination needs
  a live check.
- Added `TC-23` (P3) — 304-character keyword (`iMac` + 300 `x`) shows the empty state without a
  server error.
- Added `TC-24` (P3, from the MacBook product page) and `TC-25` (P3, from the cart page) —
  heading "Search - iMac". Split into two cases, one start page each; they extend `TC-06`
  (Blog) to other page types and do not duplicate it.
- New open questions: 5 (what "matching" means in `AC-01`), 6 (whether `AC-02` with a parent
  category includes subcategories), 7 (how a multi-word keyword is matched).
- Correction to Open question 1: the automated step for `TC-04` is no longer parked at
  `Assert.Inconclusive`; it now calls `Assert.Ignore` (reported as skipped) in
  `SpecFlowSeleniumTests/StepDefinitions/homePageSteps.cs`. The original text is left as written.
- Index, Traceability, Test data and the header case count (15 -> 25) updated.
- Nothing from the audit was skipped.
- Review fixes (test-case-reviewer, 2026-12-16): Index reordered P1, P2, P3; `TC-18` now names
  PRAC-94 (case note and Traceability); `Laptops & Notebooks` test-data row changed to "needs a
  live check" (PRAC-2 file records the category as "Laptops"); `TC-24`/`TC-25` ER gained "every
  tile has 'iMac' in its name"; `TC-17` payload put in backticks; test data gained "Search - Sony
  VAIO" and "Search - a", and "Search - iMac" now lists `TC-24`/`TC-25`; dated correction note
  added under Open question 1. No TC id changed. Re-review fixes (2026-12-16): `TC-16` step 1
  and expected result 2 put the `<script>` payload in backticks, as `TC-17` does.
- `TC-16`–`TC-25` are not yet automated (no scenarios in `search.feature`) and not yet published
  to Jira.
