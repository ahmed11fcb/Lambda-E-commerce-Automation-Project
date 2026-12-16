# PRAC-1 — Keyword Search with Category Filtering

| | |
|---|---|
| Story | [PRAC-1](https://your-domain.atlassian.net/browse/PRAC-1) — Keyword Search with Category Filtering |
| Status | To Do |
| Priority | Medium |
| Feature | Product Search |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 15 (4 from AC, 11 added) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-5 … PRAC-19 |

> As a shopper, I want to search for products using keywords and refine my search by
> category, so that I can quickly find specific items available in the store without
> browsing through manual catalog lists.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` | keyword that matches products (from AC-01) | yes — product must exist; 8 tiles, all named "iMac", on 2026-12-08 (run `TestRuns/PRAC-1/20261208-174905/`, `TC-01`) |
| "Search - iMac" | results-page heading after searching "iMac" (`TC-01`, `TC-06`, `TC-14`, `TC-15`) | confirmed live 2026-12-08 |
| `imac` | all-lowercase keyword for `TC-08` | no |
| `Mac` | partial keyword for `TC-09` (matches "iMac" and the "MacBook" products) | confirmed live 2026-12-08 — 10 tiles |
| `"  iMac  "` | keyword with two leading and two trailing spaces, for `TC-12` | no |
| `@#$%&` | special-characters-only keyword, for `TC-13` | confirmed live 2026-12-08 — heading "Search - @#$%&" |
| `MacBook` | keyword inside the Laptops category | yes |
| `iPhone` | keyword **outside** the Laptops category, for `TC-07` | yes — see the 2026-12-08 note under Open question 4: "iPhone" within Laptops & Notebooks still returned products |
| `Laptops & Notebooks` | category label in the "All Categories" dropdown | yes — exact label |
| "All Categories" | default label of the header category dropdown; the option `TC-11` selects | yes — no such option in the list on 2026-12-08 (PRAC-95) |
| "Blog" | top-navigation link used to leave the home page in `TC-06` | confirmed live 2026-12-08 |
| "Search in subcategories" | checkbox in the results page's "Search Criteria" panel, for `TC-05` | confirmed live 2026-12-09 — disabled while the category is "All Categories" (Open question 2) |
| `zzznonexistentproduct123` | keyword that matches nothing | no |
| `There is no product that matches the search criteria.` | empty-state message | confirmed live 2026-12-09 (Open question 1 live note) |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-5](https://your-domain.atlassian.net/browse/PRAC-5) | Search by keyword returns matching products | P1 |
| TC-02 | [PRAC-6](https://your-domain.atlassian.net/browse/PRAC-6) | Search by keyword with a category returns only products in that category | P1 |
| TC-03 | [PRAC-7](https://your-domain.atlassian.net/browse/PRAC-7) | Search with a keyword matching no products shows the empty-state message | P1 |
| TC-04 | [PRAC-8](https://your-domain.atlassian.net/browse/PRAC-8) | Empty search submission prompts the user to enter search criteria | P1 |
| TC-05 | [PRAC-9](https://your-domain.atlassian.net/browse/PRAC-9) | Empty results page offers the option to search in subcategories | P2 |
| TC-06 | [PRAC-10](https://your-domain.atlassian.net/browse/PRAC-10) | Search works from a store page other than the home page | P2 |
| TC-07 | [PRAC-11](https://your-domain.atlassian.net/browse/PRAC-11) | Keyword filtered by a category it does not belong to returns no results | P2 |
| TC-08 | [PRAC-12](https://your-domain.atlassian.net/browse/PRAC-12) | Search is case-insensitive | P2 |
| TC-09 | [PRAC-13](https://your-domain.atlassian.net/browse/PRAC-13) | Partial keyword returns every product whose name contains it | P2 |
| TC-10 | [PRAC-14](https://your-domain.atlassian.net/browse/PRAC-14) | Search term is retained in the search box on the results page | P2 |
| TC-11 | [PRAC-15](https://your-domain.atlassian.net/browse/PRAC-15) | Selecting "All Categories" searches across every category | P3 |
| TC-12 | [PRAC-16](https://your-domain.atlassian.net/browse/PRAC-16) | Leading and trailing spaces in the keyword are ignored | P3 |
| TC-13 | [PRAC-17](https://your-domain.atlassian.net/browse/PRAC-17) | Search with only special characters shows the empty state without an error | P3 |
| TC-14 | [PRAC-18](https://your-domain.atlassian.net/browse/PRAC-18) | Refreshing the results page keeps the same results | P3 |
| TC-15 | [PRAC-19](https://your-domain.atlassian.net/browse/PRAC-19) | Pressing Enter in the search box submits the search | P3 |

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

Every acceptance criterion is covered by at least one P1 case. The seven `inferred` cases
(`TC-08`, `TC-09`, `TC-10`, `TC-12`, `TC-13`, `TC-14`, `TC-15`)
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
