# PRAC-21 — Sort and Paginate Product Listings

| | |
|---|---|
| Story | [PRAC-21](https://your-domain.atlassian.net/browse/PRAC-21) — Sort and Paginate Product Listings |
| Status | To Do |
| Priority | Medium |
| Feature | Product Sorting |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 10 (10 from AC, 0 inferred) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-66 … PRAC-75 |

> As a shopper, I want to sort a category's product listing and control the page size, So
> that I can browse large catalogs in the order and page size that suit me.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Laptops` | category listing (`path=18`), 75 products, 5 pages at the default page size, from AC-01..AC-04, where it is called "Laptops & Notebooks" | yes — 2026-12-09: heading, breadcrumb and category list now read "Laptops"; live shows "Showing 1 to 10 of 75 (8 Pages)" — default page size 10 is PRAC-103, the 15 / 5-page expectation is kept |
| `Sort By` | label of the sort dropdown | yes — confirmed live 2026-12-09 (no trailing colon since the redesign); the story calls it "Sort By" |
| `Show` | label of the page-size dropdown | yes — confirmed live 2026-12-09 (no trailing colon since the redesign). **AC-02 calls this control "Items Per Page"; the live store labels it "Show"** |
| `Price (Low > High)` | sort option, from AC-01 | yes — confirmed live, exact label |
| `Price (High > Low)` | sort option, for TC-05 | yes — confirmed live, exact label |
| `Name (A - Z)` | sort option, for TC-06 | yes — confirmed live, exact label |
| `15`, `25`, `50`, `75`, `100` | "Show" options; default is `15`, from AC-02 | 2026-09-11 confirmed live. 2026-12-09: live offers `10`, `25`, `50`, `75`, `100` with default `10` — filed as PRAC-103, expectation kept |
| `Showing 1 to 15 of 75 (5 Pages)` | result-count summary beside the pagination control, page 1 at the default page size | 2026-09-11 confirmed live, exact wording. 2026-12-09: differs — live shows "Showing 1 to 10 of 75 (8 Pages)" (PRAC-103), expectation kept |
| `Showing 1 to 50 of 75 (2 Pages)` | result summary after "Show" is changed to "50", for `TC-02` | not re-confirmed 2026-12-09 — `TC-02` stopped at its "15" precondition (PRAC-103) |
| `Showing 31 to 45 of 75 (5 Pages)` | result summary on page 3 at the default page size, for `TC-03` | 2026-12-09: differs — live shows "Showing 21 to 30 of 75 (8 Pages)" on page 3 (PRAC-103), expectation kept |
| `Showing 51 to 75 of 75 (2 Pages)` | result summary on page 2 at "Show" = "50", for `TC-07` and `TC-10` | yes — confirmed live 2026-12-09 (`TC-07`, `TC-10` passed) |
| `Showing 1 to 75 of 75 (1 Pages)` | result summary at "Show" = "100", with no page-number links, for `TC-08` | yes — confirmed live 2026-09-11 and 2026-12-09 (Open question 3) |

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
| TC-09 | [PRAC-74](https://your-domain.atlassian.net/browse/PRAC-74) | Refreshing the page after changing sort order and page size preserves both selections | P3 |
| TC-10 | [PRAC-75](https://your-domain.atlassian.net/browse/PRAC-75) | Preserve the selected "Show" value when navigating to a later page | P3 |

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
```

Every acceptance criterion is covered by at least one P1 case.

## Open questions for the team

All three were **answered on 2026-09-11** by inspecting the live category page
(`index.php?route=product/category&path=18`) directly. Only question 3 still needs a
decision from the team.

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
