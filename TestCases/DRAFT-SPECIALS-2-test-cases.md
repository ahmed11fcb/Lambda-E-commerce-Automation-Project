# DRAFT-SPECIALS-2 — Deals of the Day with a countdown

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Rename this file and its tags to the Jira key once the story is created. |
| Epic | Specials & Promotions (draft) |
| Status | Draft — reviewed 2026-12-18 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Deals of the Day |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 12 (11 from acceptance criteria, 1 inferred) |
| Automated in | not yet |

> As a shopper, I want to see today's deals on the home page with a countdown, So that I know which discounts are available and how long they last.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | The shopper is on the home page | The shopper scrolls to "Deals of the Day" | Four product tiles are shown, each with a discount badge, the original price struck through, the deal price and an "Add to Cart" button. |
| `AC-02` | The "Deals of the Day" section is visible | The shopper watches the countdown | The Days / Hrs / Min / Sec counter counts down once a second. |
| `AC-03` | A deal tile shows an original and a deal price | The shopper adds that product to the cart and opens the cart | The cart charges the deal price shown on the tile. *(Needs verification: on 2026-12-18 HTC Touch HD showed $150.00 → $120.00 on the tile, but the product page and the cart total charged $146.00; $120.00 is its price excluding tax)* |
| `AC-04` | The countdown reaches zero | The shopper reloads the home page | The deals end or are replaced by the next day's deals. *(Needs verification: not observed)* |

Values marked "yes" in the test data were captured on the live store on 2026-12-18 in headed Chrome with
TestCaseRunner. Evidence:
- `TestRuns/NO-STORY/20261218-bug-repro/`: `BUG-02` (HTC Touch HD tile, product page, cart) and `prices/BUG-02d` (iPhone product page);
- `TestRuns/DRAFT-SPECIALS/20261218-verify/`: `run-2/V-04` (tile "Add to Cart"), `run-2/V-05` (countdown across a reload, 16:01), `countdown-1349/` (countdown at 13:49), `home-page-source.html` (tile markup).

Cases that knowingly fail point to draft bug `BugReports/NO-STORY/BUG-02`; replace it with the PRAC key
once the bug is filed.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| "Deals of the Day" / "Grab them before time runs out" | section heading and subtitle on the home page | yes |
| DAYS / HRS / MIN / SEC | countdown labels | yes |
| countdown value on page load | the value the countdown starts from | yes — 00 : 22 : 59 : 55 at 13:49 and 00 : 22 : 59 : 56 at 16:01, so it restarts at 23 hours on every load (Open question 4) |
| HTC Touch HD (28): -20%, ~~$150.00~~ $120.00 | deal tile 1 | yes — product page $146.00, Ex Tax $120.00; cart Total $146.00 |
| Canon EOS 5D (30): -22%, ~~$140.00~~ $110.00 | deal tile 2 | yes |
| iPod Touch (32): -20%, ~~$200.00~~ $160.00 | deal tile 3 | yes |
| iPhone (40): -23%, ~~$130.00~~ $101.00 | deal tile 4 | yes — product page $123.20, Ex Tax $101.00 |
| "Add to Cart" on a deal tile | the tile button used in TC-05 | yes — it is a link to the product page (`product_id=…`); clicking it opens the product page and adds nothing (Open question 5) |
| a fresh account `qa.deals.<random>@example.com` | the signed-in shopper in TC-11 | none needed — registered through `index.php?route=account/register` |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Show four deal tiles in "Deals of the Day" | P1 |
| TC-02 | Count the deals countdown down once a second | P1 |
| TC-03 | Charge the HTC Touch HD deal price in the cart | P1 |
| TC-04 | Show a struck-through price and a deal price on each deal tile | P2 |
| TC-05 | Add a deal product to the cart with the tile's "Add to Cart" button | P2 |
| TC-06 | Keep counting down from the same deadline after reloading the home page | P2 |
| TC-07 | Charge the iPhone deal price in the cart | P2 |
| TC-08 | Charge twice the deal price for a quantity of 2 | P2 |
| TC-09 | Show the countdown labels Days, Hrs, Min and Sec | P3 |
| TC-10 | Decrease the minutes when the seconds pass 00 | P3 |
| TC-11 | Charge the deal price to a signed-in shopper | P3 |
| TC-12 | End or replace the deals when the countdown reaches zero | P3 |

---

## Test cases

### TC-01 — Show four deal tiles in "Deals of the Day"

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Deals of the Day |
| **Summary** | Show four deal tiles in "Deals of the Day" |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"

**Expected Result:**

The section shows exactly four product tiles: HTC Touch HD, Canon EOS 5D, iPod Touch and iPhone.

*The names hold only while the deals stay the same (Open question 3).*

---

### TC-02 — Count the deals countdown down once a second

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Deals of the Day |
| **Summary** | Count the deals countdown down once a second |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Note the countdown value
3. Wait 5 seconds
4. Note the countdown value again

**Expected Result:**

The second value is 5 seconds lower than the first (±1 second).

---

### TC-03 — Charge the HTC Touch HD deal price in the cart

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Deals of the Day |
| **Summary** | Charge the HTC Touch HD deal price in the cart |
| **Preconditions** | User is on the store home page; the cart is empty |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click the "HTC Touch HD" tile
3. Click "Add to Cart" on the product page
4. Open the shopping cart

**Expected Result:**

The cart's "Total" row reads $120.00, the deal price on the tile.

*Fails on 2026-12-18: the cart Total is $146.00 (draft bug `NO-STORY/BUG-02`, Open question 1).*

---

### TC-04 — Show a struck-through price and a deal price on each deal tile

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Deals of the Day |
| **Summary** | Show a struck-through price and a deal price on each deal tile |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"

**Expected Result:**

Each tile shows these prices:

| Tile | Struck-through price | Deal price |
|---|---|---|
| HTC Touch HD | $150.00 | $120.00 |
| Canon EOS 5D | $140.00 | $110.00 |
| iPod Touch | $200.00 | $160.00 |
| iPhone | $130.00 | $101.00 |

*The badges are checked in `DRAFT-SPECIALS-3`. The prices hold only while the deals stay the same (Open question 3).*

---

### TC-05 — Add a deal product to the cart with the tile's "Add to Cart" button

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Deals of the Day |
| **Summary** | Add a deal product to the cart with the tile's "Add to Cart" button |
| **Preconditions** | User is on the store home page; the cart is empty |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click "Add to Cart" on the "iPod Touch" tile
3. Open the shopping cart

**Expected Result:**

The cart holds one line, "iPod Touch", with quantity 1.

*Fails on 2026-12-18: the button opens the iPod Touch product page and the cart stays empty ("Your shopping cart is empty!"). Whether the button is meant to add directly is Open question 5.*

---

### TC-06 — Keep counting down from the same deadline after reloading the home page

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Deals of the Day |
| **Summary** | Keep counting down from the same deadline after reloading the home page |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Note the countdown value and the time
3. Wait 60 seconds
4. Reload the home page
5. Scroll to "Deals of the Day"
6. Note the countdown value and the time

**Expected Result:**

The second value is lower than the first by the time that passed between the two readings (±2 seconds).

*Fails on 2026-12-18: the countdown restarts at 00 : 22 : 59 : 5x on every page load — it read 00 : 22 : 59 : 55 at 13:49 and 00 : 22 : 59 : 56 at 16:01 (Open question 4).*

---

### TC-07 — Charge the iPhone deal price in the cart

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Deals of the Day |
| **Summary** | Charge the iPhone deal price in the cart |
| **Preconditions** | User is on the store home page; the cart is empty |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click the "iPhone" tile
3. Click "Add to Cart" on the product page
4. Open the shopping cart

**Expected Result:**

The cart's "Total" row reads $101.00, the deal price on the tile.

*Expected to fail like TC-03: the iPhone product page shows $123.20 on 2026-12-18; the cart was not checked (draft bug `NO-STORY/BUG-02`, Open question 1).*

---

### TC-08 — Charge twice the deal price for a quantity of 2

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Deals of the Day |
| **Summary** | Charge twice the deal price for a quantity of 2 |
| **Preconditions** | User is on the store home page; the cart is empty |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click the "HTC Touch HD" tile
3. Enter "2" in "Qty" on the product page
4. Click "Add to Cart"
5. Open the shopping cart

**Expected Result:**

The cart's "Total" row reads $240.00, twice the $120.00 deal price.

*Blocked by Open question 1 (whether the deal price includes tax). Line totals above quantity 1 are already wrong in PRAC-106.*

---

### TC-09 — Show the countdown labels Days, Hrs, Min and Sec

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Deals of the Day |
| **Summary** | Show the countdown labels Days, Hrs, Min and Sec |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"

**Expected Result:**

The countdown shows four two-digit values labelled "DAYS", "HRS", "MIN" and "SEC".

---

### TC-10 — Decrease the minutes when the seconds pass 00

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Deals of the Day |
| **Summary** | Decrease the minutes when the seconds pass 00 |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Note the MIN value while SEC reads "00"
3. Wait 1 second

**Expected Result:**

SEC reads "59" and MIN is 1 lower than the value noted in step 2.

---

### TC-11 — Charge the deal price to a signed-in shopper

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Deals of the Day |
| **Summary** | Charge the deal price to a signed-in shopper |
| **Preconditions** | A fresh account `qa.deals.<random>@example.com` is registered and signed in; the cart is empty; user is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click the "HTC Touch HD" tile
3. Click "Add to Cart" on the product page
4. Open the shopping cart

**Expected Result:**

The cart's "Total" row reads $120.00, the deal price on the tile.

*Not run. Added because the store can price differently for signed-in customers; blocked by Open question 1 like TC-03.*

---

### TC-12 — End or replace the deals when the countdown reaches zero

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Deals of the Day |
| **Summary** | End or replace the deals when the countdown reaches zero |
| **Preconditions** | User is on the store home page; the countdown is under one minute from zero |

**Steps:**

1. Wait until the countdown reaches 00 : 00 : 00 : 00
2. Reload the home page
3. Scroll to "Deals of the Day"

**Expected Result:**

Blocked by Open question 2: `AC-04` allows either outcome ("the deals end or are replaced"), so the expected result can't be fixed yet.

*Manual-only: a person must keep the page open for 23 hours until the countdown ends, because a reload restarts it (Open question 4).*

---

## Traceability

- TC-01 -> `AC-01` - happy path (four tiles), P1
- TC-02 -> `AC-02` - happy path (countdown), P1
- TC-03 -> `AC-03` - happy path (deal price charged), P1
- TC-04 -> `AC-01` - data (tile prices), P2
- TC-05 -> `AC-01` - happy path (tile "Add to Cart" button), P2
- TC-06 -> `AC-02` - state (countdown across a reload), P2
- TC-07 -> `AC-03` - data (second product), P2
- TC-08 -> `AC-03` - boundary (quantity 2), P2
- TC-09 -> `AC-02` - cosmetic (labels), P3
- TC-10 -> `AC-02` - boundary (seconds rollover), P3
- TC-11 -> inferred (no AC) - data (signed-in shopper), P3
- TC-12 -> `AC-04` - boundary (countdown reaches zero), P3

Manual-only: TC-12 (needs a person at the page for 23 hours).

## Open questions for the team

1. **Does the tile's deal price include tax?** The tile shows $120.00 for HTC Touch HD; the store charges $146.00 ($120.00 + $2.00 eco tax + 20% VAT). Every other price in the store is shown with tax. TC-03, TC-07, TC-08 and TC-11 expect the tile price as the Total. Draft bug `NO-STORY/BUG-02` covers this.
2. **What happens when the countdown reaches zero?** `AC-04` says the deals "end or are replaced". The team must pick one, and say whether the same four products come back the next day.
3. **Are the four deal products fixed?** TC-01 and TC-04 name the four products and prices seen on 2026-12-18. If the deals change daily, these cases should check the structure of the tiles instead.
4. **Is the countdown a real deadline?** It restarts at about 23 hours on every page load (13:49 and 16:01 both read 00 : 22 : 59 : 5x), so the "time left" it shows is not real. If it should count down to a fixed time, TC-06 is a bug to file.
5. **Should "Add to Cart" on a deal tile add the product directly?** It is a link to the product page. If that is intended, the label should say something like "View" and TC-05 changes; if not, TC-05 is a bug to file.
