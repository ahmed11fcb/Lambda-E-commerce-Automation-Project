# PRAC-21 — Sort and Paginate Product Listings

| | |
|---|---|
| Story | [PRAC-21](https://your-domain.atlassian.net/browse/PRAC-21) — Sort and Paginate Product Listings |
| Status | To Do |
| Priority | Medium |
| Feature | Product Sorting |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 28 (19 from AC, 9 inferred) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-66 … PRAC-75 (`TC-01`–`TC-10`); `TC-11`–`TC-28` not yet published |

> As a shopper, I want to sort a category's product listing and control the page size, So
> that I can browse large catalogs in the order and page size that suit me.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Laptops` | category listing (`path=18`), 75 products, 5 pages at the default page size, from AC-01..AC-04, where it is called "Laptops & Notebooks" | yes — 2026-12-09: heading, breadcrumb and category list now read "Laptops"; live shows "Showing 1 to 10 of 75 (8 Pages)" — default page size 10 is PRAC-103, the 15 / 5-page expectation is kept |
| `Sort By` | label of the sort dropdown | yes — confirmed live 2026-12-09 (no trailing colon since the redesign); the story calls it "Sort By" |
| `Show` | label of the page-size dropdown | yes — confirmed live 2026-12-09 (no trailing colon since the redesign). **AC-02 calls this control "Items Per Page"; the live store labels it "Show"** |
| `Price (Low > High)` | sort option, from AC-01, for `TC-01`, `TC-04`, `TC-09` and `TC-27` | yes — confirmed live, exact label |
| `Price (High > Low)` | sort option, for `TC-05` and `TC-12` | yes — confirmed live, exact label |
| `Name (A - Z)` | sort option, for `TC-06` and `TC-28` | yes — confirmed live, exact label |
| `15`, `25`, `50`, `75`, `100` | "Show" options; default is `15`, from AC-02. `TC-11` changes "Show" to "50" (on page 3) and `TC-26` to "75" | 2026-09-11 confirmed live. 2026-12-09: live offers `10`, `25`, `50`, `75`, `100` with default `10` — filed as PRAC-103, expectation kept |
| `Default` | the "Sort By" option selected on an unsorted listing: the starting sort in `TC-11`, `TC-12` and `TC-28`, and the order `TC-20` and `TC-21` compare the grid against | yes — confirmed live (selected on an unsorted listing; see the option set below the table) |
| `Showing 1 to 15 of 75 (5 Pages)` | result-count summary beside the pagination control, page 1 at the default page size, for `TC-25` | 2026-09-11 confirmed live, exact wording. 2026-12-09: differs — live shows "Showing 1 to 10 of 75 (8 Pages)" (PRAC-103), expectation kept |
| `Showing 1 to 50 of 75 (2 Pages)` | result summary after "Show" is changed to "50", for `TC-02` | not re-confirmed 2026-12-09 — `TC-02` stopped at its "15" precondition (PRAC-103) |
| `Showing 31 to 45 of 75 (5 Pages)` | result summary on page 3 at the default page size, for `TC-03` | 2026-12-09: differs — live shows "Showing 21 to 30 of 75 (8 Pages)" on page 3 (PRAC-103), expectation kept |
| `Showing 51 to 75 of 75 (2 Pages)` | result summary on page 2 at "Show" = "50", for `TC-07` and `TC-10` | yes — confirmed live 2026-12-09 (`TC-07`, `TC-10` passed) |
| `Showing 1 to 75 of 75 (1 Pages)` | result summary at "Show" = "100", with no page-number links, for `TC-08`; also at "Show" = "75" for `TC-26` | at "100": yes — confirmed live 2026-09-11 and 2026-12-09 (Open question 3). At "75": needs a live check |
| `Showing 16 to 30 of 75 (5 Pages)` | result summary on page 2 at the default page size, for `TC-22` and `TC-23` | needs a live check — derived from AC-02's default of 15; live default is 10 (PRAC-103) |
| `Showing 61 to 75 of 75 (5 Pages)` | result summary on page 5 at the default page size, for `TC-24` | needs a live check — derived from AC-02's default of 15; live default is 10 (PRAC-103) |
| `>`, `<`, `\|<`, `>\|` | labels of the next, previous, first and last page links in the pagination control, for `TC-22`–`TC-25` | needs a live check — labels not recorded in the repo |
| `page=99`, `page=0`, `page=-1` | out-of-range `page` values typed into the listing URL, for `TC-13`–`TC-15` | needs a live check — the store's response is not recorded (Open question 6) |
| `limit=0`, `limit=-5`, `limit=abc`, `limit=100000` | invalid `limit` values typed into the listing URL, for `TC-16`–`TC-19` | needs a live check — the store's response is not recorded (Open question 7) |
| `sort=p.price;DROP&order=xyz` | tampered sort/order values typed into the listing URL, for `TC-20` | needs a live check (Open question 8) |
| `sort=<script>alert(1)</script>` | script text typed into the `sort` URL parameter, for `TC-21` | needs a live check (Open question 8) |
| a "Laptops" product with a special price | product tile showing a special price next to a struck-through regular price, for `TC-27` | needs a live check — no special-price product is recorded in the repo; record its name and both prices before running `TC-27` |

Full sort option set observed live: `Default`, `Best sellers`, `Popular`, `Newest`,
`Name (A - Z)`, `Name (Z - A)`, `Price (Low > High)`, `Price (High > Low)`,
`Rating (Highest)`, `Rating (Lowest)`, `Model (A - Z)`, `Model (Z - A)`. `Default` is the
selected option on an unsorted listing.

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-66](https://your-domain.atlassian.net/browse/PRAC-66) | Sorting by "Price (Low > High)" reorders the grid from the lowest price upward | P1 |
| TC-02 | [PRAC-67](https://your-domain.atlassian.net/browse/PRAC-67) | Changing "Show" from 15 to 50 reloads the grid and updates the pagination control | P1 |
| TC-03 | [PRAC-68](https://your-domain.atlassian.net/browse/PRAC-68) | Clicking a later page number loads that page and updates the page indicator | P1 |
| TC-04 | [PRAC-69](https://your-domain.atlassian.net/browse/PRAC-69) | Preserve the selected sort order when navigating to a later page | P1 |
| TC-05 | [PRAC-70](https://your-domain.atlassian.net/browse/PRAC-70) | Sorting by "Price (High > Low)" reorders the grid from the highest price downward | P2 |
| TC-06 | [PRAC-71](https://your-domain.atlassian.net/browse/PRAC-71) | Sorting by "Name (A - Z)" orders the grid alphabetically by product name | P2 |
| TC-07 | [PRAC-72](https://your-domain.atlassian.net/browse/PRAC-72) | Show only the remaining partial set of products on the last page of a listing | P2 |
| TC-08 | [PRAC-73](https://your-domain.atlassian.net/browse/PRAC-73) | Remove the pagination links when the page size holds the whole listing | P2 |
| TC-11 | Not yet published | Change "Show" to "50" while on page 3 of the listing | P2 |
| TC-12 | Not yet published | Change "Sort By" to "Price (High > Low)" while on page 2 of the listing | P2 |
| TC-13 | Not yet published | Open the listing with an out-of-range page number "99" | P2 |
| TC-14 | Not yet published | Open the listing with page number "0" | P2 |
| TC-15 | Not yet published | Open the listing with a negative page number "-1" | P2 |
| TC-16 | Not yet published | Open the listing with page size "0" | P2 |
| TC-17 | Not yet published | Open the listing with a negative page size "-5" | P2 |
| TC-18 | Not yet published | Open the listing with a non-numeric page size "abc" | P2 |
| TC-19 | Not yet published | Open the listing with an oversized page size "100000" | P2 |
| TC-20 | Not yet published | Open the listing with SQL-like text in the sort and order URL parameters | P2 |
| TC-21 | Not yet published | Open the listing with script text in the sort URL parameter | P2 |
| TC-22 | Not yet published | Go to the next page with the next-page link | P2 |
| TC-23 | Not yet published | Go back one page with the previous-page link | P2 |
| TC-24 | Not yet published | Jump to the last page with the last-page link | P2 |
| TC-25 | Not yet published | Jump to the first page with the first-page link | P2 |
| TC-27 | Not yet published — Blocked: needs a live check to record the special-price product and prices | Order products with a special price by the special price under "Price (Low > High)" | P2 |
| TC-09 | [PRAC-74](https://your-domain.atlassian.net/browse/PRAC-74) | Refreshing the page after changing sort order and page size preserves both selections | P3 |
| TC-10 | [PRAC-75](https://your-domain.atlassian.net/browse/PRAC-75) | Preserve the selected "Show" value when navigating to a later page | P3 |
| TC-26 | Not yet published | Remove the pagination links when "Show" equals the listing size of 75 | P3 |
| TC-28 | Not yet published | Keep the grid order and the "Sort By" dropdown in agreement after browser Back | P3 |

---

## Test cases

### TC-01 — Sorting by "Price (Low > High)" reorders the grid from the lowest price upward

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-66](https://your-domain.atlassian.net/browse/PRAC-66) |
| **Feature** | Product Sorting |
| **Summary** | Sorting by "Price (Low > High)" reorders the grid from the lowest price upward |
| **Preconditions** | Shopper is viewing the "Laptops" category page, which holds 75 products across more than one page |

**Steps:**

1. Open the "Sort By" dropdown
2. Select "Price (Low > High)"

**Expected Result:**

1. The listing reloads with "Price (Low > High)" still selected in the "Sort By" dropdown
2. The first product tile carries the lowest price on the page, and every following tile is priced the same as or more than the one before it

---

### TC-02 — Changing "Show" from 15 to 50 reloads the grid and updates the pagination control

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-67](https://your-domain.atlassian.net/browse/PRAC-67) |
| **Feature** | Product Sorting |
| **Summary** | Changing "Show" from 15 to 50 reloads the grid and updates the pagination control |
| **Preconditions** | Shopper is viewing the "Laptops" category page with "Show" set to its default value of "15" |

**Steps:**

1. Open the "Show" dropdown
2. Select "50"

**Expected Result:**

1. The grid reloads showing 50 product tiles
2. The result summary reads "Showing 1 to 50 of 75 (2 Pages)" and the pagination control now offers 2 pages instead of 5

---

### TC-03 — Clicking a later page number loads that page and updates the page indicator

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-68](https://your-domain.atlassian.net/browse/PRAC-68) |
| **Feature** | Product Sorting |
| **Summary** | Clicking a later page number loads that page and updates the page indicator |
| **Preconditions** | Shopper is on page 1 of the paginated "Laptops" listing (5 pages at the default page size) |

**Steps:**

1. Click page number "3" in the pagination control

**Expected Result:**

1. The pagination control marks "3" as the current page
2. The result summary reads "Showing 31 to 45 of 75 (5 Pages)"
3. The products shown are not the products that were on page 1

---

### TC-04 — Preserve the selected sort order when navigating to a later page

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-69](https://your-domain.atlassian.net/browse/PRAC-69) |
| **Feature** | Product Sorting |
| **Summary** | Preserve the selected sort order when navigating to a later page |
| **Preconditions** | Shopper has selected "Price (Low > High)" in the "Sort By" dropdown on page 1 of the "Laptops" listing |

**Steps:**

1. Note the highest price shown on page 1
2. Click page number "2" in the pagination control

**Expected Result:**

1. The "Sort By" dropdown still shows "Price (Low > High)" on page 2
2. Page 2's prices continue the ascending order — its first price is the same as or higher than the last price on page 1

---

### TC-05 — Sorting by "Price (High > Low)" reorders the grid from the highest price downward

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-70](https://your-domain.atlassian.net/browse/PRAC-70) |
| **Feature** | Product Sorting |
| **Summary** | Sorting by "Price (High > Low)" reorders the grid from the highest price downward |
| **Preconditions** | Shopper is viewing the "Laptops" category page |

**Steps:**

1. Open the "Sort By" dropdown
2. Select "Price (High > Low)"

**Expected Result:**

1. The listing reloads with "Price (High > Low)" still selected in the "Sort By" dropdown
2. The first product tile carries the highest price on the page, and every following tile is priced the same as or less than the one before it

---

### TC-06 — Sorting by "Name (A - Z)" orders the grid alphabetically by product name

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-71](https://your-domain.atlassian.net/browse/PRAC-71) |
| **Feature** | Product Sorting |
| **Summary** | Sorting by "Name (A - Z)" orders the grid alphabetically by product name |
| **Preconditions** | Shopper is viewing the "Laptops" category page |

**Steps:**

1. Open the "Sort By" dropdown
2. Select "Name (A - Z)"

**Expected Result:**

1. The listing reloads with "Name (A - Z)" still selected in the "Sort By" dropdown
2. The product names shown on the page read in ascending alphabetical order

---

### TC-07 — Show only the remaining partial set of products on the last page of a listing

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-72](https://your-domain.atlassian.net/browse/PRAC-72) |
| **Feature** | Product Sorting |
| **Summary** | Show only the remaining partial set of products on the last page of a listing |
| **Preconditions** | Shopper is viewing the "Laptops" category page (75 products) with "Show" set to "50", so the listing spans 2 pages |

**Steps:**

1. Click the last page number in the pagination control

**Expected Result:**

1. The last page shows 25 product tiles, not a full 50
2. The result summary reads "Showing 51 to 75 of 75 (2 Pages)"

---

### TC-08 — Remove the pagination links when the page size holds the whole listing

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-73](https://your-domain.atlassian.net/browse/PRAC-73) |
| **Feature** | Product Sorting |
| **Summary** | Remove the pagination links when the page size holds the whole listing |
| **Preconditions** | Shopper is viewing the "Laptops" category page (75 products) with "Show" at its default value of "15" and a 5-page pagination control visible |

**Steps:**

1. Open the "Show" dropdown
2. Select "100"

**Expected Result:**

1. All 75 products are shown on one page
2. No page-number links remain — only the result summary, reading "Showing 1 to 75 of 75 (1 Pages)"

---

### TC-09 — Refreshing the page after changing sort order and page size preserves both selections

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-74](https://your-domain.atlassian.net/browse/PRAC-74) |
| **Feature** | Product Sorting |
| **Summary** | Refreshing the page after changing sort order and page size preserves both selections |
| **Preconditions** | Shopper has set "Sort By" to "Price (Low > High)" and "Show" to "50" on the "Laptops" listing |

**Steps:**

1. Refresh the browser page

**Expected Result:**

1. The "Sort By" dropdown still shows "Price (Low > High)"
2. The "Show" dropdown still shows "50"

---

### TC-10 — Preserve the selected "Show" value when navigating to a later page

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-75](https://your-domain.atlassian.net/browse/PRAC-75) |
| **Feature** | Product Sorting |
| **Summary** | Preserve the selected "Show" value when navigating to a later page |
| **Preconditions** | Shopper has set "Show" to "50" on the "Laptops" listing |

**Steps:**

1. Click page number "2" in the pagination control

**Expected Result:**

1. The "Show" dropdown still shows "50" on page 2
2. The result summary reads "Showing 51 to 75 of 75 (2 Pages)", so the 50-per-page size is still in force

---

### TC-11 — Change "Show" to "50" while on page 3 of the listing

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Change "Show" to "50" while on page 3 of the listing |
| **Preconditions** | Shopper is on page 3 of the "Laptops" listing with "Show" at its default value of "15" and "Sort By" at "Default" |

**Steps:**

1. Open the "Show" dropdown
2. Select "50"

**Expected Result:**

Pending Open question 5 - record: which page number the pagination control marks as current, the exact result summary text, and the URL's `page` value after the reload.

---

### TC-12 — Change "Sort By" to "Price (High > Low)" while on page 2 of the listing

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Change "Sort By" to "Price (High > Low)" while on page 2 of the listing |
| **Preconditions** | Shopper is on page 2 of the "Laptops" listing with "Show" at its default value of "15" and "Sort By" at "Default" |

**Steps:**

1. Open the "Sort By" dropdown
2. Select "Price (High > Low)"

**Expected Result:**

Pending Open question 5 - record: which page number the pagination control marks as current, the exact result summary text, and the URL's `page` value after the reload.

---

### TC-13 — Open the listing with an out-of-range page number "99"

| | |
|---|---|
| **ID** | TC-13 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with an out-of-range page number "99" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&page=99" in the browser address bar

**Expected Result:**

Pending Open question 6 - record: whether an error page, an empty grid, page 1 or the last page is shown; the exact result summary text and any message; and whether any server, PHP or SQL error text appears.

---

### TC-14 — Open the listing with page number "0"

| | |
|---|---|
| **ID** | TC-14 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with page number "0" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&page=0" in the browser address bar

**Expected Result:**

Pending Open question 6 - record: whether an error page, an empty grid or page 1 is shown; the exact result summary text and any message; and whether any server, PHP or SQL error text appears.

---

### TC-15 — Open the listing with a negative page number "-1"

| | |
|---|---|
| **ID** | TC-15 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with a negative page number "-1" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&page=-1" in the browser address bar

**Expected Result:**

Pending Open question 6 - record: whether an error page, an empty grid or page 1 is shown; the exact result summary text and any message; and whether any server, PHP or SQL error text appears.

---

### TC-16 — Open the listing with page size "0"

| | |
|---|---|
| **ID** | TC-16 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with page size "0" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&limit=0" in the browser address bar

**Expected Result:**

Pending Open question 7 - record: the number of product tiles shown, the exact result summary text, the value the "Show" dropdown displays, and whether an error page or any server, PHP or SQL error text appears.

---

### TC-17 — Open the listing with a negative page size "-5"

| | |
|---|---|
| **ID** | TC-17 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with a negative page size "-5" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&limit=-5" in the browser address bar

**Expected Result:**

Pending Open question 7 - record: the number of product tiles shown, the exact result summary text, the value the "Show" dropdown displays, and whether an error page or any server, PHP or SQL error text appears.

---

### TC-18 — Open the listing with a non-numeric page size "abc"

| | |
|---|---|
| **ID** | TC-18 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with a non-numeric page size "abc" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&limit=abc" in the browser address bar

**Expected Result:**

Pending Open question 7 - record: the number of product tiles shown, the exact result summary text, the value the "Show" dropdown displays, and whether an error page or any server, PHP or SQL error text appears.

---

### TC-19 — Open the listing with an oversized page size "100000"

| | |
|---|---|
| **ID** | TC-19 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with an oversized page size "100000" |
| **Preconditions** | Shopper has the store open in the browser; the "Laptops" listing has 75 products |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&limit=100000" in the browser address bar

**Expected Result:**

Pending Open question 7 - record: the number of product tiles shown, the exact result summary text, the value the "Show" dropdown displays, whether page-number links are shown, and whether an error page or any server, PHP or SQL error text appears.

---

### TC-20 — Open the listing with SQL-like text in the sort and order URL parameters

| | |
|---|---|
| **ID** | TC-20 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with SQL-like text in the sort and order URL parameters |
| **Preconditions** | Shopper has the store open in the browser |

**Steps:**

1. Open "https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&sort=p.price;DROP&order=xyz" in the browser address bar

**Expected Result:**

1. The "Laptops" listing page loads with product tiles, and no error page, SQL text (such as "SQL", "syntax" or "DROP") or PHP warning is shown
2. Pending Open question 8 - record: the option the "Sort By" dropdown displays and whether the grid order matches the "Default" order

---

### TC-21 — Open the listing with script text in the sort URL parameter

| | |
|---|---|
| **ID** | TC-21 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Open the listing with script text in the sort URL parameter |
| **Preconditions** | Shopper has the store open in the browser |

**Steps:**

1. Open `"https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&sort=<script>alert(1)</script>"` in the browser address bar

**Expected Result:**

1. No JavaScript alert dialog appears and the "Laptops" listing page loads with no error page or PHP warning
2. Pending Open question 8 - record: the option the "Sort By" dropdown displays and whether the grid order matches the "Default" order

---

### TC-22 — Go to the next page with the next-page link

| | |
|---|---|
| **ID** | TC-22 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Go to the next page with the next-page link |
| **Preconditions** | Shopper is on page 1 of the paginated "Laptops" listing (5 pages at the default page size) |

**Steps:**

1. Click the ">" link in the pagination control

**Expected Result:**

1. The pagination control marks "2" as the current page
2. The result summary reads "Showing 16 to 30 of 75 (5 Pages)"

---

### TC-23 — Go back one page with the previous-page link

| | |
|---|---|
| **ID** | TC-23 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Go back one page with the previous-page link |
| **Preconditions** | Shopper is on page 3 of the paginated "Laptops" listing (5 pages at the default page size) |

**Steps:**

1. Click the "<" link in the pagination control

**Expected Result:**

1. The pagination control marks "2" as the current page
2. The result summary reads "Showing 16 to 30 of 75 (5 Pages)"

---

### TC-24 — Jump to the last page with the last-page link

| | |
|---|---|
| **ID** | TC-24 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Jump to the last page with the last-page link |
| **Preconditions** | Shopper is on page 1 of the paginated "Laptops" listing (5 pages at the default page size) |

**Steps:**

1. Click the ">|" link in the pagination control

**Expected Result:**

1. The pagination control marks "5" as the current page
2. The result summary reads "Showing 61 to 75 of 75 (5 Pages)"

---

### TC-25 — Jump to the first page with the first-page link

| | |
|---|---|
| **ID** | TC-25 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Jump to the first page with the first-page link |
| **Preconditions** | Shopper is on page 3 of the paginated "Laptops" listing (5 pages at the default page size) |

**Steps:**

1. Click the "|<" link in the pagination control

**Expected Result:**

1. The pagination control marks "1" as the current page
2. The result summary reads "Showing 1 to 15 of 75 (5 Pages)"

---

### TC-26 — Remove the pagination links when "Show" equals the listing size of 75

| | |
|---|---|
| **ID** | TC-26 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Remove the pagination links when "Show" equals the listing size of 75 |
| **Preconditions** | Shopper is viewing the "Laptops" category page (75 products) with "Show" at its default value of "15" and a pagination control visible |

**Steps:**

1. Open the "Show" dropdown
2. Select "75"

**Expected Result:**

1. All 75 products are shown on one page
2. No page-number links remain — only the result summary, reading "Showing 1 to 75 of 75 (1 Pages)"

---

### TC-27 — Order products with a special price by the special price under "Price (Low > High)"

| | |
|---|---|
| **ID** | TC-27 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Order products with a special price by the special price under "Price (Low > High)" |
| **Preconditions** | Shopper is viewing the "Laptops" category page with "Show" set to "100"; at least one product in the listing shows a special price next to a struck-through regular price (product recorded in the test-data table) |

> **Blocked: needs a live check to record the special-price product and prices.** No special-price product, regular price or special price is recorded in the repo
> (test-data table), so this case cannot be run until a live check records them.

**Steps:**

1. Open the "Sort By" dropdown
2. Select "Price (Low > High)"

**Expected Result:**

Each special-price product sits in the ascending order according to its displayed special price, not its struck-through regular price — the price shown before it is the same or lower, and the price shown after it is the same or higher.

---

### TC-28 — Keep the grid order and the "Sort By" dropdown in agreement after browser Back

| | |
|---|---|
| **ID** | TC-28 |
| **Jira** | Not yet published |
| **Feature** | Product Sorting |
| **Summary** | Keep the grid order and the "Sort By" dropdown in agreement after browser Back |
| **Preconditions** | Shopper is on page 1 of the "Laptops" listing with "Sort By" at "Default" |

**Steps:**

1. Note the names of the first five product tiles
2. Select "Name (A - Z)" in the "Sort By" dropdown
3. Click the browser Back button

**Expected Result:**

1. The first five product tiles show the same names, in the same order, as noted in step 1
2. The "Sort By" dropdown shows "Default", matching that grid order

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - happy path, P1
TC-03 -> AC-03 - happy path, P1
TC-04 -> AC-04 - state, P1
TC-05 -> AC-01 - data, P2   (the second price sort order)
TC-06 -> AC-01 - data, P2   (a non-price sort order)
TC-07 -> AC-02 - boundary, P2
TC-08 -> AC-03 - boundary, P2   (rewritten, see Open question 3)
TC-09 -> AC-04 - state, P3  (refresh instead of pagination, same persistence question)
TC-10 -> AC-04 - state, P3  (page-size half of the same persistence question)
TC-11 -> AC-02 - state, P2   (page size changed mid-listing, Open question 5)
TC-12 -> AC-01 - state, P2   (sort changed mid-listing, Open question 5)
TC-13 -> inferred (no AC; nearest AC-03) - negative, P2   (page beyond the last, Open question 6)
TC-14 -> inferred (no AC; nearest AC-03) - negative, P2   (page 0, Open question 6)
TC-15 -> inferred (no AC; nearest AC-03) - negative, P2   (negative page, Open question 6)
TC-16 -> inferred (no AC; nearest AC-02) - negative, P2   (limit 0, Open question 7)
TC-17 -> inferred (no AC; nearest AC-02) - negative, P2   (negative limit, Open question 7)
TC-18 -> inferred (no AC; nearest AC-02) - negative, P2   (non-numeric limit, Open question 7)
TC-19 -> inferred (no AC; nearest AC-02) - negative, P2   (oversized limit, Open question 7)
TC-20 -> inferred (no AC; nearest AC-01) - negative / security, P2   (SQL-like sort/order, Open question 8)
TC-21 -> inferred (no AC; nearest AC-01) - negative / security, P2   (script in sort, Open question 8)
TC-22 -> AC-03 - happy path, P2   (next-page link)
TC-23 -> AC-03 - happy path, P2   (previous-page link)
TC-24 -> AC-03 - boundary, P2   (last-page link)
TC-25 -> AC-03 - boundary, P2   (first-page link)
TC-26 -> AC-02 - boundary, P3   (page size exactly equals the listing size)
TC-27 -> AC-01 - data / edge, P2   (special prices; blocked until a live check records the special-price product and prices)
TC-28 -> AC-01 - state, P3   (browser Back after sorting)
```

Every acceptance criterion is covered by at least one P1 case.

## Open questions for the team

Questions 1–3 were **answered on 2026-09-11** by inspecting the live category page
(`index.php?route=product/category&path=18`) directly; question 3 still needs a decision
from the team. Questions 4–8 were added on 2026-12-16 (coverage audit) and are open.

1. *(answered)* **AC-04's "needs verification" is resolved: both selections persist.** The
   listing keeps sort order and page size in the URL (`sort`, `order`, `limit`, `page`), and
   every page-number link on a sorted listing carries the active `sort`, `order` and `limit`
   forward. Verified against `path=18&sort=p.price&order=ASC&limit=50`: page 1 ends at
   $170.00 and page 2 opens at $170.00, so the ascending order runs unbroken across the page
   boundary, and page 2 still reports "Price (Low > High)" and "50" as its selected options.
   Nothing resets to default. TC-04, TC-09 and TC-10 are written to that confirmed
   behaviour. **AC-04's "Needs verification" note can now be removed from the story.**
2. *(answered)* **Both dropdowns apply immediately, with a full page navigation.** Each
   `<select>` carries `onchange="location = this.value;"` and each `<option>`'s value is the
   complete target URL, so there is no "Apply"/"Go" button and no AJAX partial update —
   selecting an option navigates. TC-01, TC-02, TC-05, TC-06 and TC-08 need no extra click,
   but every one of them must wait for a page load, not for an in-place grid swap.
3. *(answered — decision still needed)* **TC-08's original premise is impossible on this
   store: no category has fewer than 15 products.** Every category checked — Desktops (20),
   Laptops & Notebooks (18), Components (25), Tablets (57), Software (17), Phones & PDAs
   (24), Cameras (33), MP3 Players (34), and the Macs / Windows / Monitors / Mice and
   Trackballs / Printers subcategories — returns the same "Showing 1 to 15 of 75 (5 Pages)".
   The demo catalogue serves all 75 products to every category. TC-08 has therefore been
   rewritten to reach the same boundary from the other side: raise "Show" (labelled "Show:"
   on the 2026-09-11 site) to 100 so the
   whole 75-product listing fits one page. Confirmed live that at `limit=100` the
   `ul.pagination` element is not rendered at all and only "Showing 1 to 75 of 75 (1 Pages)"
   remains. Confirm this substitution is an acceptable reading of AC-03's boundary.
   **Live site on 2026-12-09:** every category (Desktops, Laptops, Components, Tablets,
   Software, Phones & PDAs, Cameras, MP3 Players) now returns "Showing 1 to 10 of 75
   (8 Pages)" — the default page size is 10 and "15" is no longer offered (PRAC-103) — so the
   premise still holds: no category fits on one default page. `limit=100` still renders no
   `ul.pagination` and only "Showing 1 to 75 of 75 (1 Pages)".
4. *(open)* **`AC-02` names the page-size control "Items Per Page"; the live store labels it
   "Show".** Is the AC wording to be corrected to "Show", or is a rename of the live label
   planned? All cases use the live label "Show". (Raised earlier only in "Notes from
   automating these cases".)
5. *(open)* **Which page does the shopper land on after changing "Sort By" or "Show" while
   on a later page?** `AC-01` and `AC-02` say the grid reloads but not whether the listing
   restarts at page 1 or keeps the current page number (and what happens when that page no
   longer exists at the new size). Affects `TC-11`, `TC-12`.
6. *(open)* **What should the listing show for an out-of-range page number** (`page=99`
   beyond the last page, `page=0`, `page=-1`)? `AC-03` covers valid page links only: page 1,
   the last page, an empty grid with a message, or an error page? Affects `TC-13`–`TC-15`.
7. *(open)* **What should the listing show for an invalid page size** (`limit=0`,
   `limit=-5`, `limit=abc`, `limit=100000`)? `AC-02` lists only the dropdown options: fall
   back to the default size, cap at a maximum, or show an error? Affects `TC-16`–`TC-19`.
8. *(open)* **What should the listing do with an unrecognised `sort` or `order` value?**
   Fall back to "Default" (and show "Default" in the "Sort By" dropdown), or something else?
   Affects `TC-20`, `TC-21`; their no-error / no-script outcomes are asserted regardless.

## Notes from automating these cases

- **"Items Per Page" does not exist under that name.** AC-02 names the control "Items Per
  Page"; the live store labels it **"Show"** (was "Show:" before the 2026-12 redesign). Same control, different label — either the AC
  wording is corrected or the team confirms a rename is planned. The test cases use the live
  label.
- **Both listing dropdowns are rendered twice.** The desktop copies sit in a row carrying
  `d-none d-md-block`; a duplicate mobile pair lives inside a `d-md-none` row. Automation
  must scope to the desktop copy, exactly as the PRAC-2 sidebar locators scope to
  `#mz-filter-0`, or a click lands on the hidden mobile duplicate.
- **The `<select>` ids are generated per page render** (`input-sort-212403`,
  `input-limit-212402`) and must never be used as locators. The stable hooks are the
  container classes `.content-sort-by` and `.content-product-limit`.
- **2026-12-09 (redesign):** the dropdowns are now rendered once, with stable ids
  `#input-sort` and `#input-limit`; `.content-sort-by` / `.content-product-limit` and the
  mobile duplicates no longer exist. The two notes directly above (dropdowns rendered twice,
  per-render `<select>` ids) describe the 2026-09-11 site.
- **Product names repeat heavily in the demo data** (eight consecutive "Apple Cinema 30" ..."
  tiles under "Name (A - Z)"), and so do prices. Every ordering assertion therefore has to
  allow equal neighbours — "ascending" means non-decreasing, not strictly increasing.

## Revision 2026-12-09

Re-checked against the redesigned site (run `TestRuns/PRAC-21/20261208-174905/`, live inspect 2026-12-09): the category is now labelled "Laptops" and the dropdown labels lost their colons ("Sort By", "Show"). Sort options, `Showing …` wording, pagination and persistence are unchanged.

- `TC-01` — precondition "Laptops & Notebooks" → "Laptops"; "Sort By:" → "Sort By" in step 1 and ER1.
- `TC-02` — precondition "Laptops & Notebooks" → "Laptops"; "Show:" → "Show". **Left unchanged:** default "15" and "5 pages" expectations (PRAC-103 — keep-the-story decision).
- `TC-03` — precondition "Laptops & Notebooks" → "Laptops". **Left unchanged:** "5 pages at the default page size" and ER2 "Showing 31 to 45 of 75 (5 Pages)" (PRAC-103).
- `TC-04` — precondition "Laptops & Notebooks" → "Laptops"; "Sort By:" → "Sort By" in precondition and ER1.
- `TC-05` — precondition "Laptops & Notebooks" → "Laptops"; "Sort By:" → "Sort By" in step 1 and ER1.
- `TC-06` — precondition "Laptops & Notebooks" → "Laptops"; "Sort By:" → "Sort By" in step 1 and ER1.
- `TC-07` — precondition "Laptops & Notebooks" → "Laptops"; "Show:" → "Show".
- `TC-08` — precondition "Laptops & Notebooks" → "Laptops"; "Show:" → "Show". **Left unchanged:** default "15" / 5-page precondition (PRAC-103); 100-per-page substitution still Open question 3.
- `TC-09` — precondition "Laptops & Notebooks" → "Laptops"; "Sort By:"/"Show:" → "Sort By"/"Show" in precondition and ERs.
- `TC-10` — precondition "Laptops & Notebooks" → "Laptops"; "Show:" → "Show" in precondition and ER1.
- Test data rows, Open question 3 and the automation notes updated with the 2026-12-09 live state.

## Revision 2026-12-14

Review fixes; no site behaviour re-checked (facts taken from `TestRuns/PRAC-21/20261209-revised/report.md` and Open question 3).

- `TC-04` — Summary reworded to start with a verb: "Preserve the selected sort order when navigating to a later page". Steps and expected result unchanged.
- `TC-07` — Summary reworded to start with a verb: "Show only the remaining partial set of products on the last page of a listing". Steps and expected result unchanged.
- `TC-08` — Summary reworded to start with a verb: "Remove the pagination links when the page size holds the whole listing". Steps and expected result unchanged.
- `TC-10` — Summary reworded to start with a verb: "Preserve the selected "Show" value when navigating to a later page". Steps and expected result unchanged.
- Test data — the `Showing 1 to 15 of 75 (5 Pages)` row no longer says "confirmed live" without a date: confirmed 2026-09-11; 2026-12-09 differs ("Showing 1 to 10 of 75 (8 Pages)"), PRAC-103, expectation kept.
- Test data — added the summary strings the cases assert: "Showing 1 to 50 of 75 (2 Pages)" (`TC-02`), "Showing 31 to 45 of 75 (5 Pages)" (`TC-03`), "Showing 51 to 75 of 75 (2 Pages)" (`TC-07`, `TC-10`), "Showing 1 to 75 of 75 (1 Pages)" (`TC-08`), each with its recorded live status.
- Notes from automating — the 2026-12-09 redesign note now follows the two 2026-09-11 notes it refers to and says "the two notes directly above".
- Open question 3 — "Show:" → "Show", marked as the label of the 2026-09-11 site.
- Left unchanged: `TC-03` still asserts three outcomes (page indicator, summary, different products) of a single click; they are one observation of the page change, so the case is not split.
- Header — "Cases 10 (4 from AC, 6 added)" → "10 (10 from AC, 0 inferred)": every case in Traceability is traced to an AC (`TC-01`–`TC-10`); same counting method as PRAC-22, PRAC-26 and PRAC-27.
- `TC-04` — Precondition now says the sort was selected "on page 1 of the "Laptops" listing", so step 1 ("the highest price shown on page 1") starts from a stated page. Steps and expected result unchanged.

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. No site behaviour re-checked; no existing case changed or renumbered.

- Added `TC-11` (P2, `AC-02`) and `TC-12` (P2, `AC-01`) — changing "Show" / "Sort By" on a later page; expected result pending Open question 5.
- Added `TC-13`–`TC-15` (P2, `AC-03`) — out-of-range `page` values `99`, `0`, `-1`, one case per value (per the test-design "one case per value" rule); pending Open question 6. (superseded by Review fixes below)
- Added `TC-16`–`TC-19` (P2, `AC-02`) — invalid `limit` values `0`, `-5`, `abc`, `100000`, one case per value; pending Open question 7. (superseded by Review fixes below)
- Added `TC-20`, `TC-21` (P2, `AC-01`, security) — tampered `sort`/`order`. No error page, no SQL text and no script dialog are asserted; the fallback sort order was not settled by the story, so it is pending Open question 8 instead of being asserted as "Default". (superseded by Review fixes below)
- Added `TC-22`–`TC-25` (P2, `AC-03`) — next, previous, last and first page links, split into one case per link so each checks one thing. Link labels and the derived 15-per-page summaries need a live check (test-data table; PRAC-103 changes the live default to 10).
- Added `TC-26` (P3, `AC-02`) — "Show" = "75", the exact-fit boundary next to `TC-08`'s "100"; not a duplicate of `TC-08`. Shares Open question 3's reading of the pagination boundary.
- Added `TC-27` (P2, `AC-01`) — special-price products sorted by the displayed special price. The special-price product is not recorded in the repo and needs a live check.
- Added `TC-28` (P3, `AC-01`) — browser Back after sorting; expected result follows Open question 2 (each sort choice is a full page navigation, so Back returns to the unsorted URL).
- New open questions: 4 (`AC-02` "Items Per Page" vs live "Show", moved up from the automation notes), 5 (landing page after a mid-listing sort/size change), 6 (out-of-range page), 7 (invalid page size), 8 (unrecognised sort/order fallback).
- Test data, Index, Traceability and the header case count (10 → 28) updated.
- Nothing proposed by the audit was skipped.
- `TC-11`–`TC-28` are **not yet automated** (no scenarios in a `.feature` file) and **not yet published to Jira**.
- Review fixes (test-case-reviewer, 2026-12-16): `TC-13`–`TC-21` re-traced as `inferred` (no AC; Open questions 6–8 say no AC covers URL tampering), nearest AC kept in the Traceability line, header 28 from AC → 19 from AC, 9 inferred; test data — `TC-25` removed from the "Showing 1 to 75 of 75 (1 Pages)" row and the duplicate "Showing 1 to 15 of 75 (5 Pages)" rows merged; Index reordered P1 → P2 → P3 and its Jira column now reads "Not yet published" like the case blocks; `TC-20`/`TC-21` summaries reworded from "Reject …" to "Open the listing with …", since the rejection is pending Open question 8. Steps and expected results unchanged. Left open: `TC-27` still needs a special-price product (name, both prices) recorded from a live check before it can run. Re-review fixes (2026-12-16): `TC-27` marked "Blocked: needs a live check to record the special-price product and prices" in its case block, Index and Traceability (no values invented); `TC-11`, `TC-12` and `TC-26` preconditions now give the default "Show" value as "15", as `TC-02` and `TC-08` do; test data — `Price (Low > High)` row names `TC-01`, `TC-04`, `TC-09`, `TC-27`, `Price (High > Low)` adds `TC-12`, `Name (A - Z)` adds `TC-28`, the "Show" options row names `TC-11` ("50") and `TC-26` ("75"), and a `Default` sort row added for `TC-11`, `TC-12`, `TC-20`, `TC-21`, `TC-28`.
