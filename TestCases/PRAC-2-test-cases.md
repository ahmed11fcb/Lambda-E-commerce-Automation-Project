# PRAC-2 — Faceted Product Filtering by Price and Attributes

| | |
|---|---|
| Story | [PRAC-2](https://your-domain.atlassian.net/browse/PRAC-2) — Faceted Product Filtering by Price and Attributes |
| Status | To Do |
| Priority | Medium |
| Feature | Product Filtering |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 29 (4 from AC, 7 added, 18 added 2026-12-16 from the coverage audit) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-31 … PRAC-41 (`TC-01`..`TC-11`); `TC-12`..`TC-29` not yet published |

> As a browsing customer, I want to filter listed products by price range, availability, and
> category sub-types, So that I can narrow down large product catalogs to items matching my
> budget and requirements.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Laptops` | category with many products (75 total) to filter (`path=18`), from AC-01..AC-04, where it is called "Laptops & Notebooks" | yes — confirmed live 2026-12-09: heading, breadcrumb and category list read "Laptops (75)"; only the browser title still says "Laptops & Notebooks" |
| 75 | unfiltered product total of `Laptops` (the "Showing" line reads "… of 75") | confirmed live 2026-12-09 ("Showing 1 to 10 of 75 (8 Pages)", PRAC-21 file) |
| `Price` | sidebar filter: two-handle slider bound to a minimum and a maximum number input; applies when an input is committed (focus leaves it), no "Apply" button | answered 2026-09-11 (Open questions 2 and 3); not re-observable while PRAC-97 is open |
| `98` / `2000` | catalogue bounds pre-filled in the price minimum / maximum inputs for `Laptops`: replaced in `TC-01`, `TC-05`, `TC-13`–`TC-19`, `TC-21`–`TC-25`; typed back in `TC-07`; asserted in `TC-20` expected result 2 | answered 2026-09-11 (Open question 2) |
| `500` / `1000` | price range typed into the minimum / maximum inputs (`TC-01`, `TC-03`, `TC-05`, `TC-07`, `TC-20`) | 2026-12-08: the URL `…&path=18&mz_fp=500-1000` returned "Showing 1 to 7 of 7 (1 Pages)" (PRAC-97 report) |
| `In stock` / `Out Of Stock` | availability filter checkboxes in the sidebar | yes — exact labels |
| `Apple` | a manufacturer checkbox filter value in the sidebar | yes — exact label and count badge |
| `Hewlett-Packard` | second manufacturer checkbox, for `TC-11` | yes — exact label |
| `Sony` | manufacturer whose single `Laptops` product is in stock, so "Out Of Stock" + "Sony" matches nothing (`TC-04`, `TC-26`) | answered 2026-09-11 (Open question 4, Notes from automating) |
| `Macs` / `Windows` | sub-category filter checkboxes in the sidebar | yes — exact labels; no case uses them yet (Open question 5) |
| "Clear Filters" | control AC-03 names to reset all active filters | answered 2026-09-11: the live control is an X icon tooltipped "Clear all" — label decision still open (Open question 1) |
| `There are no products to list in this category.` | message shown when a filter combination matches nothing (`TC-04`, `TC-26`; recorded if it appears in `TC-13`) | answered 2026-09-11 (Open question 4) |
| "Availability: Out Of Stock" | product-page availability line checked in `TC-02`, `TC-05` (must not appear) and `TC-08` (must appear) | format evidenced by a PRAC-3 run, not a PRAC-2 run: `TestRuns/PRAC-3/20261208-174905/report.md` (product page text "Availability: Out Of Stock") |
| "Brand: Apple" | product-page brand line checked in `TC-09` and `TC-11` | format evidenced by a PRAC-3 run, not a PRAC-2 run: `TestRuns/PRAC-3/20261208-174905/report.md` (MacBook Air page text "Brand: Apple") |
| "Brand: Hewlett-Packard" | product-page brand line checked in `TC-11` | yes — not observed in any run; only the "Brand: <name>" format is evidenced (PRAC-3 run above) |
| page "2" of the "In stock" results | pagination target in `TC-12`; assumes the "In stock" listing spans more than one page (more than 10 products at the default page size) | needs a live check — the "In stock" total was never recorded |
| `1000` / `500` | inverted range (minimum above maximum) for `TC-13` | made-up input; behaviour is Open question 7 |
| `abc` / `-50` / empty / `500.5` | invalid minimum-price inputs for `TC-14`..`TC-17` | made-up inputs; behaviour is Open question 7 |
| `MacBook` at "$602.00" incl. tax / "$500.00" ex tax | product on the range edges in `TC-18`, `TC-19`, `TC-25` | prices confirmed in CLAUDE.md (product id 43); **needs a live check** that `MacBook` is listed under `Laptops` |
| `500`-`602` / `501`-`601` / `602`-`602` | edge ranges around the `MacBook` prices (`TC-18`, `TC-19`, `TC-25`) | made-up inputs; which price is filtered and whether bounds are inclusive is Open question 6 |
| `97` / `0` / `2001` / `99999` | price bounds outside the pre-filled `98` / `2000` (`TC-21`..`TC-24`) | made-up inputs; needs a live check that the inputs accept values outside the slider |
| `In stock` + `Out Of Stock` together | both availability options checked in `TC-28` | needs a live check that every `Laptops` product has one of these two statuses; combination rule is Open question 8 |
| `<script>alert(1)</script>` | script payload in the `mz_fp` URL parameter (`TC-29`) | made-up input |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-31](https://your-domain.atlassian.net/browse/PRAC-31) | Adjusting the price slider range updates the grid to only products within that range | P1 |
| TC-02 | [PRAC-32](https://your-domain.atlassian.net/browse/PRAC-32) | Checking an availability filter checkbox reloads the grid with matching products | P1 |
| TC-03 | [PRAC-33](https://your-domain.atlassian.net/browse/PRAC-33) | Clicking "Clear Filters" resets the grid to show all products in the parent category | P1 |
| TC-04 | [PRAC-34](https://your-domain.atlassian.net/browse/PRAC-34) | A filter combination with zero matching products shows a no-results message | P1 |
| TC-29 | not published | Ignore a script payload in the price filter URL parameter | P1 |
| TC-05 | [PRAC-35](https://your-domain.atlassian.net/browse/PRAC-35) | Combining a price range and an availability filter narrows results to products satisfying both | P2 |
| TC-06 | [PRAC-36](https://your-domain.atlassian.net/browse/PRAC-36) | Manually deselecting every active filter checkbox also resets the grid | P2 |
| TC-07 | [PRAC-37](https://your-domain.atlassian.net/browse/PRAC-37) | Setting the price range to the full minimum-to-maximum span shows every product in the category | P2 |
| TC-08 | [PRAC-38](https://your-domain.atlassian.net/browse/PRAC-38) | Filtering by "Out Of Stock" availability returns only out-of-stock products | P2 |
| TC-09 | [PRAC-39](https://your-domain.atlassian.net/browse/PRAC-39) | Filtering by a manufacturer checkbox returns only that manufacturer's products | P2 |
| TC-12 | not published | Keep the "In stock" filter applied when moving to page 2 of the results | P2 |
| TC-13 | not published | Enter an inverted price range (minimum above maximum) | P2 |
| TC-14 | not published | Enter letters in the minimum price box | P2 |
| TC-15 | not published | Enter a negative number in the minimum price box | P2 |
| TC-16 | not published | Leave the minimum price box empty | P2 |
| TC-17 | not published | Enter a decimal value in the minimum price box | P2 |
| TC-18 | not published | Filter on a range whose edges equal the MacBook's two prices | P2 |
| TC-19 | not published | Filter on a range just inside the MacBook's two prices | P2 |
| TC-20 | not published | Clear every sidebar selection with "Clear Filters" | P2 |
| TC-10 | [PRAC-40](https://your-domain.atlassian.net/browse/PRAC-40) | Applied filters remain in effect after refreshing the results page | P3 |
| TC-11 | [PRAC-41](https://your-domain.atlassian.net/browse/PRAC-41) | Selecting a second manufacturer checkbox broadens results to include both manufacturers | P3 |
| TC-21 | not published | Show every product with a minimum price just below the catalogue bound | P3 |
| TC-22 | not published | Show every product with a minimum price of zero | P3 |
| TC-23 | not published | Show every product with a maximum price just above the catalogue bound | P3 |
| TC-24 | not published | Show every product with a very large maximum price | P3 |
| TC-25 | not published | Filter on a single-price range equal to the MacBook's price | P3 |
| TC-26 | not published | Recover from a zero-result filter combination with "Clear Filters" | P3 |
| TC-27 | not published | Restore the previous filter state with the browser Back button | P3 |
| TC-28 | not published | Show every product when both availability options are checked | P3 |

---

## Test cases

### TC-01 — Adjusting the price slider range updates the grid to only products within that range

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-31](https://your-domain.atlassian.net/browse/PRAC-31) |
| **Feature** | Product Filtering |
| **Summary** | Adjusting the price slider range updates the grid to only products within that range |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible |

**Steps:**

1. Replace "98" in the price filter's minimum box with "500"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "1000"
4. Press the Tab key

**Expected Result:**

1. The product grid updates without a full page reload
2. Every product shown has a price from "500" to "1000"

---

### TC-02 — Checking an availability filter checkbox reloads the grid with matching products

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-32](https://your-domain.atlassian.net/browse/PRAC-32) |
| **Feature** | Product Filtering |
| **Summary** | Checking an availability filter checkbox reloads the grid with matching products |
| **Preconditions** | Customer is viewing the "Laptops" category sidebar with no filters applied |

**Steps:**

1. Check the "In stock" checkbox in the sidebar
2. Open the product page of each product shown in the grid

**Expected Result:**

1. After step 1, the "In stock" checkbox stays checked and the "Showing" line reports fewer than 75 products
2. After step 2, no product page shows "Availability: Out Of Stock"

---

### TC-03 — Clicking "Clear Filters" resets the grid to show all products in the parent category

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-33](https://your-domain.atlassian.net/browse/PRAC-33) |
| **Feature** | Product Filtering |
| **Summary** | Clicking "Clear Filters" resets the grid to show all products in the parent category |
| **Preconditions** | The price range "500" to "1000" and the "In stock" filter are currently applied to the "Laptops" listing |

**Steps:**

1. Click the "Clear Filters" control

**Expected Result:**

1. All filter selections are cleared
2. The grid shows every product belonging to "Laptops" — the "Showing" line reads "of 75"

---

### TC-04 — A filter combination with zero matching products shows a no-results message

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-34](https://your-domain.atlassian.net/browse/PRAC-34) |
| **Feature** | Product Filtering |
| **Summary** | A filter combination with zero matching products shows a no-results message |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible |

**Steps:**

1. Check the "Out Of Stock" availability checkbox
2. Check the "Sony" manufacturer checkbox

**Expected Result:**

1. The grid shows "There are no products to list in this category."
2. No product tiles are displayed

---

### TC-05 — Combining a price range and an availability filter narrows results to products satisfying both

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-35](https://your-domain.atlassian.net/browse/PRAC-35) |
| **Feature** | Product Filtering |
| **Summary** | Combining a price range and an availability filter narrows results to products satisfying both |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible |

**Steps:**

1. Replace "98" in the price filter's minimum box with "500"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "1000"
4. Press the Tab key
5. Check the "In stock" checkbox
6. Open the product page of each product shown in the grid

**Expected Result:**

1. After step 5, every product shown has a price from "500" to "1000", and both the price range and "In stock" stay applied
2. After step 6, no product page shows "Availability: Out Of Stock"

---

### TC-06 — Manually deselecting every active filter checkbox also resets the grid

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-36](https://your-domain.atlassian.net/browse/PRAC-36) |
| **Feature** | Product Filtering |
| **Summary** | Manually deselecting every active filter checkbox also resets the grid |
| **Preconditions** | The "In stock" and "Apple" filter checkboxes are currently applied to the "Laptops" listing |

**Steps:**

1. Uncheck the "In stock" checkbox
2. Uncheck the "Apple" checkbox

**Expected Result:**

The grid shows every product belonging to "Laptops" — the "Showing" line reads "of 75".

---

### TC-07 — Setting the price range to the full minimum-to-maximum span shows every product in the category

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-37](https://your-domain.atlassian.net/browse/PRAC-37) |
| **Feature** | Product Filtering |
| **Summary** | Setting the price range to the full minimum-to-maximum span shows every product in the category |
| **Preconditions** | The price range "500" to "1000" is currently applied to the "Laptops" listing |

**Steps:**

1. Replace "500" in the price filter's minimum box with "98"
2. Press the Tab key
3. Replace "1000" in the price filter's maximum box with "2000"
4. Press the Tab key

**Expected Result:**

The grid shows every product belonging to "Laptops" — the "Showing" line reads "of 75".

---

### TC-08 — Filtering by "Out Of Stock" availability returns only out-of-stock products

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-38](https://your-domain.atlassian.net/browse/PRAC-38) |
| **Feature** | Product Filtering |
| **Summary** | Filtering by "Out Of Stock" availability returns only out-of-stock products |
| **Preconditions** | Customer is viewing the "Laptops" category sidebar with no filters applied |

**Steps:**

1. Check the "Out Of Stock" checkbox in the sidebar
2. Open the product page of each product shown in the grid

**Expected Result:**

1. After step 1, the "Out Of Stock" checkbox stays checked and the "Showing" line reports fewer than 75 products
2. After step 2, every product page shows "Availability: Out Of Stock"

---

### TC-09 — Filtering by a manufacturer checkbox returns only that manufacturer's products

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-39](https://your-domain.atlassian.net/browse/PRAC-39) |
| **Feature** | Product Filtering |
| **Summary** | Filtering by a manufacturer checkbox returns only that manufacturer's products |
| **Preconditions** | Customer is viewing the "Laptops" category sidebar with no filters applied |

**Steps:**

1. Check the "Apple" manufacturer checkbox in the sidebar
2. Open the product page of each product shown in the grid

**Expected Result:**

1. After step 1, the "Apple" checkbox stays checked and the "Showing" line reports fewer than 75 products
2. After step 2, every product page shows "Brand: Apple"

---

### TC-10 — Applied filters remain in effect after refreshing the results page

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-40](https://your-domain.atlassian.net/browse/PRAC-40) |
| **Feature** | Product Filtering |
| **Summary** | Applied filters remain in effect after refreshing the results page |
| **Preconditions** | The "In stock" filter checkbox is currently applied to the "Laptops" listing |

**Steps:**

1. Refresh the browser page

**Expected Result:**

1. The "In stock" checkbox is still shown as checked
2. The "Showing" line reports the same number of products as before the refresh

---

### TC-11 — Selecting a second manufacturer checkbox broadens results to include both manufacturers

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | [PRAC-41](https://your-domain.atlassian.net/browse/PRAC-41) |
| **Feature** | Product Filtering |
| **Summary** | Selecting a second manufacturer checkbox broadens results to include both manufacturers |
| **Preconditions** | The "Apple" manufacturer checkbox is currently applied to the "Laptops" listing |

**Steps:**

1. Additionally check the "Hewlett-Packard" manufacturer checkbox
2. Open the product page of each product shown in the grid

**Expected Result:**

1. After step 1, both the "Apple" and "Hewlett-Packard" checkboxes stay checked and the "Showing" line reports more products than with "Apple" alone
2. After step 2, every product page shows "Brand: Apple" or "Brand: Hewlett-Packard", and at least one of each appears

---

### TC-12 — Keep the "In stock" filter applied when moving to page 2 of the results

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Keep the "In stock" filter applied when moving to page 2 of the results |
| **Preconditions** | The "In stock" filter checkbox is currently applied to the "Laptops" listing, and its results span more than one page |

**Steps:**

1. Note the total in the "Showing" line ("of N")
2. Click page "2" in the pagination below the product grid

**Expected Result:**

1. The "In stock" checkbox is still shown as checked
2. The "Showing" line reads the same "of N" total noted in step 1

---

### TC-13 — Enter an inverted price range (minimum above maximum)

| | |
|---|---|
| **ID** | TC-13 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Enter an inverted price range (minimum above maximum) |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "1000"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "500"
4. Press the Tab key

**Expected Result:**

Pending Open question 7 - record: the values left in the minimum and maximum boxes after step 4 (kept, swapped or corrected), any validation message, the "Showing" line, and whether the no-results message "There are no products to list in this category." appears.

---

### TC-14 — Enter letters in the minimum price box

| | |
|---|---|
| **ID** | TC-14 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Enter letters in the minimum price box |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "abc"
2. Press the Tab key

**Expected Result:**

1. The "Laptops" category page stays displayed, with no error page or server error text
2. Pending Open question 7 - record: the value left in the minimum box, any validation message, and the "Showing" line

---

### TC-15 — Enter a negative number in the minimum price box

| | |
|---|---|
| **ID** | TC-15 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Enter a negative number in the minimum price box |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "-50"
2. Press the Tab key

**Expected Result:**

1. The "Laptops" category page stays displayed, with no error page or server error text
2. Pending Open question 7 - record: the value left in the minimum box, any validation message, and the "Showing" line

---

### TC-16 — Leave the minimum price box empty

| | |
|---|---|
| **ID** | TC-16 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Leave the minimum price box empty |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Delete "98" from the price filter's minimum box, leaving it empty
2. Press the Tab key

**Expected Result:**

1. The "Laptops" category page stays displayed, with no error page or server error text
2. Pending Open question 7 - record: whether the minimum box stays empty or is refilled (and with what), any validation message, and the "Showing" line

---

### TC-17 — Enter a decimal value in the minimum price box

| | |
|---|---|
| **ID** | TC-17 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Enter a decimal value in the minimum price box |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "500.5"
2. Press the Tab key

**Expected Result:**

1. The "Laptops" category page stays displayed, with no error page or server error text
2. Pending Open question 7 - record: the value left in the minimum box (kept, rounded or truncated), the `mz_fp` value in the URL, and the "Showing" line

---

### TC-18 — Filter on a range whose edges equal the MacBook's two prices

| | |
|---|---|
| **ID** | TC-18 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Filter on a range whose edges equal the MacBook's two prices |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied; "MacBook" ("$602.00" incl. tax, "$500.00" ex tax) is listed in "Laptops" |

**Steps:**

1. Replace "98" in the price filter's minimum box with "500"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "602"
4. Press the Tab key

**Expected Result:**

Pending Open question 6 - record: whether "MacBook" appears in the grid (with a range of exactly its ex-tax price "500" to its incl.-tax price "602", it is listed if the bounds are inclusive, whichever price is filtered).

---

### TC-19 — Filter on a range just inside the MacBook's two prices

| | |
|---|---|
| **ID** | TC-19 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Filter on a range just inside the MacBook's two prices |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied; "MacBook" ("$602.00" incl. tax, "$500.00" ex tax) is listed in "Laptops" |

**Steps:**

1. Replace "98" in the price filter's minimum box with "501"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "601"
4. Press the Tab key

**Expected Result:**

Pending Open question 6 - record: whether "MacBook" appears in the grid (both of its prices lie outside "501" to "601", so it should be absent whichever price is filtered; record it if it is listed).

---

### TC-20 — Clear every sidebar selection with "Clear Filters"

| | |
|---|---|
| **ID** | TC-20 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Clear every sidebar selection with "Clear Filters" |
| **Preconditions** | The price range "500" to "1000" and the "In stock" filter are currently applied to the "Laptops" listing |

**Steps:**

1. Click the "Clear Filters" control (on 2026-09-11 an X icon tooltipped "Clear all"; label is Open question 1)

**Expected Result:**

1. The "In stock" checkbox is unchecked
2. The price filter's minimum and maximum boxes show "98" and "2000"

---

### TC-21 — Show every product with a minimum price just below the catalogue bound

| | |
|---|---|
| **ID** | TC-21 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Show every product with a minimum price just below the catalogue bound |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "97"
2. Press the Tab key

**Expected Result:**

The "Showing" line reads "of 75".

---

### TC-22 — Show every product with a minimum price of zero

| | |
|---|---|
| **ID** | TC-22 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Show every product with a minimum price of zero |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "98" in the price filter's minimum box with "0"
2. Press the Tab key

**Expected Result:**

The "Showing" line reads "of 75".

---

### TC-23 — Show every product with a maximum price just above the catalogue bound

| | |
|---|---|
| **ID** | TC-23 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Show every product with a maximum price just above the catalogue bound |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "2000" in the price filter's maximum box with "2001"
2. Press the Tab key

**Expected Result:**

The "Showing" line reads "of 75".

---

### TC-24 — Show every product with a very large maximum price

| | |
|---|---|
| **ID** | TC-24 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Show every product with a very large maximum price |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied |

**Steps:**

1. Replace "2000" in the price filter's maximum box with "99999"
2. Press the Tab key

**Expected Result:**

The "Showing" line reads "of 75".

---

### TC-25 — Filter on a single-price range equal to the MacBook's price

| | |
|---|---|
| **ID** | TC-25 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Filter on a single-price range equal to the MacBook's price |
| **Preconditions** | Customer is viewing the "Laptops" category page with the left filter sidebar visible and no filters applied; "MacBook" ("$602.00" incl. tax) is listed in "Laptops" |

**Steps:**

1. Replace "98" in the price filter's minimum box with "602"
2. Press the Tab key
3. Replace "2000" in the price filter's maximum box with "602"
4. Press the Tab key

**Expected Result:**

Pending Open question 6 - record: whether "MacBook" appears in the grid (expected only if the filter uses the incl.-tax price and the bounds are inclusive) and the "Showing" line.

---

### TC-26 — Recover from a zero-result filter combination with "Clear Filters"

| | |
|---|---|
| **ID** | TC-26 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Recover from a zero-result filter combination with "Clear Filters" |
| **Preconditions** | The "Out Of Stock" and "Sony" filter checkboxes are currently applied to the "Laptops" listing, and the grid shows "There are no products to list in this category." |

**Steps:**

1. Click the "Clear Filters" control (on 2026-09-11 an X icon tooltipped "Clear all"; label is Open question 1)

**Expected Result:**

1. "There are no products to list in this category." is no longer shown
2. The "Showing" line reads "of 75"

---

### TC-27 — Restore the previous filter state with the browser Back button

| | |
|---|---|
| **ID** | TC-27 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Restore the previous filter state with the browser Back button |
| **Preconditions** | The "Apple" filter checkbox is currently applied to the "Laptops" listing |

**Steps:**

1. Note the total in the "Showing" line ("of N")
2. Check the "In stock" checkbox
3. Press the browser Back button

**Expected Result:**

Pending Open question 9 - record: which page or state Back returns to; if it returns to the "Laptops" listing, whether only "Apple" is checked ("In stock" unchecked) and whether the "Showing" line reads the "of N" total noted in step 1.

---

### TC-28 — Show every product when both availability options are checked

| | |
|---|---|
| **ID** | TC-28 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Show every product when both availability options are checked |
| **Preconditions** | Customer is viewing the "Laptops" category sidebar with no filters applied |

**Steps:**

1. Check the "In stock" checkbox
2. Check the "Out Of Stock" checkbox

**Expected Result:**

Pending Open question 8 - record: the "Showing" line total after step 2. It reads "of 75" only if options within one filter group combine with OR (as `TC-11` assumes) and every "Laptops" product is either "In stock" or "Out Of Stock" (not yet checked live).

---

### TC-29 — Ignore a script payload in the price filter URL parameter

| | |
|---|---|
| **ID** | TC-29 |
| **Jira** | not published |
| **Feature** | Product Filtering |
| **Summary** | Ignore a script payload in the price filter URL parameter |
| **Preconditions** | None |

**Steps:**

1. Open `https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18&mz_fp=<script>alert(1)</script>` in the browser

**Expected Result:**

1. No JavaScript alert dialog appears
2. Neither the price filter's minimum box nor its maximum box contains `<script>`

---

## Traceability

- `TC-01` -> `AC-01` - happy path, P1
- `TC-02` -> `AC-02` - happy path, P1
- `TC-03` -> `AC-03` - happy path, P1
- `TC-04` -> `AC-04` - negative, P1
- `TC-05` -> `AC-02` - data, P2 (combination of two different filter types)
- `TC-06` -> `AC-03` - happy path (alternate), P2 (deselect path to the same reset behaviour)
- `TC-07` -> `AC-01` - boundary, P2
- `TC-08` -> inferred (no AC) - data, P2
- `TC-09` -> inferred (no AC) - data, P2
- `TC-10` -> inferred (no AC) - state, P3
- `TC-11` -> inferred (no AC) - data, P3
- `TC-12` -> inferred (no AC) - state, P2 (filter kept across pagination)
- `TC-13` -> `AC-01` - negative, P2 (inverted range; Open question 7)
- `TC-14` -> `AC-01` - negative, P2 (letters; Open question 7)
- `TC-15` -> `AC-01` - negative, P2 (negative number; Open question 7)
- `TC-16` -> `AC-01` - negative, P2 (empty input; Open question 7)
- `TC-17` -> `AC-01` - negative, P2 (decimal input; Open question 7)
- `TC-18` -> `AC-01` - boundary, P2 (range edges on the product's prices; Open question 6)
- `TC-19` -> `AC-01` - boundary, P2 (just inside the product's prices; Open question 6)
- `TC-20` -> `AC-03` - happy path, P2 ("all selections cleared" clause)
- `TC-21` -> `AC-01` - boundary, P3 (minimum just below the catalogue bound)
- `TC-22` -> `AC-01` - boundary, P3 (minimum zero)
- `TC-23` -> `AC-01` - boundary, P3 (maximum just above the catalogue bound)
- `TC-24` -> `AC-01` - boundary, P3 (very large maximum)
- `TC-25` -> `AC-01` - boundary, P3 (single-price range; Open question 6)
- `TC-26` -> `AC-04` + `AC-03` - state, P3 (reset from the zero-result state)
- `TC-27` -> inferred (no AC) - state, P3 (browser Back; Open question 9)
- `TC-28` -> `AC-02` - edge, P3 (both availability options; pending Open question 8)
- `TC-29` -> inferred (no AC) - non-functional (security), P1 (aligned with PRAC-1's security cases `TC-16` / `TC-17`)
- Category sub-types (`Macs` / `Windows`) -> no AC and no case - see Open question 5

Every acceptance criterion is covered by at least one P1 case. The seven `inferred` cases
are not required by the story — raise them with the team, since they may be gaps in the
acceptance criteria rather than extra tests.

## Open questions for the team

Questions 1–4 were **answered on 2026-09-11** by inspecting the live category page
(`index.php?route=product/category&path=18`) directly while automating these cases; each
answer is recorded under its question, and only question 1 still needs a team decision.
Question 5 was added on 2026-12-14 and questions 6–10 on 2026-12-16; all are still open.

**Live site on 2026-12-09:** the category page (now headed "Laptops") renders **no filter
sidebar at all** — no Filter card, no "Clear all" X, no price slider or `mz_fp` inputs, no
availability/manufacturer checkboxes (filed as PRAC-97). None of the four answers below can be
re-observed through the UI until that is fixed; they describe the site as of 2026-09-11.

1. *(answered — decision still needed)* **AC-03's "Clear Filters" control does not exist
   under that name.** The Filter card header carries an X icon tooltipped **"Clear all"**
   (`[data-mz-reset='all']`), hidden until at least one filter is active; each filter group
   also has its own "Clear" X. TC-03 is automated against that icon. Either the AC's wording
   is corrected to "Clear all", or the team confirms a differently-labelled control is still
   to be built.
2. *(answered)* **The price filter is both a slider and a pair of inputs** — a two-handle
   `div[data-role='rangeslider']` wired to two visible number inputs, `mz_fp[min]` and
   `mz_fp[max]`, pre-filled with the catalogue bounds (98 and 2000 for this category).
   Typing into the inputs is the automatable path, used by TC-01, TC-05 and TC-07. An
   applied range shows in the URL as `mz_fp=<min>-<max>`.
3. *(answered)* **No "Apply"/"Filter" button is involved.** The sidebar filters apply on
   change — checking a box, or committing a price input, re-renders the listing on its own.
   TC-02, TC-05, TC-08, TC-09 and TC-11 need no extra click.
4. *(answered)* **The filtered listing does not reuse the search page's empty-state string.**
   A combination with no matches (e.g. "Out Of Stock" + manufacturer "Sony") renders
   **"There are no products to list in this category."**
5. *(open, added 2026-12-14)* **The story's "category sub-types" have no acceptance criterion
   and no case.** The As-a/I-want line promises filtering by "category sub-types", but
   `AC-01`..`AC-04` cover only price, availability and reset. The sidebar had a "Sub category"
   group on 2026-09-11 (see the superseded question 1 below) and the category list shows
   "- Macs (75)" and "- Windows (75)" under "Laptops". Should an AC be added for sub-category
   filtering, and what should checking "Macs" show? No case is written until the team answers.
6. *(open, added 2026-12-16)* **Which price does `AC-01` filter on, and are the bounds
   inclusive?** A product has an incl.-tax price, an ex-tax price and possibly a special price
   (e.g. `MacBook`: "$602.00" incl. tax, "$500.00" ex tax). `AC-01` says only "within the
   range". Affects `TC-18`, `TC-19`, `TC-25` (and the edges of `TC-01`, `TC-05`).
7. *(open, added 2026-12-16)* **What should happen with an inverted or invalid price range?**
   Minimum above maximum (`1000` / `500`), letters (`abc`), a negative number (`-50`), an empty
   box, or a decimal (`500.5`): reject with a message, correct/swap the values, or ignore the
   input? `AC-01` assumes a valid range. Affects `TC-13`..`TC-17`.
8. *(open, added 2026-12-16)* **How do filters combine?** The existing cases assume OR within
   one group (`TC-11`: two manufacturers broaden the results) and AND across groups (`TC-04`,
   `TC-05`), and `TC-28` assumes the same, but no AC states it. Please confirm. `TC-28`'s
   "of 75" also assumes every "Laptops" product is either "In stock" or "Out Of Stock"
   (no third status such as "Pre-Order" or "2-3 Days"); please confirm that too, or a live
   check must. `TC-28` is pending until then.
9. *(open, added 2026-12-16)* **Does each filter change add a browser history entry?** Filters
   apply in place without an "Apply" button (Open question 3), so it is not settled whether the
   Back button returns to the previous filter state or leaves the listing. Affects `TC-27`.
10. *(open, added 2026-12-16, for the feature-file owner)* **The `productListing.feature`
    header does not match PRAC-2's story text.** It adds "and sort or paginate the results",
    which is not in PRAC-2's As-a/I-want line. Either the header is trimmed to the story
    verbatim, or sorting/pagination belongs to a different story and is tested there.

## Notes from automating these cases

- **Stock status and manufacturer are not rendered on a product tile** — the category grid
  shows only a name and a price. "Every product shown is marked in stock" (TC-02, TC-08) and
  "every product is made by Apple" (TC-09) therefore cannot be read off the listing, so the
  automated scenarios assert what is observable instead: the filter stays selected and the
  listing shrinks below the unfiltered category total of 75. Checking the real stock status
  or brand of each result needs a per-product page visit or a data-layer check.
- **TC-04's steps could not be reproduced exactly as written.** Every price band inside
  Laptops & Notebooks still matches at least one product, so a narrow price range plus
  "Out Of Stock" does not empty the grid. The automated scenario reaches the same
  zero-result state with "Out Of Stock" + "Sony" (Sony's single product in this category is
  in stock). The behaviour AC-04 describes is unchanged. *(2026-12-14: `TC-04`'s steps now use
  that combination.)*

### Superseded wording of the questions above

1. **No "Clear Filters" control was found on the live category page.** AC-03 assumes one
   exists ("clicks 'Clear Filters' or deselects all filter checkboxes"). Static inspection
   of https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18
   turned up sidebar filters (Price, Manufacturer, Sub category, Color, Availability, Size,
   Discount, Rating) but no visible reset button or "remove filter" chip. TC-03 is written
   to the AC as given; TC-06 covers the manual-deselect half of the same AC in case no
   button exists. Confirm the exact control (and its exact label) on the live site before
   automating TC-03.
2. **The price filter's interaction mechanic is unconfirmed.** Two static passes over the
   same page disagreed — one described a two-handle slider, the other described two plain
   number inputs with "to" between them ("Price [___] to [___]"). It may be both (a slider
   bound to visible inputs). TC-01 and TC-07 need the exact drag-vs-type mechanic confirmed
   on the live store before they can be automated.
3. **Whether checking a filter checkbox reloads the grid immediately (AJAX) or requires an
   extra "Apply"/"Filter" button click is unconfirmed** from static inspection. This affects
   TC-02, TC-05, TC-08, TC-09, and TC-11 — confirm on the live site whether an additional
   click step is needed after checking a box.
4. **The exact wording of the "no products match" message (AC-04, TC-04) is unconfirmed**
   for the filtered-grid case. The search feature's known empty-state message is "There is
   no product that matches the search criteria." — it is plausible the filtered listing
   reuses the same string, but this needs confirming directly on the live site rather than
   assumed, since the filter grid is a different code path from keyword search.

## Revision 2026-12-09

Re-checked against the redesigned site (run `TestRuns/PRAC-2/20261208-174905/`, live inspect 2026-12-09). Filter expectations are unchanged in every case: the whole filter sidebar is missing (PRAC-97), so all 11 cases are expected to keep failing until it is restored. Only the category name was updated.

- `TC-01` — precondition: category "Laptops & Notebooks" → "Laptops" (heading/breadcrumb/category list renamed); filter steps and ERs kept (PRAC-97).
- `TC-02` — precondition: "Laptops & Notebooks" → "Laptops"; "In stock" step/ER kept (PRAC-97).
- `TC-03` — precondition and ER2: "Laptops & Notebooks" → "Laptops"; "Clear Filters" step/ER kept (PRAC-97; label still Open question 1).
- `TC-04` — precondition: "Laptops & Notebooks" → "Laptops"; filter steps/no-results ERs kept (PRAC-97).
- `TC-05` — precondition: "Laptops & Notebooks" → "Laptops"; price + "In stock" ER kept (PRAC-97).
- `TC-06` — precondition and ER: "Laptops & Notebooks" → "Laptops"; deselect steps kept (PRAC-97).
- `TC-07` — precondition: "Laptops & Notebooks" → "Laptops"; full-range price ER kept (PRAC-97).
- `TC-08` — precondition: "Laptops & Notebooks" → "Laptops"; "Out Of Stock" ER kept (PRAC-97).
- `TC-09` — precondition: "Laptops & Notebooks" → "Laptops"; "Apple" ER kept (PRAC-97).
- `TC-10` — precondition: "Laptops & Notebooks" → "Laptops"; refresh-persistence ERs kept (PRAC-97).
- `TC-11` — precondition: "Laptops & Notebooks" → "Laptops"; "Apple" + "Hewlett-Packard" ER kept (PRAC-97).
- Test data `Laptops` row and the Open questions note updated with the 2026-12-09 live state.

## Revision 2026-12-14

Review fixes: the answers to Open questions 2–4 are now used in the cases. No TC id was added, removed or renumbered. **PRAC-97 (no filter sidebar) still blocks every case on the live site**; the expectations stay as the AC require, and the values below come from the 2026-09-11 answers and the 2026-12-08 URL probe recorded in PRAC-97.

- `TC-01` — steps: "adjust upward/downward" replaced with typing "500" into the minimum box and "1000" into the maximum box (replacing the pre-filled "98" / "2000"), each committed with Tab (Open questions 2 and 3); ER2 now quotes the range.
- `TC-02` — ER: "marked as in stock" is not shown on a tile (Notes from automating); added step 2 (open each result's product page) and rewrote the ER to observable checks: checkbox stays checked, "Showing" count below 75, no product page shows "Availability: Out Of Stock".
- `TC-03` — precondition: "a price range" → the range "500" to "1000"; ER2 now names the check (the "Showing" line reads "of 75"). "Clear Filters" label still Open question 1.
- `TC-04` — steps: the unreproducible "narrow price range" replaced with the recorded combination "Out Of Stock" + "Sony"; ER1 now quotes "There are no products to list in this category." (Open question 4).
- `TC-05` — steps: "a range that matches several products" → "500" to "1000" (7 products on 2026-12-08); added step 6 (open each product page); ER split into the price/filter check and "no product page shows "Availability: Out Of Stock"".
- `TC-06` — traceability type "negative" → "happy path (alternate)" (it is `AC-03`'s deselect path). Steps and ER unchanged.
- `TC-07` — steps: "lowest/highest available value" → "98" and "2000" (catalogue bounds, Open question 2); ER now names the check (the "Showing" line reads "of 75").
- `TC-08` — ER: "marked as out of stock" not observable on a tile; added step 2 (open each product page); ER now "every product page shows "Availability: Out Of Stock"".
- `TC-09` — ER: "made by Apple" not observable on a tile; added step 2 (open each product page); ER now "every product page shows "Brand: Apple"".
- `TC-10` — ER2: "only in-stock products" (not observable on a tile) → the "Showing" count is the same as before the refresh.
- `TC-11` — ER: manufacturer not observable on a tile; added step 2 (open each product page); ER now "Brand: Apple" or "Brand: Hewlett-Packard", at least one of each.
- Test data — updated the stale `Price`, "Clear Filters" and no-results-message rows with the Open-question answers; added 75 (category total), `98` / `2000`, `500` / `1000`, `Hewlett-Packard`, `Sony`.
- Traceability — list lines now start with "- " and ids are backticked; added a line for the uncovered category sub-types.
- Open questions — added question 5 (category sub-types `Macs` / `Windows` have no AC and no case).
- `TC-06` — ER: "the same set shown before any filter was applied" replaced with the exact check: the "Showing" line reads "of 75" (as in `TC-03` and `TC-07`).
- `TC-07` — precondition: the range "500" to "1000" is now applied first, and the steps replace those values with "98" / "2000", so the case no longer types the pre-filled bounds into boxes already holding them (a trivial pass). ER reworded to match `TC-03`/`TC-06` ("Showing" line reads "of 75").
- Test data — added the product-page strings the cases assert: "Availability: Out Of Stock" (`TC-02`, `TC-05`, `TC-08`), "Brand: Apple" (`TC-09`, `TC-11`) and "Brand: Hewlett-Packard" (`TC-11`); their format is evidenced by run `TestRuns/PRAC-3/20261208-174905/report.md`, not by a PRAC-2 run ("Brand: Hewlett-Packard" itself was not observed).
- Open questions — reworded the garbled intro sentence (questions 1–4 answered 2026-09-11, only question 1 needs a decision; question 5 open).

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. Cases were added only; no existing case was rewritten or renumbered. **PRAC-97 (no filter sidebar) still blocks every case on the live site**; the new cases keep the story's expectations like the existing ones. `TC-12`..`TC-29` are **not yet automated** (no scenario in `productListing.feature`) and **not yet published to Jira**.

- Added `TC-12` (P2, state) — "In stock" kept on page 2 with the same "of N" total.
- Added `TC-13` (P2, negative `AC-01`) — inverted range `1000` / `500`; expected pending Open question 7.
- Added `TC-14`..`TC-17` (P2, negative `AC-01`) — one case per invalid minimum value (`abc`, `-50`, empty, `500.5`), so a failure points to one value. ER1 (no error page) is settled; ER2 is pending Open question 7.
- Added `TC-18` / `TC-19` (P2, boundary `AC-01`) — ranges `500`-`602` and `501`-`601` around the `MacBook` prices; pending Open question 6.
- Added `TC-20` (P2, `AC-03`) — the "all selections cleared" clause: after "Clear Filters", "In stock" is unchecked and the price boxes show "98" / "2000". `TC-03` expected result 1 already says "All filter selections are cleared" but not how to observe it; `TC-20` makes that result observable (`TC-06` checks only the "of 75" total). It was added as a separate case instead of rewriting them. Recommended: once the team agrees, give `TC-06` the same checkbox check (the price boxes are not touched in `TC-06`).
- Added `TC-21`..`TC-24` (P3, boundary `AC-01`) — bounds outside the slider, one per value (`97`, `0`, `2001`, `99999`), the other bound left at its pre-filled value; "of 75".
- Added `TC-25` (P3, boundary `AC-01`) — single-price range `602`-`602`; pending Open question 6.
- Added `TC-26` (P3, `AC-04` + `AC-03`) — "Clear Filters" from the zero-result state ("Out Of Stock" + "Sony").
- Added `TC-27` (P3, state) — browser Back after "Apple" then "In stock". The audit's expected result (only "Apple" checked) is not settled, since filters apply in place, so it is pending new Open question 9.
- Added `TC-28` (P3, edge `AC-02`) — both availability options checked; pending Open question 8 (see review fixes below).
- Added `TC-29` (P1 after review, non-functional security) — script payload in `mz_fp`; no alert, no markup in the price boxes.
- Open questions — added 6 (which price `AC-01` filters on; inclusive bounds), 7 (inverted/invalid ranges), 8 (OR within a group, AND across groups), 9 (browser Back and filter history; not in the audit list, needed for `TC-27`), 10 (`productListing.feature` header adds "sort or paginate", not in PRAC-2's story text; for the feature-file owner).
- Test data — added rows for the pagination target, the inverted and invalid inputs, `MacBook` and its edge ranges, the out-of-slider bounds and the script payload. Marked "needs a live check": that the "In stock" results span more than one page, that `MacBook` is listed under `Laptops`, and that the inputs accept values outside the slider.
- Skipped: nothing from the audit list. The ten proposed cases became 18 because multi-value proposals (invalid inputs, out-of-slider bounds, edge ranges) were split into one case per value.
- Review fixes (test-case-reviewer, 2026-12-16): Index reordered P1, P2, P3 (ids ascending within each). `TC-28` expected result made "Pending Open question 8 - record: …" (it relied on the unconfirmed OR-within-group rule and on every product being "In stock" or "Out Of Stock"); Open question 8 and Test data extended with that stock-status assumption. `TC-20` bullet above corrected: `TC-03` ER1 already states "All filter selections are cleared"; `TC-20` makes it observable. `TC-20` / `TC-26` steps now point to Open question 1 ("Clear all" label). `TC-29` raised P3 → P1 to match PRAC-1's security cases (`TC-16` / `TC-17`). Re-review fixes (2026-12-16): `TC-29` expected result 2 puts `<script>` in backticks; Test data "Used as" lists checked against the case bodies — `98` / `2000` now lists `TC-01`, `TC-05`, `TC-07`, `TC-13`–`TC-25` (asserted in `TC-20`), `500` / `1000` adds `TC-07` and `TC-20`, `Sony` adds `TC-26`, and the no-results message adds `TC-26` and `TC-13`.
