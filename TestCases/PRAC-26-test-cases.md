# PRAC-26 — Update or Remove Items in the Cart

| | |
|---|---|
| Story | [PRAC-26](https://your-domain.atlassian.net/browse/PRAC-26) — Update or Remove Items in the Cart |
| Status | To Do |
| Priority | Medium |
| Feature | Shopping Cart |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 12 (9 from AC, 3 inferred) |
| Published to Jira | `TC-01` … `TC-06` → sub-tasks PRAC-88 … PRAC-93; `TC-07` … `TC-12` not in Jira yet |

> As a shopper, I want to change an item's quantity or remove it from my cart,
> So that my order reflects exactly what I intend to buy before checkout.

> **Read the open questions before running these cases.** Three things the acceptance
> criteria assume do not hold on the live store. `AC-03` promises the emptied cart shows
> "Sub-Total and Total at $0.00" — the empty cart page renders **no totals table at all**;
> the only $0.00 figures are in the header cart summary ("0 item(s) - $0.00") and the
> off-canvas cart drawer (*2026-12-09: after the redesign neither exists — the header shows
> only a "0" badge and opens the cart page; filed as PRAC-107, expectation kept*). `AC-01` talks about "the cart's Sub-Total" recalculating, but
> **Sub-Total is the ex-tax figure and never equals the sum of the line Total column** —
> the line totals are tax-inclusive and match the cart's **Total** instead. And the story
> never covers the quantity field, which silently **removes** the item when it is set to
> "0" or to anything non-numeric. See Open questions 1 to 3.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `index.php?route=checkout/cart` | the cart page every case acts on | verified 2026-09-11 |
| `MacBook` — **product_id=43** | the item whose quantity is updated; no required options, so it adds to the cart in one click | verified |
| `Sony VAIO` — **product_id=46** | the second item, used by the two-item cases; no required options | verified 2026-12-09 — replaces `MacBook Air` (product_id=44), which is now out of stock and flagged `***` in the cart |
| `$602.00` | MacBook unit price, as shown in the cart's "Unit Price" column | verified — tax-inclusive |
| `$1,202.00` | Sony VAIO unit price | verified 2026-12-09 — tax-inclusive |
| `$500.00` / `$1,000.00` | MacBook / Sony VAIO ex-tax price — what each contributes to Sub-Total | verified — Sub-Total is ex-tax, so `$602.00` never appears in it |
| `Update` | the per-row control that applies quantity changes (`title="Update"`, a sync icon) | verified 2026-12-09 — each line has **its own form**, so a line's "Update" applies only that line's quantity |
| `Remove` | the per-row control that deletes a line (`title="Remove"`, a cross icon) | verified |
| `Your shopping cart is empty!` | empty-cart message | verified — exact text |
| `Continue` | button on the empty cart page, linking to the homepage — the link URL contains `route=common/home` | verified 2026-12-08 (link checked with "contains `route=common/home`"); the exact URL is not recorded for this page — PRAC-22 recorded `?route=common/home&language=en-gb` for the empty compare page on 2026-12-09 |
| `Use Coupon Code` / `Estimate Shipping & Taxes` | the two accordion panels shown only while the cart holds items | verified — neither is rendered on the empty cart page |
| `0 item(s) - $0.00` | header cart summary on an empty cart (`TC-03`, `TC-12`) | verified 2026-09-11; absent 2026-12-09 (PRAC-107, expectation kept) |
| `1 item(s) - $602.00` | header cart summary with one MacBook in the cart (`TC-12` precondition) | the add-to-cart toast reads this text (PRAC-107, 2026-12-08); the header itself shows only a "0" badge while PRAC-107 is open |
| `2 item(s) - $1,204.00` | header cart summary after MacBook is updated to quantity 2 (`TC-12`) | not seen on the live store — absent 2026-12-08 (PRAC-107, expectation kept) |
| `0` | quantity used by the zero-quantity case | verified — **removes the item**, no validation message |
| `abc` | non-numeric quantity used by the invalid-input case | verified — **removes the item**, no validation message |
| `100` | large in-stock quantity | verified — accepted, no stock warning |
| `9999` | quantity beyond available stock | verified — accepted, and the product name is marked `***` |
| `Products marked with *** are not available in the desired quantity or not in stock!` | over-stock warning | verified — exact text |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-88](https://your-domain.atlassian.net/browse/PRAC-88) | Updating an item's quantity recalculates its line total and the cart totals | P1 |
| TC-02 | [PRAC-89](https://your-domain.atlassian.net/browse/PRAC-89) | Removing one of two items deletes it and updates the totals | P1 |
| TC-03 | [PRAC-90](https://your-domain.atlassian.net/browse/PRAC-90) | Removing the only item in the cart empties it | P1 |
| TC-04 | [PRAC-91](https://your-domain.atlassian.net/browse/PRAC-91) | Opening an empty cart shows the empty-cart state | P1 |
| TC-05 | [PRAC-92](https://your-domain.atlassian.net/browse/PRAC-92) | Updating the quantities of two different items recalculates both lines and the cart totals | P2 |
| TC-06 | [PRAC-93](https://your-domain.atlassian.net/browse/PRAC-93) | Keep an updated quantity after a refresh of the cart page | P2 |
| TC-07 | not in Jira yet | Setting an item's quantity to "0" removes it from the cart | P2 |
| TC-08 | not in Jira yet | Setting an item's quantity to a non-numeric value removes it from the cart | P2 |
| TC-11 | not in Jira yet | Accept a quantity beyond available stock but flag it with "***" | P2 |
| TC-12 | not in Jira yet | Reflect a quantity update and a removal in the header cart summary | P2 |
| TC-09 | not in Jira yet | Lowering a quantity back to "1" restores the original totals | P3 |
| TC-10 | not in Jira yet | Accept a large in-stock quantity and scale the totals with it | P3 |

---

## Test cases

### TC-01 — Updating an item's quantity recalculates its line total and the cart totals

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-88](https://your-domain.atlassian.net/browse/PRAC-88) |
| **Feature** | Shopping Cart |
| **Summary** | Updating an item's quantity recalculates its line total and the cart totals |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line at quantity "1" |

**Steps:**

1. Replace the quantity of the "MacBook" line with "2"
2. Click the "Update" control on that line

**Expected Result:**

1. The quantity field for "MacBook" reads "2"
2. The "Unit Price" column still reads "$602.00" and the "Total" column now reads "$1,204.00"
3. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,204.00"
4. "MacBook" is still the only line in the cart

*The line "Total" in expected result 2 is affected by PRAC-106 — on 2026-12-09 it read $1,202.00 while "Sub-Total" and "Total" matched the figures above. Expectation kept.*

---

### TC-02 — Removing one of two items deletes it and updates the totals

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-89](https://your-domain.atlassian.net/browse/PRAC-89) |
| **Feature** | Shopping Cart |
| **Summary** | Removing one of two items deletes it and updates the totals |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" — "Sub-Total" "$1,500.00", "Total" "$1,804.00" |

**Steps:**

1. Click the "Remove" control on the "MacBook" line

**Expected Result:**

1. The "MacBook" line disappears and "Sony VAIO" is the only line left
2. The cart's "Sub-Total" reads "$1,000.00" and its "Total" reads "$1,202.00"
3. The empty-cart message is not shown

---

### TC-03 — Removing the only item in the cart empties it

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-90](https://your-domain.atlassian.net/browse/PRAC-90) |
| **Feature** | Shopping Cart |
| **Summary** | Removing the only item in the cart empties it |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line |

**Steps:**

1. Click the "Remove" control on the "MacBook" line

**Expected Result:**

1. The cart page reads "Your shopping cart is empty!"
2. No cart line table is rendered any more
3. The header cart summary reads "0 item(s) - $0.00"

*`AC-03` also asks for "Sub-Total and Total at $0.00". The emptied cart page renders no totals
table at all. On the redesigned store (2026-12-09) no $0.00 figure is shown anywhere — the
header has only a "0" badge and no cart drawer opens (PRAC-107); see the dated note in Open
question 1. Expected result 3 is kept and fails while PRAC-107 is open.*

---

### TC-04 — Opening an empty cart shows the empty-cart state

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-91](https://your-domain.atlassian.net/browse/PRAC-91) |
| **Feature** | Shopping Cart |
| **Summary** | Opening an empty cart shows the empty-cart state |
| **Preconditions** | Shopper has a fresh session and has added nothing to the cart |

**Steps:**

1. Open the cart page

**Expected Result:**

1. The page reads "Your shopping cart is empty!"
2. A "Continue" button is shown, linking to the store homepage (the link URL contains `route=common/home`)
3. Neither the "Use Coupon Code" nor the "Estimate Shipping & Taxes" panel is shown

---

### TC-05 — Updating the quantities of two different items recalculates both lines and the cart totals

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-92](https://your-domain.atlassian.net/browse/PRAC-92) |
| **Feature** | Shopping Cart |
| **Summary** | Updating the quantities of two different items recalculates both lines and the cart totals |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" |

**Steps:**

1. Replace the quantity of the "MacBook" line with "2"
2. Click the "Update" control on the "MacBook" line
3. Replace the quantity of the "Sony VAIO" line with "3"
4. Click the "Update" control on the "Sony VAIO" line

**Expected Result:**

1. After step 2 the "MacBook" line reads quantity "2" with a "Total" of "$1,204.00"
2. After step 4 the "Sony VAIO" line reads quantity "3" with a "Total" of "$3,606.00"
3. After step 4 the cart's "Sub-Total" reads "$4,000.00" and its "Total" reads "$4,810.00"

*Each line has its own "Update" control, which applies only that line's quantity (live store
2026-12-09), so the two lines are updated one after the other. See Open question 4.*

*The line "Total" figures in expected results 1 and 2 are affected by PRAC-106 — on 2026-12-09 the "MacBook" line read $1,202.00 and the "Sony VAIO" line $3,602.00, while "Sub-Total" and "Total" matched the figures above. Expectation kept.*

---

### TC-06 — Keep an updated quantity after a refresh of the cart page

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-93](https://your-domain.atlassian.net/browse/PRAC-93) |
| **Feature** | Shopping Cart |
| **Summary** | Keep an updated quantity after a refresh of the cart page |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line |

**Steps:**

1. Replace the quantity of the "MacBook" line with "2"
2. Click the "Update" control on that line
3. Refresh the browser page

**Expected Result:**

1. The "MacBook" line still reads quantity "2" with a "Total" of "$1,204.00"
2. The cart's "Sub-Total" still reads "$1,000.00" and its "Total" "$1,204.00"

*The line "Total" in expected result 1 is affected by PRAC-106 — on 2026-12-09 it read $1,202.00 after the refresh while "Sub-Total" and "Total" matched the figures above. Expectation kept.*

---

### TC-07 — Setting an item's quantity to "0" removes it from the cart

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Setting an item's quantity to "0" removes it from the cart |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" |

**Steps:**

1. Replace the quantity of the "MacBook" line with "0"
2. Click the "Update" control on that line

**Expected Result:**

1. The "MacBook" line is gone from the cart — the store treats a quantity of "0" as a removal
2. No validation message is shown
3. "Sony VAIO" is left as the only line, with "Sub-Total" "$1,000.00" and "Total" "$1,202.00"

*Behaviour verified on the live store 2026-09-11; the case passed again on 2026-12-09 with "Sony VAIO"
as the second item (`TestRuns/PRAC-26/20261209-revised/report.md`). Nothing in the story says a zero
quantity should delete the line — see Open question 2.*

---

### TC-08 — Setting an item's quantity to a non-numeric value removes it from the cart

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Setting an item's quantity to a non-numeric value removes it from the cart |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" and "Sony VAIO" to the cart, and is on the cart page showing both lines at quantity "1" |

**Steps:**

1. Replace the quantity of the "MacBook" line with "abc"
2. Click the "Update" control on that line

**Expected Result:**

1. The quantity field accepts the letters — it is a plain text input, not a number input
2. The "MacBook" line is gone from the cart after the update
3. No validation message is shown anywhere on the page

*This looks like a defect rather than a feature: an accidental keystroke silently deletes a
line. See Open question 3.*

---

### TC-09 — Lowering a quantity back to "1" restores the original totals

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Lowering a quantity back to "1" restores the original totals |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, is on the cart page, has replaced that line's quantity with "2" and clicked the "Update" control on that line |

**Steps:**

1. Replace the quantity of the "MacBook" line with "1"
2. Click the "Update" control on that line

**Expected Result:**

1. The "MacBook" line reads quantity "1" with a "Total" of "$602.00"
2. The cart's "Sub-Total" reads "$500.00" and its "Total" reads "$602.00"
3. The line is still in the cart — "1" is a valid quantity, not a removal

---

### TC-10 — Accept a large in-stock quantity and scale the totals with it

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Accept a large in-stock quantity and scale the totals with it |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line |

**Steps:**

1. Replace the quantity of the "MacBook" line with "100"
2. Click the "Update" control on that line

**Expected Result:**

1. The "MacBook" line reads quantity "100" with a "Total" of "$60,200.00"
2. The cart's "Sub-Total" reads "$50,000.00" and its "Total" reads "$60,200.00"
3. No stock warning is shown and the product name is not marked with "***"

*The line "Total" in expected result 1 is affected by PRAC-106 — on 2026-12-09 it read $60,002.00 while "Sub-Total" and "Total" matched the figures above. Expectation kept.*

*Stock note 2026-12-14: this case depends on the live stock level of "MacBook" — quantity "100"
was accepted without a `***` flag on 2026-12-08 and 2026-12-09. Stock on the live store does
change ("MacBook Air" ran out by 2026-12-08), so if "MacBook" is flagged `***` at quantity "1" or
"100", treat the run as blocked by test data, not as a defect.*

---

### TC-11 — Accept a quantity beyond available stock but flag it with "***"

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Accept a quantity beyond available stock but flag it with "***" |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line |

**Steps:**

1. Replace the quantity of the "MacBook" line with "9999"
2. Click the "Update" control on that line

**Expected Result:**

1. The page warns "Products marked with *** are not available in the desired quantity or not in stock!"
2. The "MacBook" line is marked with "***" and still holds quantity "9999"
3. The update is not rejected — the "MacBook" line "Total" reads "$6,019,398.00" (9999 × $602.00), the cart's "Sub-Total" reads "$4,999,500.00" (9999 × $500.00) and its "Total" reads "$6,019,398.00"

*The line "Total" in expected result 3 is affected by PRAC-106 — on 2026-12-08 it read
$5,999,402.00 while Sub-Total and Total matched the figures above. Expectation kept.*

*Stock note 2026-12-14: this case depends on "MacBook" stock being below 9999 and above 1 — on
2026-12-08 and 2026-12-09 quantity "9999" was flagged `***` and quantity "1" was not. Stock on the
live store does change ("MacBook Air" ran out by 2026-12-08), so if "MacBook" is already flagged
`***` at quantity "1", treat the run as blocked by test data, not as a defect.*

---

### TC-12 — Reflect a quantity update and a removal in the header cart summary

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | not in Jira yet |
| **Feature** | Shopping Cart |
| **Summary** | Reflect a quantity update and a removal in the header cart summary |
| **Preconditions** | Shopper has a fresh session and has added "MacBook" to the cart, and is on the cart page with that one line — the header should read "1 item(s) - $602.00" (cannot be confirmed while PRAC-107 is open, see the note below) |

**Steps:**

1. Replace the quantity of the "MacBook" line with "2"
2. Click the "Update" control on that line
3. Click the "Remove" control on the "MacBook" line

**Expected Result:**

1. After step 2 the header cart summary reads "2 item(s) - $1,204.00" — it counts units, not lines
2. After step 3 the header cart summary reads "0 item(s) - $0.00"

*While PRAC-107 is open the starting state cannot be set up as written: the header shows only a
"0" badge and no "1 item(s) - $602.00" summary (2026-12-08). Run the steps anyway — both expected
results fail on PRAC-107 until it is fixed. Expectation kept.*

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - happy path, P1
TC-03 -> AC-03 - happy path, P1   (the $0.00 half of the AC is asserted on the header - see Open question 1)
TC-04 -> AC-04 - happy path, P1
TC-05 -> AC-01 - data, P2         (two lines updated, each with its own "Update")
TC-06 -> AC-01 - state, P2
TC-07 -> inferred (no AC) - boundary, P2
TC-08 -> inferred (no AC) - negative, P2
TC-09 -> AC-01 - boundary, P3
TC-10 -> AC-01 - boundary, P3
TC-11 -> inferred (no AC) - boundary, P2
TC-12 -> AC-01/AC-02 - state, P2
```

Every acceptance criterion is covered by at least one P1 case. `TC-07`, `TC-08` and `TC-11` have no
AC behind them — the zero-quantity removal, the silent removal on non-numeric input and the
over-stock `***` flag are all real behaviours of the store that the story never mentions, so
they are worth raising as gaps in the acceptance criteria rather than as extra tests.

## Open questions for the team

1. **`AC-03`'s "Sub-Total and Total at $0.00" cannot be observed on the cart page.** Once the
   last line is removed, the cart page swaps to the empty state — a heading, the message and
   a "Continue" button — and drops the totals table entirely. The only $0.00 figures are in
   the header cart summary ("0 item(s) - $0.00") and in the off-canvas cart drawer, which is
   closed by default. `TC-03` asserts on the header. Confirm whether the AC should be reworded,
   or whether an empty cart really is meant to show a $0.00 totals table.
   *Live store 2026-12-09:* the emptied cart page still shows only the heading, the message and
   "Continue". The header cart icon is a bare badge reading "0" with no "N item(s) - $total"
   summary (filed as PRAC-107), and clicking it opens the cart page — no off-canvas cart drawer
   opens, so no $0.00 figure is shown anywhere.
2. **A quantity of "0" deletes the line rather than being rejected (`TC-07`).** The story frames
   updating and removing as two separate actions, but setting a quantity to "0" and clicking
   "Update" removes the item with no confirmation and no message. Confirm this is intended.
3. **A non-numeric quantity also deletes the line, silently (`TC-08`).** The quantity field is a
   plain text input, so "abc" can be typed; on update the store casts it to 0 and removes the
   item, with no validation message. This looks like a defect — a mistyped keystroke costs the
   shopper the line. Confirm whether the field should reject non-numeric input client-side.
4. **"Applies the update" is a whole-cart action, not a per-line one (`TC-05`).** Every line
   shows its own "Update" button, but all of them submit the same form, so one click applies
   every row's quantity at once. Confirm the AC means this, since it changes how a shopper is
   expected to edit several lines.
   *Live store 2026-12-09:* this has changed — each line is now its own form, so a line's
   "Update" applies only that line's quantity; an edited quantity on another line is discarded
   unless that line's own "Update" is clicked. `TC-05` now updates the two lines one at a time.
5. **Sub-Total is ex-tax and will never match the line totals.** `AC-01` says "the line total and
   the cart's Sub-Total/Total recalculate". On this store the line "Total" column is
   tax-inclusive and reconciles with the cart's **Total**, not its Sub-Total (MacBook at
   quantity 1: line total $602.00, Sub-Total $500.00, Total $602.00). Confirm which figure the
   AC intends before it is read as a bug.

## Revision 2026-12-09

Re-checked against the redesigned live store on 2026-12-09.

**Changed**

- `TC-02` — second item changed from "MacBook Air" (now out of stock, flagged `***`) to "Sony VAIO" (product_id=46, same $1,202.00 / $1,000.00 ex-tax price, so all figures are unchanged).
- `TC-05` — "Update" now applies only its own line, so the steps update each line with its own "Update" (summary reworded to match); second item "MacBook Air" → "Sony VAIO" as in `TC-02`.
- `TC-07` — second item "MacBook Air" → "Sony VAIO" (out of stock); figures unchanged.
- `TC-08` — second item "MacBook Air" → "Sony VAIO" (out of stock).
- Test data — "Sony VAIO" replaces "MacBook Air"; "Update" described as a per-line form. Open questions 1 and 4 updated with the live behaviour (dated 2026-12-09).

**Kept unchanged because of a filed bug**

- `TC-01` — PRAC-106 (line "Total" for quantity 2 reads $1,202.00, not $1,204.00).
- `TC-03` — PRAC-107 (header shows a "0" badge, no "0 item(s) - $0.00" summary).
- `TC-06` — PRAC-106.
- `TC-10` — PRAC-106 (line "Total" for quantity 100 reads $60,002.00, not $60,200.00).
- `TC-11` — PRAC-106 (line "Total" for quantity 9999 under-counts).
- `TC-12` — PRAC-107.
- `TC-05` (changed above) still carries the PRAC-106 line-total expectations.

`TC-04` and `TC-09` match the live store and are unchanged.

## Revision 2026-12-14

Review fixes; no case added, removed or renumbered. Sources: `TestRuns/PRAC-26/20261208-174905/report.md`, `TestRuns/PRAC-26/20261209-revised/report.md`, `BugReports/PRAC-26/`, `TestCases/PRAC-22-test-cases.md` (revision 2026-12-09).

**Jira**

- Header table — added "Published to Jira": `TC-01` … `TC-06` → PRAC-88 … PRAC-93 (mapping from the 2026-12-08 run report); `TC-07` … `TC-12` not in Jira yet.
- Index — added a `Jira` column; every case block got a **Jira** row.

**Changed (Jira-visible for `TC-01` … `TC-06`)**

- `TC-03` (PRAC-90) — note under the expected results: the pre-redesign "$0.00 … cart drawer" wording replaced by a pointer to Open question 1's dated 2026-12-09 text. Expected results unchanged.
- `TC-04` (PRAC-91) — expected result 2: "linking to … (`index.php?route=common/home`)" loosened to "the link URL contains `route=common/home`". PRAC-22 recorded on 2026-12-09 that the store's "Continue" links now go to `?route=common/home&language=en-gb` (no `index.php`); the exact URL is not recorded for the empty cart page.
- `TC-05` (PRAC-92) — steps 1–2 ("Replace … and click Update") split into four single-action steps; expected results now say after which step they apply. Expectations unchanged (still PRAC-106 for the MacBook line total).
- `TC-06` (PRAC-93) — step 1 split into "Replace …" and "Click the "Update" control"; refresh is now step 3. Expectations unchanged.

**Changed (not in Jira yet)**

- `TC-09` — precondition no longer points at `TC-01`; it sets up its own state (MacBook in the cart, quantity replaced with "2" and "Update" clicked).
- `TC-10` — dated stock note added (depends on MacBook stock; MacBook Air ran out by 2026-12-08).
- `TC-11` — expected result 3 now gives exact figures: line "Total" and cart "Total" "$6,019,398.00", "Sub-Total" "$4,999,500.00"; note that the line total is affected by PRAC-106; dated stock note added.
- `TC-12` — step 1 split into "Replace …" and "Click the "Update" control" (removal is now step 3); precondition and a note say the "1 item(s) - $602.00" starting state cannot be confirmed while PRAC-107 is open.

**Other**

- Test data — "Continue" row loosened as in `TC-04`; added header strings "1 item(s) - $602.00" and "2 item(s) - $1,204.00" (`TC-12`); "0 item(s) - $0.00" row names its cases.
- Index — rows reordered P1 → P2 → P3 (`TC-11` and `TC-12` moved above `TC-09` and `TC-10`); ids unchanged.
- `TC-` / `AC-` ids in prose backticked.
- Summaries reworded to start with a verb (index, case heading and Summary field), meaning unchanged; steps and expected results unchanged:
  - `TC-06` (PRAC-93) — "Keep an updated quantity after a refresh of the cart page" (was "An updated quantity survives …").
  - `TC-10` — "Accept a large in-stock quantity and scale the totals with it".
  - `TC-11` — "Accept a quantity beyond available stock but flag it with "***"".
  - `TC-12` — "Reflect a quantity update and a removal in the header cart summary" (was "The header cart summary follows …").
- Header — "Cases 12 (4 from AC, 8 added)" → "12 (9 from AC, 3 inferred)", matching Traceability (`TC-01`–`TC-06`, `TC-09`, `TC-10`, `TC-12` traced to an AC; `TC-07`, `TC-08`, `TC-11` inferred); same counting method as PRAC-21, PRAC-22 and PRAC-27.
- `TC-07` — note now also records that the case passed on 2026-12-09 with "Sony VAIO" as the second item (`TestRuns/PRAC-26/20261209-revised/report.md`); it was dated only 2026-09-11.
- `TC-01`, `TC-05`, `TC-06`, `TC-10` — added an inline PRAC-106 note like `TC-11`'s, giving the line "Total" read on 2026-12-09 (`TC-01`/`TC-06` $1,202.00; `TC-05` $1,202.00 and $3,602.00; `TC-10` $60,002.00; Sub-Total and Total matched). Expectations kept.
