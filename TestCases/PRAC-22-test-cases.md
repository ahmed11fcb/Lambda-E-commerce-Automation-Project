# PRAC-22 — Compare Products Side by Side

| | |
|---|---|
| Story | [PRAC-22](https://your-domain.atlassian.net/browse/PRAC-22) — Compare Products Side by Side |
| Status | To Do |
| Priority | Medium |
| Feature | Product Compare |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 12 (7 from AC, 5 inferred) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-76 … PRAC-87 |

> As a shopper, I want to add products to a comparison list and view them side by side,
> So that I can decide between similar items before buying.

> **Read the open questions before running these cases.** Two things the acceptance criteria
> promise do not exist on the live store. There is **no Compare count in the header** — the
> header carries only a Compare icon linking to the compare page, with no number on it, so
> AC-02's "the header Compare count updates" cannot be observed there; the count is reported
> by the confirmation toast instead, as "Product Compare (N)". And the comparison table has
> **no row called "Specification"** — AC-03's third attribute is really a set of rows
> (Model, Brand, Availability, Summary, Weight, Dimensions). See Open questions 1 and 2.
>
> **2026-12-09:** the header Compare icon described above is gone as well — the header now
> carries only Wish List, My Account and Cart (bug [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104),
> Open question 1). The compare page is reached from the "Product Compare (N)" button in the
> add-to-compare toast, the Mega-nav "AddOns > Compare Products" link, or its URL
> `index.php?route=product/compare`.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Laptops` — `index.php?route=product/category&path=18` | the product listing page every "add from the listing" case starts on | verified 2026-12-09 — labelled "Laptops" since the redesign (was "Laptops & Notebooks"; see PRAC-21's 2026-12-09 revision); 75 products, now 10 per page by default (8 pages); set "Show" to `100` (`&limit=100`) to see them all on one page |
| `MacBook` — **product_id=43** | first product compared; on page 2 of the listing above at the default 10 per page | verified 2026-12-09 — the catalogue also holds later copies named "MacBook", "MacBook Air" and "MacBook Pro" (page 3); the first tile of each name in the default sort is the original product |
| `MacBook Air` — **product_id=44** | second product compared, same page of the same listing | verified |
| `MacBook Pro` — **product_id=45** | third product, used only by the four-product limit case | verified |
| `Sony VAIO` — **product_id=46** | fourth product, used only by the four-product limit case | verified |
| `Canon EOS 5D` — **product_id=30** | product from a different category (Cameras), for the data-variation case and as the fifth product in the limit case | verified 2026-12-09 — still listed on page 1 of the `Laptops` listing, which the demo data fills with the whole catalogue |
| `You have not chosen any products to compare.` | empty compare-list message | verified — exact text |
| `Continue` | button on the empty compare page, linking to `?route=common/home&language=en-gb` | verified 2026-12-09 — the link no longer carries `index.php` |
| `Compare this Product` | the control that adds a product; on the listing it is the icon button in the hover action bar, on the product page a labelled button | verified 2026-09-11 — `title="Compare this Product"` in both places. 2026-12-09: the product-page button is still there (`aria-label`); the listing tiles have none — bug [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105) |
| `Product Compare (N)` | the compared-product count, shown in the confirmation toast after every add | verified — **replaces the header count AC-02 names, which does not exist** |
| `Success: You have added <product> to your product comparison!` | confirmation text inside the toast | verified |
| `Product Comparison` | heading of the compare page, in both the empty and populated states | verified |
| `index.php?route=product/compare` | the compare page URL, used to open the compare page directly while the header icon is missing (PRAC-104) | verified 2026-12-08 run — `TC-05`, `TC-06` opened it this way and passed |
| `Product Details` | header of the comparison table | verified 2026-12-08 run (`TC-05`) |
| `$602.00` | "Price" row value for "MacBook" (product_id=43) | verified 2026-12-08 run (`TC-05`); also in CLAUDE.md "Live-site facts" |
| `$1,202.00` | "Price" row value for "MacBook Air" (product_id=44) | verified 2026-12-08 run — `TC-05` read it from the "MacBook Air" column. CLAUDE.md lists the same price for "Sony VAIO" (46) |
| `Based on 0 reviews.` | text in the "Rating" row under each product's star strip | verified 2026-12-08 run (`TC-05`) |
| Table rows `Product`, `Image`, `Price`, `Model`, `Brand`, `Availability`, `Rating`, `Summary`, `Weight`, `Dimensions (L x W x H)` | the attribute rows of the comparison table | verified 2026-09-11 — there is no `Specification` row |
| `4` | maximum number of products comparable at once | verified — adding a fifth keeps four columns and drops the first added |
| `Remove` | per-product link in the last row of the table (`route=product/compare&remove=<id>`) | verified |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-76](https://your-domain.atlassian.net/browse/PRAC-76) | Show the empty-state message on the compare page when no products have been added | P1 |
| TC-03 | [PRAC-78](https://your-domain.atlassian.net/browse/PRAC-78) | Adding two products from the product listing page adds both and reports a count of 2 | P1 |
| TC-05 | [PRAC-80](https://your-domain.atlassian.net/browse/PRAC-80) | Show the compared products side by side with their attribute rows on the compare page | P1 |
| TC-02 | [PRAC-77](https://your-domain.atlassian.net/browse/PRAC-77) | Return the shopper to the homepage when "Continue" is clicked on the empty compare page | P2 |
| TC-04 | [PRAC-79](https://your-domain.atlassian.net/browse/PRAC-79) | Adding a product from its product page adds it and reports a count of 1 | P2 |
| TC-06 | [PRAC-81](https://your-domain.atlassian.net/browse/PRAC-81) | Render the comparison table, not the empty-state message, for a single compared product | P2 |
| TC-07 | [PRAC-82](https://your-domain.atlassian.net/browse/PRAC-82) | Compare products from different categories in the same table as same-category ones | P2 |
| TC-09 | [PRAC-84](https://your-domain.atlassian.net/browse/PRAC-84) | Adding a fifth product keeps four columns and drops the first product added | P2 |
| TC-10 | [PRAC-85](https://your-domain.atlassian.net/browse/PRAC-85) | Removing a product from the comparison table drops its column | P2 |
| TC-11 | [PRAC-86](https://your-domain.atlassian.net/browse/PRAC-86) | Keep the comparison table after a refresh of the compare page | P2 |
| TC-12 | [PRAC-87](https://your-domain.atlassian.net/browse/PRAC-87) | Keep the comparison list after navigating to the homepage and back | P2 |
| TC-08 | [PRAC-83](https://your-domain.atlassian.net/browse/PRAC-83) | Adding the same product twice leaves one column and the count unchanged | P3 |

---

## Test cases

### TC-01 — Show the empty-state message on the compare page when no products have been added

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-76](https://your-domain.atlassian.net/browse/PRAC-76) |
| **Feature** | Product Compare |
| **Summary** | Show the empty-state message on the compare page when no products have been added |
| **Preconditions** | Shopper has a fresh session and has not added any product to compare |

**Steps:**

1. Click the Compare icon in the store header

**Expected Result:**

1. The compare page opens under the heading "Product Comparison"
2. The page reads "You have not chosen any products to compare."
3. A "Continue" button is shown, and no comparison table is rendered

*Step 1 is blocked by [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104): the header has no Compare icon (2026-12-09). Step kept — see Open question 1.*

---

### TC-02 — Return the shopper to the homepage when "Continue" is clicked on the empty compare page

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-77](https://your-domain.atlassian.net/browse/PRAC-77) |
| **Feature** | Product Compare |
| **Summary** | Return the shopper to the homepage when "Continue" is clicked on the empty compare page |
| **Preconditions** | Shopper has a fresh session with no product added to compare, and has opened the compare page (`index.php?route=product/compare`), which reads "You have not chosen any products to compare." |

**Steps:**

1. Click the "Continue" button

**Expected Result:**

The store homepage opens — the browser lands on `?route=common/home&language=en-gb`.

---

### TC-03 — Adding two products from the product listing page adds both and reports a count of 2

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-78](https://your-domain.atlassian.net/browse/PRAC-78) |
| **Feature** | Product Compare |
| **Summary** | Adding two products from the product listing page adds both and reports a count of 2 |
| **Preconditions** | Shopper is on the "Laptops" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list |

**Steps:**

1. Click "Compare this Product" on the first "MacBook" tile
2. Click "Compare this Product" on the first "MacBook Air" tile
3. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. After the first click the confirmation reads "Success: You have added MacBook to your product comparison!" and the count reads "Product Compare (1)"
2. After the second click the count reads "Product Compare (2)"
3. The compare page lists both "MacBook" and "MacBook Air" as columns

*The count is read from the confirmation toast, not from the header — the header has no count. See Open question 1.*

*Blocked by [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105): listing tiles have no "Compare this Product" control.*

---

### TC-04 — Adding a product from its product page adds it and reports a count of 1

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-79](https://your-domain.atlassian.net/browse/PRAC-79) |
| **Feature** | Product Compare |
| **Summary** | Adding a product from its product page adds it and reports a count of 1 |
| **Preconditions** | Shopper is on the "MacBook" product page (product_id=43) with an empty comparison list |

**Steps:**

1. Click the "Compare this Product" button on the product page
2. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. The confirmation reads "Success: You have added MacBook to your product comparison!" and the count reads "Product Compare (1)"
2. The compare page lists "MacBook" as its only column

---

### TC-05 — Show the compared products side by side with their attribute rows on the compare page

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-80](https://your-domain.atlassian.net/browse/PRAC-80) |
| **Feature** | Product Compare |
| **Summary** | Show the compared products side by side with their attribute rows on the compare page |
| **Preconditions** | Shopper has a fresh session with "MacBook" (product_id=43) and then "MacBook Air" (product_id=44) added to compare from their product pages, and no other product in the comparison list |

**Steps:**

1. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. "MacBook" and "MacBook Air" are shown as two columns of one table, under the "Product Details" header
2. The table carries a row for each of "Product", "Image", "Price", "Model", "Brand", "Availability", "Rating", "Summary", "Weight" and "Dimensions (L x W x H)"
3. The "Price" row shows "$602.00" for "MacBook" and "$1,202.00" for "MacBook Air"
4. The "Rating" row shows a star strip and "Based on 0 reviews." for each product

*AC-03 names "price, specification, rating". Price and rating are rows of their own; there is no "Specification" row — see Open question 2.*

---

### TC-06 — Render the comparison table, not the empty-state message, for a single compared product

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-81](https://your-domain.atlassian.net/browse/PRAC-81) |
| **Feature** | Product Compare |
| **Summary** | Render the comparison table, not the empty-state message, for a single compared product |
| **Preconditions** | Shopper has a fresh session with only "MacBook" (product_id=43) added to compare from its product page |

**Steps:**

1. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. The table is rendered with "MacBook" as its only product column and all of its attribute rows
2. The message "You have not chosen any products to compare." is **not** shown

---

### TC-07 — Compare products from different categories in the same table as same-category ones

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-82](https://your-domain.atlassian.net/browse/PRAC-82) |
| **Feature** | Product Compare |
| **Summary** | Compare products from different categories in the same table as same-category ones |
| **Preconditions** | Shopper is on the "Laptops" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list |

**Steps:**

1. Click "Compare this Product" on the first "MacBook" tile (a laptop)
2. Click "Compare this Product" on the "Canon EOS 5D" tile (a camera)
3. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. Both "MacBook" and "Canon EOS 5D" are shown as columns of the same table
2. The table carries a row for each of "Product", "Image", "Price", "Model", "Brand", "Availability", "Rating", "Summary", "Weight" and "Dimensions (L x W x H)", with no warning about mixing categories

*Blocked by [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105): listing tiles have no "Compare this Product" control.*

---

### TC-08 — Adding the same product twice leaves one column and the count unchanged

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-83](https://your-domain.atlassian.net/browse/PRAC-83) |
| **Feature** | Product Compare |
| **Summary** | Adding the same product twice leaves one column and the count unchanged |
| **Preconditions** | Shopper is on the "Laptops" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list |

**Steps:**

1. Click "Compare this Product" on the first "MacBook" tile
2. Click "Compare this Product" on the first "MacBook" tile again
3. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. The count still reads "Product Compare (1)" after the second click
2. The table shows "MacBook" exactly once

*Blocked by [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105): listing tiles have no "Compare this Product" control.*

---

### TC-09 — Adding a fifth product keeps four columns and drops the first product added

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-84](https://your-domain.atlassian.net/browse/PRAC-84) |
| **Feature** | Product Compare |
| **Summary** | Adding a fifth product keeps four columns and drops the first product added |
| **Preconditions** | Shopper is on the "Laptops" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list |

**Steps:**

1. Click "Compare this Product" on the first "MacBook" tile
2. Click "Compare this Product" on the first "MacBook Air" tile
3. Click "Compare this Product" on the first "MacBook Pro" tile
4. Click "Compare this Product" on the "Sony VAIO" tile
5. Click "Compare this Product" on the "Canon EOS 5D" tile
6. Open the compare page (`index.php?route=product/compare`)

**Expected Result:**

1. After step 4 the count reads "Product Compare (4)"
2. After step 5 the count still reads "Product Compare (4)" — the addition is accepted, not rejected
3. The table holds exactly four product columns: "MacBook Air", "MacBook Pro", "Sony VAIO" and "Canon EOS 5D"
4. "MacBook", the first product added, is no longer in the table

*Blocked by [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105): listing tiles have no "Compare this Product" control.*

---

### TC-10 — Removing a product from the comparison table drops its column

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-85](https://your-domain.atlassian.net/browse/PRAC-85) |
| **Feature** | Product Compare |
| **Summary** | Removing a product from the comparison table drops its column |
| **Preconditions** | Shopper has a fresh session with "MacBook" (product_id=43) and then "MacBook Air" (product_id=44) added to compare from their product pages, no other product in the comparison list, and is on the compare page (`index.php?route=product/compare`) |

**Steps:**

1. Click "Remove" in the "MacBook" column

**Expected Result:**

1. The compare page reloads with "MacBook Air" as its only product column
2. "MacBook" is no longer listed

---

### TC-11 — Keep the comparison table after a refresh of the compare page

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | [PRAC-86](https://your-domain.atlassian.net/browse/PRAC-86) |
| **Feature** | Product Compare |
| **Summary** | Keep the comparison table after a refresh of the compare page |
| **Preconditions** | Shopper has a fresh session with "MacBook" (product_id=43) and then "MacBook Air" (product_id=44) added to compare from their product pages, no other product in the comparison list, and is on the compare page (`index.php?route=product/compare`) |

**Steps:**

1. Refresh the browser page

**Expected Result:**

The table still shows "MacBook" and "MacBook Air" side by side, in the same order.

---

### TC-12 — Keep the comparison list after navigating to the homepage and back

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | [PRAC-87](https://your-domain.atlassian.net/browse/PRAC-87) |
| **Feature** | Product Compare |
| **Summary** | Keep the comparison list after navigating to the homepage and back |
| **Preconditions** | Shopper has a fresh session with "MacBook" (product_id=43) and then "MacBook Air" (product_id=44) added to compare from their product pages, and no other product in the comparison list |

**Steps:**

1. Open the store homepage
2. Click the Compare icon in the store header

**Expected Result:**

The compare page still shows "MacBook" and "MacBook Air" side by side, and the empty-state message is not shown.

*Step 2 is blocked by [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104): the header has no Compare icon (2026-12-09). Step kept — see Open question 1.*

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-01 - happy path, P2   (the "Continue" button half of AC-01)
TC-03 -> AC-02 - happy path, P1   (listing trigger; count asserted on the toast, not the header)
TC-04 -> AC-02 - happy path, P2   (product-page trigger)
TC-05 -> AC-03 - happy path, P1
TC-06 -> AC-03 - boundary, P2     (one product, the smallest table)
TC-07 -> AC-02/AC-03 - data, P2
TC-08 -> inferred (no AC) - negative, P3
TC-09 -> inferred (no AC) - boundary, P2
TC-10 -> inferred (no AC) - happy path, P2   (the "Remove" control)
TC-11 -> inferred (no AC) - state, P2
TC-12 -> inferred (no AC) - state, P2
```

Every acceptance criterion is covered by at least one P1 case. TC-08 to TC-12 have no AC
behind them — the duplicate guard, the four-product cap, the "Remove" control and the
persistence of the list are all real behaviours of the store that the story never mentions,
so they are worth raising as gaps in the acceptance criteria rather than as extra tests.

## Open questions for the team

1. **AC-02's "header Compare count" does not exist.** The header carries a Compare icon
   (`aria-label="Compare"`) that links straight to the compare page, with no number on it,
   and no element on any page renders a compare total. The count the store does report is in
   the confirmation toast raised by each add — "Product Compare (N)". TC-03, TC-04, TC-08 and
   TC-09 assert against the toast. Confirm whether the AC should be reworded to the toast, or
   whether a header count is genuinely missing and should be raised as a bug.
   *Live site 2026-12-09:* the header no longer carries a Compare icon at all — only Wish List,
   My Account and Cart (filed as [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104),
   which blocks TC-01 and TC-12). The count is still reported only by the toast, now raised in
   the page's notification box (`#notification-box-top`): "Success: You have added MacBook to your product comparison!"
   with a "Product Compare (N)" button that opens the compare page. The compare page is also
   linked from the Mega-nav "AddOns > Compare Products" menu.
2. **AC-03's "specification" is not a row of the comparison table.** The table's rows are
   Product, Image, Price, Model, Brand, Availability, Rating, Summary, Weight and
   Dimensions (L x W x H) — plus, for products that define them, extra rows grouped by
   attribute group (MacBook, for example, adds "Memory" and "Processor / No. of Cores").
   TC-05 asserts on the fixed rows. Confirm which of these the AC means by "specification"
   before the attribute-group rows are asserted on as well.
3. **The four-product cap is undocumented and silent.** Adding a fifth product succeeds and
   silently drops the first one — the shopper is given no warning that a product left the
   comparison (TC-09). Confirm that this is intended rather than a defect, and whether the
   cap should be stated in the story.
4. **The comparison list is session-scoped and the story never says so.** It survives
   refreshes and navigation (TC-11, TC-12) but is not tied to an account, so it is lost when
   the session ends and is not shared between devices. Confirm whether that is acceptable.

## Revision 2026-12-09

The store was re-themed after these cases were verified on 2026-09-11. Run reviewed: `TestRuns/PRAC-22/20261208-174905/`.

Changed (presentation drift; behaviour still meets the story):

- TC-02 — Expected Result URL: the "Continue" link now lands on `?route=common/home&language=en-gb`, not `index.php?route=common/home`.
- TC-03 — Precondition: the listing shows 10 per page, so "MacBook"/"MacBook Air" are no longer on page 1; "Show" set to 100. Still blocked by PRAC-105; expected result unchanged.
- TC-07 — Precondition: "Show" set to 100 (10-per-page listing). Still blocked by PRAC-105; expected result unchanged.
- TC-08 — Precondition: "Show" set to 100 (10-per-page listing). Still blocked by PRAC-105; expected result unchanged.
- TC-09 — Precondition: "Show" set to 100 (10-per-page listing). Still blocked by PRAC-105; expected result unchanged.
- Test data — listing size/page, the duplicate "MacBook" products, the "Continue" link and the missing listing control re-verified; Open question 1 records the missing header icon.

Left unchanged because of a filed bug:

- TC-01 — "Click the Compare icon in the store header": the icon is missing, [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104).
- TC-12 — same header Compare icon, [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104).
- TC-03, TC-07, TC-08, TC-09 — expected results and steps kept: listing tiles have no "Compare this Product" control, [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105).

Unchanged and still passing: TC-04, TC-05, TC-06, TC-10, TC-11.

## Revision 2026-12-14

Review fixes; no site behaviour re-checked. Facts taken from `TestRuns/PRAC-22/20261208-174905/` (plan, report, results) and CLAUDE.md "Live-site facts".

- Header — "Cases 12 (6 from AC, 6 added)" → "12 (7 from AC, 5 added)", matching Traceability (`TC-01`–`TC-07` AC-mapped, `TC-08`–`TC-12` inferred).
- Intro note — added a dated 2026-12-09 note: the header Compare icon is gone too (PRAC-104, Open question 1), and how the compare page is reached instead.
- Index — rows reordered P1 first (`TC-01`, `TC-03`, `TC-05`), then P2, then P3 (`TC-08`). No id changed.
- Test data — "Laptops & Notebooks" → "Laptops" (live label since the redesign, PRAC-21 revision 2026-12-09); added `index.php?route=product/compare`, "Product Details", "$602.00", "$1,202.00" (recorded for "MacBook Air" by the 2026-12-08 run of `TC-05`) and "Based on 0 reviews.".
- `TC-02` — Precondition no longer points at `TC-01`: states its own fresh session and opening the empty compare page by URL.
- `TC-03` — Precondition "Laptops & Notebooks" → "Laptops"; new step 3 "Open the compare page" so ER3 has a step behind it; ER3 "then lists" → "lists"; added a note that the case is blocked by PRAC-105.
- `TC-04` — New step 2 "Open the compare page" so ER2 has a step behind it; ER2 "then lists" → "lists".
- `TC-05` — Precondition no longer points at `TC-03`: "MacBook" (product_id=43) and "MacBook Air" (44) added from their product pages; compare-page URL added to step 1.
- `TC-06` — Precondition states the product page as the source of the add (product_id=43); compare-page URL added to step 1.
- `TC-07` — Precondition "Laptops & Notebooks" → "Laptops"; ER2 lists the attribute rows explicitly instead of "the same rows as `TC-05`"; compare-page URL added to step 3. Still blocked by PRAC-105.
- `TC-08` — Precondition "Laptops & Notebooks" → "Laptops"; compare-page URL added to step 3. Still blocked by PRAC-105.
- `TC-09` — Precondition "Laptops & Notebooks" → "Laptops"; step 1 (four clicks) split into steps 1–4, so the case now has 6 steps; ER1/ER2 refer to "step 4"/"step 5". Still blocked by PRAC-105.
- `TC-10` — Precondition no longer points at `TC-03` (own product-page setup, compare page by URL); Traceability type "negative" → "happy path".
- `TC-11` — Precondition no longer points at `TC-03` (own product-page setup, compare page by URL).
- `TC-12` — Precondition no longer points at `TC-03` (own product-page setup). Step 2 still clicks the header Compare icon — kept because of PRAC-104.
- Summaries reworded to start with a verb (index, case heading and Summary field), meaning unchanged; steps and expected results unchanged by this item:
  - `TC-01` — "Show the empty-state message on the compare page when no products have been added".
  - `TC-02` — "Return the shopper to the homepage when "Continue" is clicked on the empty compare page".
  - `TC-05` — "Show the compared products side by side with their attribute rows on the compare page".
  - `TC-06` — "Render the comparison table, not the empty-state message, for a single compared product".
  - `TC-07` — "Compare products from different categories in the same table as same-category ones".
  - `TC-11` — "Keep the comparison table after a refresh of the compare page" (was "… survives a refresh …").
  - `TC-12` — "Keep the comparison list after navigating to the homepage and back" (was "… survives navigating …").
- Header — "Cases 12 (7 from AC, 5 added)" → "12 (7 from AC, 5 inferred)", the same counting method as PRAC-21, PRAC-26 and PRAC-27 (Traceability: `TC-01`–`TC-07` traced to an AC, `TC-08`–`TC-12` inferred).
- `TC-03`, `TC-07`, `TC-08`, `TC-09` — steps now click "the first" "MacBook" / "MacBook Air" / "MacBook Pro" tile: with "Show" set to 100 the listing also holds later copies with the same names, and the first tile of each name is the original product (Test data, verified 2026-12-09). Expected results unchanged.
- `TC-07`, `TC-08`, `TC-09` — added the inline "Blocked by PRAC-105" note that `TC-03` already carried.
- `TC-01`, `TC-12` — added an inline note that the header-icon step (step 1 / step 2) is blocked by PRAC-104. Step kept.
