# PRAC-2 — Faceted Product Filtering by Price and Attributes

| | |
|---|---|
| Story | [PRAC-2](https://your-domain.atlassian.net/browse/PRAC-2) — Faceted Product Filtering by Price and Attributes |
| Status | To Do |
| Priority | Medium |
| Feature | Product Filtering |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 11 (4 from AC, 7 added) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-31 … PRAC-41 |

> As a browsing customer, I want to filter listed products by price range, availability, and
> category sub-types, So that I can narrow down large product catalogs to items matching my
> budget and requirements.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Laptops` | category with many products (75 total) to filter (`path=18`), from AC-01..AC-04, where it is called "Laptops & Notebooks" | yes — confirmed live 2026-12-09: heading, breadcrumb and category list read "Laptops (75)"; only the browser title still says "Laptops & Notebooks" |
| 75 | unfiltered product total of `Laptops` (the "Showing" line reads "… of 75") | confirmed live 2026-12-09 ("Showing 1 to 10 of 75 (8 Pages)", PRAC-21 file) |
| `Price` | sidebar filter: two-handle slider bound to a minimum and a maximum number input; applies when an input is committed (focus leaves it), no "Apply" button | answered 2026-09-11 (Open questions 2 and 3); not re-observable while PRAC-97 is open |
| `98` / `2000` | catalogue bounds pre-filled in the price minimum / maximum inputs for `Laptops` (`TC-07`) | answered 2026-09-11 (Open question 2) |
| `500` / `1000` | price range typed into the minimum / maximum inputs (`TC-01`, `TC-03`, `TC-05`) | 2026-12-08: the URL `…&path=18&mz_fp=500-1000` returned "Showing 1 to 7 of 7 (1 Pages)" (PRAC-97 report) |
| `In stock` / `Out Of Stock` | availability filter checkboxes in the sidebar | yes — exact labels |
| `Apple` | a manufacturer checkbox filter value in the sidebar | yes — exact label and count badge |
| `Hewlett-Packard` | second manufacturer checkbox, for `TC-11` | yes — exact label |
| `Sony` | manufacturer whose single `Laptops` product is in stock, so "Out Of Stock" + "Sony" matches nothing (`TC-04`) | answered 2026-09-11 (Open question 4, Notes from automating) |
| `Macs` / `Windows` | sub-category filter checkboxes in the sidebar | yes — exact labels; no case uses them yet (Open question 5) |
| "Clear Filters" | control AC-03 names to reset all active filters | answered 2026-09-11: the live control is an X icon tooltipped "Clear all" — label decision still open (Open question 1) |
| `There are no products to list in this category.` | message shown when a filter combination matches nothing (`TC-04`) | answered 2026-09-11 (Open question 4) |
| "Availability: Out Of Stock" | product-page availability line checked in `TC-02`, `TC-05` (must not appear) and `TC-08` (must appear) | format evidenced by a PRAC-3 run, not a PRAC-2 run: `TestRuns/PRAC-3/20261208-174905/report.md` (product page text "Availability: Out Of Stock") |
| "Brand: Apple" | product-page brand line checked in `TC-09` and `TC-11` | format evidenced by a PRAC-3 run, not a PRAC-2 run: `TestRuns/PRAC-3/20261208-174905/report.md` (MacBook Air page text "Brand: Apple") |
| "Brand: Hewlett-Packard" | product-page brand line checked in `TC-11` | yes — not observed in any run; only the "Brand: <name>" format is evidenced (PRAC-3 run above) |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-31](https://your-domain.atlassian.net/browse/PRAC-31) | Adjusting the price slider range updates the grid to only products within that range | P1 |
| TC-02 | [PRAC-32](https://your-domain.atlassian.net/browse/PRAC-32) | Checking an availability filter checkbox reloads the grid with matching products | P1 |
| TC-03 | [PRAC-33](https://your-domain.atlassian.net/browse/PRAC-33) | Clicking "Clear Filters" resets the grid to show all products in the parent category | P1 |
| TC-04 | [PRAC-34](https://your-domain.atlassian.net/browse/PRAC-34) | A filter combination with zero matching products shows a no-results message | P1 |
| TC-05 | [PRAC-35](https://your-domain.atlassian.net/browse/PRAC-35) | Combining a price range and an availability filter narrows results to products satisfying both | P2 |
| TC-06 | [PRAC-36](https://your-domain.atlassian.net/browse/PRAC-36) | Manually deselecting every active filter checkbox also resets the grid | P2 |
| TC-07 | [PRAC-37](https://your-domain.atlassian.net/browse/PRAC-37) | Setting the price range to the full minimum-to-maximum span shows every product in the category | P2 |
| TC-08 | [PRAC-38](https://your-domain.atlassian.net/browse/PRAC-38) | Filtering by "Out Of Stock" availability returns only out-of-stock products | P2 |
| TC-09 | [PRAC-39](https://your-domain.atlassian.net/browse/PRAC-39) | Filtering by a manufacturer checkbox returns only that manufacturer's products | P2 |
| TC-10 | [PRAC-40](https://your-domain.atlassian.net/browse/PRAC-40) | Applied filters remain in effect after refreshing the results page | P3 |
| TC-11 | [PRAC-41](https://your-domain.atlassian.net/browse/PRAC-41) | Selecting a second manufacturer checkbox broadens results to include both manufacturers | P3 |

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
- Category sub-types (`Macs` / `Windows`) -> no AC and no case - see Open question 5

Every acceptance criterion is covered by at least one P1 case. The four `inferred` cases
are not required by the story — raise them with the team, since they may be gaps in the
acceptance criteria rather than extra tests.

## Open questions for the team

Questions 1–4 were **answered on 2026-09-11** by inspecting the live category page
(`index.php?route=product/category&path=18`) directly while automating these cases; each
answer is recorded under its question, and only question 1 still needs a team decision.
Question 5 was added on 2026-12-14 and is still open.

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
