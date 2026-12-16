# PRAC-3 — Product Option Selection and Stock Validation

| | |
|---|---|
| Story | [PRAC-3](https://your-domain.atlassian.net/browse/PRAC-3) — Product Option Selection and Stock Validation |
| Status | To Do |
| Priority | Medium |
| Feature | Product Options |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 13 (4 from AC, 7 added, 2 split from `TC-05` on 2026-12-14 — `TC-12`, `TC-13` not in Jira yet) |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-42 … PRAC-52 (revised 2026-12-09, see Revision) |

> As a customer, I want to select required options (such as size, color, radio choices, or
> date selectors) on the product page, So that I can customize my order correctly before
> purchasing.

> **Read the open questions before running these cases.** The store carries only **one**
> kind of product option — a required "Size" dropdown. The radio, checkbox, text-field and
> date options AC-01 and AC-02 name do not exist on any product, so no case can exercise
> them. See Open question 1.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Apple Cinema 30"` — **product_id=89** (`index.php?route=product/product&product_id=89`) | the product under test: the only `Apple Cinema 30"` carrying a fully populated required option | verified 2026-09-11 |
| `Size` | the one required option on the product, a select dropdown (`select[name='option[241]']`) | verified — it is the only option field on the page |
| `--- Please Select ---` | the dropdown's default, unselected placeholder | verified |
| `Large (+$20.00)` | option variant with a surcharge, used for AC-03 | verified 2026-12-09 — the label's arithmetic gives `$122.00 + $20.00 = $142.00` (the live price does not move: PRAC-98; the cart charges `$140.00`: PRAC-99) |
| `Small (+$14.00)` | second surcharge variant, used when switching between variants | verified 2026-12-09 — label arithmetic `$136.00`. Three variants are called "Small", so always select by the full label |
| `Small (-$15.20)` | option variant that *reduces* the price | verified 2026-12-09 — label arithmetic `$106.80` |
| `$122.00` | the product's base displayed price, before any option is chosen | verified |
| `Size required!` | exact inline validation message for the missing required option | verified (re-verified 2026-12-09) |
| `MacBook Air` — **product_id=44** (`index.php?route=product/product&product_id=44`) | the out-of-stock product for AC-04 | verified — `Availability: Out Of Stock` |
| `Out Of Stock` | availability badge text, and the label the disabled "Add to Cart" button takes | verified 2026-09-11; on 2026-12-09 it is plain text and the button still reads "Add to Cart" (PRAC-100) |
| `Size: Large` | the option text the cart shows beneath the product name after "Large (+$20.00)" is added (`TC-10`) | verified 2026-12-09 — `TC-10` passed in `TestRuns/PRAC-3/20261209-revised/`; the line reads "Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200" |
| `Success: You have added Apple Cinema 30" to your shopping cart!` | the success notification after adding `Apple Cinema 30"` (`TC-01`, `TC-06`) — same format as the MacBook Air text in Open question 4 | verified 2026-12-09 — `TC-01` and `TC-06` passed; the runner captured it as `Success: You have added Apple Cinema 30" to your shopping cart !` (the toast text spans lines — see CLAUDE.md "Live-site facts") |
| `Success: You have added MacBook Air to your shopping cart!` | the success notification that must **not** appear for the out-of-stock product (`TC-13`) | verified 2026-12-09 (Open question 4 live note) |
| `abc` | non-numeric quantity value for `TC-11` | no |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-42](https://your-domain.atlassian.net/browse/PRAC-42) | Selecting the required "Size" option and adding to cart succeeds | P1 |
| TC-02 | [PRAC-43](https://your-domain.atlassian.net/browse/PRAC-43) | Adding to cart without choosing the required "Size" option shows an inline error | P1 |
| TC-03 | [PRAC-44](https://your-domain.atlassian.net/browse/PRAC-44) | Selecting a Size variant with a surcharge raises the displayed price | P1 |
| TC-04 | [PRAC-45](https://your-domain.atlassian.net/browse/PRAC-45) | An out-of-stock product shows an "Out Of Stock" availability badge | P1 |
| TC-05 | [PRAC-46](https://your-domain.atlassian.net/browse/PRAC-46) | The "Add to Cart" button on an out-of-stock product is disabled | P1 |
| TC-12 | not in Jira yet | The "Add to Cart" button on an out-of-stock product is relabelled "Out Of Stock" | P1 |
| TC-13 | not in Jira yet | Clicking "Add to Cart" on an out-of-stock product does not add it to the cart | P1 |
| TC-06 | [PRAC-47](https://your-domain.atlassian.net/browse/PRAC-47) | Choosing a Size after the validation error clears the error and adds the product | P2 |
| TC-07 | [PRAC-48](https://your-domain.atlassian.net/browse/PRAC-48) | Selecting a Size variant with a price reduction lowers the displayed price | P2 |
| TC-08 | [PRAC-49](https://your-domain.atlassian.net/browse/PRAC-49) | Switching between two Size variants recalculates from the base price, not cumulatively | P2 |
| TC-10 | [PRAC-51](https://your-domain.atlassian.net/browse/PRAC-51) | The chosen Size is recorded against the product in the cart | P2 |
| TC-09 | [PRAC-50](https://your-domain.atlassian.net/browse/PRAC-50) | Returning the Size dropdown to its placeholder restores the base price | P3 |
| TC-11 | [PRAC-52](https://your-domain.atlassian.net/browse/PRAC-52) | The quantity field refuses a non-numeric value | P3 |

---

## Test cases

### TC-01 — Selecting the required "Size" option and adding to cart succeeds

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-42](https://your-domain.atlassian.net/browse/PRAC-42) |
| **Feature** | Product Options |
| **Summary** | Selecting the required "Size" option and adding to cart succeeds |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) |

**Steps:**

1. Select "Large (+$20.00)" from the required "Size" dropdown
2. Leave the quantity field at its default value
3. Click "Add to Cart"

**Expected Result:**

1. A success notification appears reading "Success: You have added Apple Cinema 30" to your shopping cart!"
2. No inline validation error is shown against the "Size" dropdown

---

### TC-02 — Adding to cart without choosing the required "Size" option shows an inline error

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-43](https://your-domain.atlassian.net/browse/PRAC-43) |
| **Feature** | Product Options |
| **Summary** | Adding to cart without choosing the required "Size" option shows an inline error |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with the "Size" dropdown left on "--- Please Select ---" |

**Steps:**

1. Leave the required "Size" dropdown on its "--- Please Select ---" placeholder
2. Click "Add to Cart"

**Expected Result:**

1. The product is **not** added to the cart — no success notification appears
2. The message "Size required!" appears inline, directly beneath the "Size" dropdown

---

### TC-03 — Selecting a Size variant with a surcharge raises the displayed price

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-44](https://your-domain.atlassian.net/browse/PRAC-44) |
| **Feature** | Product Options |
| **Summary** | Selecting a Size variant with a surcharge raises the displayed price |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" |

**Steps:**

1. Select "Large (+$20.00)" from the "Size" dropdown

**Expected Result:**

The main product price updates from "$122.00" to "$142.00" — the base price plus the $20.00 surcharge shown on the option label — without the page reloading.

---

### TC-04 — An out-of-stock product shows an "Out Of Stock" availability badge

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-45](https://your-domain.atlassian.net/browse/PRAC-45) |
| **Feature** | Product Options |
| **Summary** | An out-of-stock product shows an "Out Of Stock" availability badge |
| **Preconditions** | None |

**Steps:**

1. Open the `MacBook Air` product page (product_id=44)
2. Read the product's stated availability

**Expected Result:**

The availability line reads "Availability: Out Of Stock", and the words "Out Of Stock" are shown
as a badge — a label styled differently from, and set apart from, the plain-text product details
around it ("Brand:", "Product Code:", "Reward Points:") — not as plain text in the same style as
those lines.

---

### TC-05 — The "Add to Cart" button on an out-of-stock product is disabled

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-46](https://your-domain.atlassian.net/browse/PRAC-46) |
| **Feature** | Product Options |
| **Summary** | The "Add to Cart" button on an out-of-stock product is disabled |
| **Preconditions** | Customer is on the `MacBook Air` product page (product_id=44), whose availability is "Out Of Stock" |

**Steps:**

1. Look at the "Add to Cart" button — the product page's only purchase control

**Expected Result:**

The button is disabled.

Split on 2026-12-14: the relabelling is now `TC-12` and "cannot be added to the cart" is `TC-13`.

---

### TC-06 — Choosing a Size after the validation error clears the error and adds the product

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-47](https://your-domain.atlassian.net/browse/PRAC-47) |
| **Feature** | Product Options |
| **Summary** | Choosing a Size after the validation error clears the error and adds the product |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with the "Size" dropdown left on "--- Please Select ---" |

**Steps:**

1. Click "Add to Cart" without choosing a Size
2. Select "Large (+$20.00)" from the "Size" dropdown
3. Click "Add to Cart"

**Expected Result:**

1. After step 1, the message "Size required!" appears beneath the "Size" dropdown (the starting state for this case)
2. After step 3, a success notification appears reading "Success: You have added Apple Cinema 30" to your shopping cart!"
3. After step 3, the "Size required!" message is no longer displayed

---

### TC-07 — Selecting a Size variant with a price reduction lowers the displayed price

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-48](https://your-domain.atlassian.net/browse/PRAC-48) |
| **Feature** | Product Options |
| **Summary** | Selecting a Size variant with a price reduction lowers the displayed price |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) showing the base price "$122.00" |

**Steps:**

1. Select "Small (-$15.20)" from the "Size" dropdown

**Expected Result:**

The main product price updates from "$122.00" to "$106.80" — the base price less the $15.20 shown on the option label.

---

### TC-08 — Switching between two Size variants recalculates from the base price, not cumulatively

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-49](https://your-domain.atlassian.net/browse/PRAC-49) |
| **Feature** | Product Options |
| **Summary** | Switching between two Size variants recalculates from the base price, not cumulatively |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" already selected, so the displayed price is "$142.00" |

**Steps:**

1. Change the "Size" dropdown to "Small (+$14.00)"

**Expected Result:**

The price becomes "$136.00" — the base price plus $14.00 — and **not** "$156.00", which would be the two surcharges added together.

---

### TC-09 — Returning the Size dropdown to its placeholder restores the base price

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-50](https://your-domain.atlassian.net/browse/PRAC-50) |
| **Feature** | Product Options |
| **Summary** | Returning the Size dropdown to its placeholder restores the base price |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" already selected, so the displayed price is "$142.00" |

**Steps:**

1. Change the "Size" dropdown back to "--- Please Select ---"

**Expected Result:**

The main product price returns to the base "$122.00".

---

### TC-10 — The chosen Size is recorded against the product in the cart

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-51](https://your-domain.atlassian.net/browse/PRAC-51) |
| **Feature** | Product Options |
| **Summary** | The chosen Size is recorded against the product in the cart |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with an empty cart |

**Steps:**

1. Select "Large (+$20.00)" from the "Size" dropdown
2. Click "Add to Cart"
3. Open the shopping cart page

**Expected Result:**

1. The cart lists `Apple Cinema 30"`
2. The line item records the chosen option — "Size: Large" — beneath the product name

---

### TC-11 — The quantity field refuses a non-numeric value

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | [PRAC-52](https://your-domain.atlassian.net/browse/PRAC-52) |
| **Feature** | Product Options |
| **Summary** | The quantity field refuses a non-numeric value |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89) with "Large (+$20.00)" selected in the "Size" dropdown |

**Steps:**

1. Clear the quantity field
2. Type "abc" into the quantity field

**Expected Result:**

The quantity field does not hold "abc" — it is a numeric-only field, so the typed text is rejected and the field is left empty rather than accepting the letters.

---

### TC-12 — The "Add to Cart" button on an out-of-stock product is relabelled "Out Of Stock"

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | not in Jira yet (split from `TC-05` / PRAC-46 on 2026-12-14) |
| **Feature** | Product Options |
| **Summary** | The "Add to Cart" button on an out-of-stock product is relabelled "Out Of Stock" |
| **Preconditions** | Customer is on the `MacBook Air` product page (product_id=44), whose availability is "Out Of Stock" |

**Steps:**

1. Read the label of the product page's purchase button

**Expected Result:**

The button is labelled "Out Of Stock" instead of "Add to Cart".

---

### TC-13 — Clicking "Add to Cart" on an out-of-stock product does not add it to the cart

| | |
|---|---|
| **ID** | TC-13 |
| **Jira** | not in Jira yet (split from `TC-05` / PRAC-46 on 2026-12-14) |
| **Feature** | Product Options |
| **Summary** | Clicking "Add to Cart" on an out-of-stock product does not add it to the cart |
| **Preconditions** | Customer is on the `MacBook Air` product page (product_id=44), whose availability is "Out Of Stock", with an empty cart |

**Steps:**

1. Click the product page's purchase button ("Add to Cart" / "Out Of Stock")
2. Open the shopping cart page

**Expected Result:**

1. After step 1, no notification "Success: You have added MacBook Air to your shopping cart!" appears
2. After step 2, the cart does not list `MacBook Air` — the product cannot be added, and no backorder is offered

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - happy path (the negative the AC describes), P1
TC-03 -> AC-03 - happy path, P1
TC-04 -> AC-04 - happy path, P1
TC-05 -> AC-04 - happy path (answers the AC's own open question), P1
TC-12 -> AC-04 - happy path (split from TC-05 2026-12-14), P1
TC-13 -> AC-04 - happy path (split from TC-05 2026-12-14; blocking vs backorder is Open question 4), P1
TC-06 -> AC-02 - state / recovery, P2
TC-07 -> AC-03 - data variation (negative surcharge), P2
TC-08 -> AC-03 - state, P2
TC-10 -> AC-01 - data ("with selected choices recorded"), P2
TC-09 -> AC-03 - boundary (back to placeholder), P3
TC-11 -> inferred (no AC) - negative, P3
```

Every acceptance criterion is covered by at least one P1 case. TC-11 is not required by the
story — the AC table never mentions the quantity field — so raise it with the team as a
possible gap rather than assuming it is in scope.

## Open questions for the team

Questions 1–4 were **answered on 2026-09-11** by inspecting the live store directly (all 75
product pages were pulled and parsed, and the cart-add and price endpoints were exercised).
The answers are recorded under each question; questions 1 and 4 still need a decision from
the team.

1. *(answered — decision still needed)* **The radio, checkbox, text-field and date options
   named in AC-01 and AC-02 do not exist anywhere in this store.** All 75 product pages were
   checked: the only product option in the entire catalogue is a required **"Size" select
   dropdown**. No product renders a radio, checkbox, free-text or date option field. AC-01's
   "(Radio, Checkbox, Select Dropdown, Text field)" and the story's "size, color, radio
   choices, or date selectors" therefore cannot be tested as written, and TC-01/TC-02 are
   scoped to the one control type that exists. Either the AC is corrected to the select
   dropdown, or those option types are still to be built — the team needs to say which.
2. *(answered)* **The exact inline validation message is "Size required!"** — the pattern is
   `<option name> required!`. It is injected as a `text-danger` element immediately after
   the offending control, and the surrounding form group is given an error highlight. This
   is what TC-02 and TC-06 assert.
   *Live store 2026-12-09:* unchanged wording; the message is now an `invalid-feedback`
   element (`#error-option-241`) directly beneath the dropdown, and the dropdown gets a red
   border.
3. *(answered)* **The displayed price does update dynamically on option change**, with no
   page reload — selecting a Size fires a background price request and rewrites the main
   price element. Base `$122.00`; `Large (+$18.00)` → `$140.00`, `Small (+$12.00)` →
   `$134.00`, `Small (-$13.20)` → `$108.80`, placeholder → back to `$122.00`. Note that
   option pricing runs in **both** directions — some variants reduce the price — which AC-03
   ("+$10 for large size") does not anticipate.
   *Live store 2026-12-09:* the variants are now `Small (-$15.20)`, `Small (+$22.40)`,
   `Small (+$14.00)`, `Medium (-$30.80)` and `Large (+$20.00)`, and the main price **no longer
   changes** when one is chosen — it stays at `$122.00` (filed as PRAC-98). The cart charges
   $2.00 less than each label states (`Large (+$20.00)` → `$140.00`; PRAC-99). TC-03 and
   TC-07…TC-09 keep the label arithmetic as their expectation.
4. *(answered — decision still needed)* **AC-04's own open question is resolved: out of stock
   blocks cart addition completely, with no backorder.** On an out-of-stock product both the
   "Add to Cart" and "Buy now" buttons are rendered `disabled` and their labels are replaced
   with "Out Of Stock"; the availability badge also reads "Out Of Stock". The team should
   confirm this is the intended behaviour and strike the "Needs verification" note from the
   AC.
   *Live store 2026-12-09:* the behaviour has changed. There is no "Buy now" button any more;
   on `MacBook Air` (product_id=44) the "Add to Cart" button is enabled and labelled "Add to
   Cart", clicking it shows "Success: You have added MacBook Air to your shopping cart!", and
   the cart lists the product marked `***` with "Products marked with *** are not available in
   the desired quantity or not in stock!". Availability is plain text, not a badge. Filed as
   PRAC-100; whether blocking or backorder is intended is still the team's decision, so `TC-05`,
   `TC-12` and `TC-13` keep the blocking expectation.

## Notes from automating these cases

- **The whole buy box is rendered twice** — a desktop copy and a `d-sm-none` mobile copy — so
  the price, the "Size" dropdown, the quantity input and both purchase buttons each match two
  elements. Every locator in `ProductOptionsPage` goes through a "first displayed element"
  helper, the same problem `ProductListingPage` already hit with the filter sidebar.
  *(Stale 2026-12-14: "both purchase buttons" predates the 2026-12-09 removal of "Buy now" —
  see Revision 2026-12-09; only "Add to Cart" remains.)*
- **`TC-02` costs about ten seconds.** Proving a *negative* — that no success notification
  appeared — means waiting out the full `WebDriverWait` timeout, since there is no event to
  wait for. That is correct rather than slow-by-accident.
- **The product page is reached by `product_id`, not by name.** Eight different products on
  this store are called `Apple Cinema 30"`, so a name search cannot pick out the one with a
  usable option list. `ProductOptionsPage.ProductIds` maps the friendly name to the id, the
  same way `ProductListingPage.CategoryPaths` maps a category.
- **The Gherkin says `Apple Cinema 30` without the inch mark.** The real product name ends in
  a double quote, which cannot sit inside a quoted Gherkin argument; the step takes the name
  without it and the cart assertion checks the full rendered name.
- **Changing an option disables both purchase buttons** until the price request returns, so
  the add-to-cart step waits for the button to be re-enabled before clicking.
  *(Stale 2026-12-14: "Buy now" was removed 2026-12-09 — see Revision 2026-12-09 — so only
  "Add to Cart" remains.)*

## Defects to raise separately

These were found while verifying the cases above. They are not test cases — they are
product problems the story's AC does not cover.

1. **`Apple Cinema 30"` (product_id=42) can never be bought.** It is the product the AC names
   and the one a shopper reaches from search, but its required "Size" dropdown contains only
   the "--- Please Select ---" placeholder — there is no value to choose, so "Add to Cart"
   always fails with "Size required!". The same is true of several `sdf`-named products
   (product_id 30, 51, 70, 95). The cases above use product_id=89 instead, which is the same
   product name with a fully populated option list.
   *Status 2026-12-14:* **not filed** — no report for it in `BugReports/README.md`.
2. **Quantity is not validated on the server at all.** Posting a cart addition with a
   quantity of `0`, `-1` or `abc` returns a success response rather than an error, and the
   "This product has a minimum quantity of 2" rule is likewise not enforced on add. The only
   protection is the browser's own numeric input control, which is what TC-11 covers — so
   the rule is bypassable by anything that is not a browser.
   *Status 2026-12-14:* **not filed** — `BugReports/README.md` has no report for it. PRAC-101
   covers only the browser-side symptom (the field accepts "abc"), not the missing server check.

## Revision 2026-12-09

The store was re-themed (OpenCart 4 style) after these cases were written; the 2026-12-08
execution (`TestRuns/PRAC-3/20261208-174905/`) found the drift. Re-run:
`TestRuns/PRAC-3/20261209-revised/`.

Changed:

- `TC-01` — test data: "Large (+$18.00)" → live "Large (+$20.00)"; expected result unchanged.
- `TC-03` — test data: "Large (+$20.00)"; expected price from the label, `$122.00 + $20.00 = $142.00`. Still blocked by PRAC-98 (price does not update).
- `TC-05` — "Buy now" control removed from the site; case now covers the only purchase control, "Add to Cart". Expectation (disabled, relabelled "Out Of Stock", cannot be added) kept — blocked by PRAC-100 / Open question 4.
- `TC-06` — test data: "Large (+$20.00)"; expected result unchanged.
- `TC-07` — test data: "Small (-$13.20)" → "Small (-$15.20)"; expected `$106.80` from the label. Still blocked by PRAC-98.
- `TC-08` — test data: "Large (+$20.00)" then "Small (+$14.00)"; expected `$136.00`, not `$156.00`, from the labels. Still blocked by PRAC-98.
- `TC-09` — test data: "Large (+$20.00)", precondition price `$142.00`. Still blocked by PRAC-98 (the precondition price is never reached).
- `TC-10` — test data: "Large (+$20.00)"; expected result unchanged.
- `TC-11` — precondition test data: "Large (+$20.00)"; expectation kept — blocked by PRAC-101 (quantity accepts letters).

Left unchanged:

- `TC-02` — still matches the live site (passed 2026-12-08).
- `TC-04` — fails because of PRAC-100 (no "Out Of Stock" badge); expectation kept.

Cart-side defects seen with the new data but not asserted by any case: PRAC-99 (cart charges
$2.00 less than the label), PRAC-106 (line total for quantity 2 too low).

## Revision 2026-12-14

Review fixes; no new live run. Sources: `TestRuns/PRAC-3/20261209-revised/report.md`,
Open question 4's live note, `BugReports/README.md`.

Changed:

- `TC-01` — expected result 1 now quotes the success text in the recorded format: "Success: You have added Apple Cinema 30" to your shopping cart!" (the 2026-12-09 run captured it as "…shopping cart !", the toast text spanning lines). Added to Test data.
- `TC-04` — "highlighted badge" made observable: "Out Of Stock" shown as a label styled and set apart from the plain-text "Brand:", "Product Code:", "Reward Points:" lines. Exact badge styling was never recorded — see "Needs a live check" below.
- `TC-05` — split, because it asserted three things. `TC-05` keeps "the button is disabled"; the relabelling moved to new `TC-12`, "cannot be added / no backorder" to new `TC-13` (both not in Jira yet). Expectations unchanged; still blocked by PRAC-100 / Open question 4.
- `TC-06` — no longer depends on `TC-02`: triggering the "Size required!" error is now its own step 1; precondition is just the page with the dropdown on "--- Please Select ---". Expected result 2 quotes the success text as in `TC-01`.
- `TC-10` — "Size: Large" added to Test data. Correction to the 2026-12-09 revision: the option label changed (+$18.00 → +$20.00), but the cart text "Size: Large" is confirmed by run evidence — `TC-10` passed on 2026-12-09 with the cart line "Apple Cinema 30" - Model: Product 15 - Size: Large - Reward Points: 200".
- Index — rows reordered P1 first (`TC-01`…`TC-05`, `TC-12`, `TC-13`), then P2 (`TC-06`, `TC-07`, `TC-08`, `TC-10`), then P3 (`TC-09`, `TC-11`). No ids changed.
- Traceability — `TC-12`, `TC-13` added.
- Defects to raise separately — both marked **not filed** (neither is in `BugReports/README.md`).
- Open question 4 — live note's closing "so TC-05 keeps the blocking expectation" now names `TC-05`, `TC-12` and `TC-13`.
- Notes from automating — the two "both purchase buttons" bullets marked stale ("Buy now" removed 2026-12-09, per Revision 2026-12-09).
- Traceability — `TC-10` moved above `TC-09` so the order matches the Index.

Added (not in Jira yet):

- `TC-12` — The "Add to Cart" button on an out-of-stock product is relabelled "Out Of Stock" (P1, `AC-04`).
- `TC-13` — Clicking "Add to Cart" on an out-of-stock product does not add it to the cart (P1, `AC-04`).

Needs a live check:

- `TC-04` — what the "Out Of Stock" badge looked like (colour, shape) was never recorded; the 2026-09-11 notes say only that "the availability badge also reads 'Out Of Stock'". Confirm with the team the badge styling `AC-04` expects before tightening the expected result further.
