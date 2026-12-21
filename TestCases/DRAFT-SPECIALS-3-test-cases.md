# DRAFT-SPECIALS-3 — Sale badges show the real saving

| | |
|---|---|
| Story | Draft, not in Jira yet (the Jira connector was unavailable). Rename this file and its tags to the Jira key once the story is created. |
| Epic | Specials & Promotions (draft) |
| Status | Draft — reviewed 2026-12-18 (`test-case-reviewer`, `story-coverage-reviewer`), fixes applied |
| Feature | Sale Badges |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 9 (7 from acceptance criteria, 2 inferred) |
| Automated in | not yet |

> As a shopper, I want sale badges and struck-through prices on product tiles to show the real discount, So that I can trust the savings the store advertises.

| ID | Given | When | Then |
|---|---|---|---|
| `AC-01` | A product tile in "Featured" or "Deals of the Day" has a sale badge | The shopper reads the tile | The badge percentage equals the difference between the struck-through price and the new price (for example -18% for $170.00 → $140.00). |
| `AC-02` | A product tile shows a struck-through price and a new price | The shopper opens that product | The product page shows the same new price as the tile. *(Needs verification: on 2026-12-18 the iMac tile showed $170.00 → $140.00, while the product page showed $170.00 with "Ex Tax: $140.00", so the "saving" may be the tax)* |

The badge text uses a plain hyphen-minus (`-20%`), checked in the page source. Cases that knowingly fail
point to draft bug `BugReports/NO-STORY/BUG-02`; replace it with the PRAC key once the bug is filed.

## Test data

Captured on the live store on 2026-12-18:
- Tile values: `TestRuns/NO-STORY/20261218-bug-repro/BUG-02-deal-tiles.png` and `BUG-02-featured-tiles.png`, and `TestRuns/DRAFT-SPECIALS/20261218-verify/home-page-source.html`.
- Product-page prices: browser screenshots in `TestRuns/NO-STORY/20261218-bug-repro/`. HTC Touch HD (`BUG-02`) and iMac (`BUG-02b`) were checked by the runner; the other six are screenshots in `prices/BUG-02d/`, where the runner checked only Nikon D300.

| Section | Product (id) | Badge | Struck-through → new | Exact saving | Product page | Ex Tax |
|---|---|---|---|---|---|---|
| Deals of the Day | HTC Touch HD (28) | -20% | $150.00 → $120.00 | 20.0% | $146.00 | $120.00 |
| Deals of the Day | Canon EOS 5D (30) | -22% | $140.00 → $110.00 | 21.4% | $134.00 | $110.00 |
| Deals of the Day | iPod Touch (32) | -20% | $200.00 → $160.00 | 20.0% | $194.00 | $160.00 |
| Deals of the Day | iPhone (40) | -23% | $130.00 → $101.00 | 22.3% | $123.20 | $101.00 |
| Featured | iPod Shuffle (34) | -17% | $180.00 → $150.00 | 16.7% | $182.00 | $150.00 |
| Featured | iPod Nano (36) | -23% | $130.00 → $100.00 | 23.1% | $122.00 | $100.00 |
| Featured | iMac (41) | -18% | $170.00 → $140.00 | 17.6% | $170.00 | $140.00 |
| Featured | Nikon D300 (31) | -27% | $110.00 → $80.00 | 27.3% | $98.00 | $80.00 |
| Top Products | HTC Touch HD (28) | "New", no sale badge | one price, $120.00 | — | $146.00 | $120.00 |

The signed-in shopper in TC-09 is a fresh account `qa.badges.<random>@example.com`, registered through
`index.php?route=account/register`.

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Show the iMac tile's new price on the iMac product page | P1 |
| TC-02 | Show the HTC Touch HD tile's new price on its product page | P2 |
| TC-03 | Match the badge to the saving on a tile whose saving is a whole percent | P2 |
| TC-04 | Match the badge to the saving on a tile whose saving is not a whole percent | P2 |
| TC-05 | Match the badge to the saving on the remaining sale tiles | P2 |
| TC-06 | Match the badge to the saving in `AC-01`'s own example | P3 |
| TC-07 | Show the product's regular price as the struck-through price | P3 |
| TC-08 | Show no sale badge or struck-through price on a tile without a discount | P3 |
| TC-09 | Show the iMac tile's new price on the product page to a signed-in shopper | P3 |

---

## Test cases

### TC-01 — Show the iMac tile's new price on the iMac product page

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Sale Badges |
| **Summary** | Show the iMac tile's new price on the iMac product page |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Featured"
2. Click the "iMac" tile

**Expected Result:**

The iMac product page shows the price $140.00, the new price on the tile.

*Fails on 2026-12-18: the product page shows $170.00 and "Ex Tax: $140.00" (draft bug `NO-STORY/BUG-02`, Open question 1).*

---

### TC-02 — Show the HTC Touch HD tile's new price on its product page

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Sale Badges |
| **Summary** | Show the HTC Touch HD tile's new price on its product page |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Click the "HTC Touch HD" tile

**Expected Result:**

The HTC Touch HD product page shows the price $120.00, the new price on the tile.

*Fails on 2026-12-18: the product page shows $146.00 and "Ex Tax: $120.00" (draft bug `NO-STORY/BUG-02`, Open question 1).*

---

### TC-03 — Match the badge to the saving on a tile whose saving is a whole percent

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Sale Badges |
| **Summary** | Match the badge to the saving on a tile whose saving is a whole percent |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Read the "HTC Touch HD" tile

**Expected Result:**

The badge reads "-20%", matching $150.00 → $120.00 (a 20.0% saving).

---

### TC-04 — Match the badge to the saving on a tile whose saving is not a whole percent

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Sale Badges |
| **Summary** | Match the badge to the saving on a tile whose saving is not a whole percent |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Read the "Canon EOS 5D" tile

**Expected Result:**

Blocked by Open question 2: $140.00 → $110.00 is a 21.4% saving, and the expected badge depends on the rounding rule the team chooses.

*On 2026-12-18 the badge reads "-22%".*

---

### TC-05 — Match the badge to the saving on the remaining sale tiles

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Sale Badges |
| **Summary** | Match the badge to the saving on the remaining sale tiles |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Deals of the Day"
2. Read the "iPod Touch" and "iPhone" tiles
3. Scroll to "Featured"
4. Read the "iPod Shuffle", "iPod Nano" and "Nikon D300" tiles

**Expected Result:**

Each badge matches its tile's saving:

| Tile | Saving | Expected badge |
|---|---|---|
| iPod Touch | $200.00 → $160.00, 20.0% | "-20%" |
| iPhone | $130.00 → $101.00, 22.3% | blocked by Open question 2 (shows "-23%") |
| iPod Shuffle | $180.00 → $150.00, 16.7% | blocked by Open question 2 (shows "-17%") |
| iPod Nano | $130.00 → $100.00, 23.1% | blocked by Open question 2 (shows "-23%") |
| Nikon D300 | $110.00 → $80.00, 27.3% | blocked by Open question 2 (shows "-27%") |

---

### TC-06 — Match the badge to the saving in `AC-01`'s own example

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Sale Badges |
| **Summary** | Match the badge to the saving in `AC-01`'s own example |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Featured"
2. Read the "iMac" tile

**Expected Result:**

The badge reads "-18%", matching $170.00 → $140.00 (a 17.6% saving, the example in `AC-01`).

---

### TC-07 — Show the product's regular price as the struck-through price

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Sale Badges |
| **Summary** | Show the product's regular price as the struck-through price |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Featured"
2. Note the struck-through price on the "iPod Shuffle" tile
3. Click the "iPod Shuffle" tile

**Expected Result:**

Blocked by Open question 3: whether the struck-through price should equal the product-page price ($182.00) or the price before tax ($150.00) is not agreed.

*On 2026-12-18 the tile shows $180.00 struck through, which matches neither.*

---

### TC-08 — Show no sale badge or struck-through price on a tile without a discount

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Sale Badges |
| **Summary** | Show no sale badge or struck-through price on a tile without a discount |
| **Preconditions** | User is on the store home page |

**Steps:**

1. Scroll to "Top Products"
2. Read the "HTC Touch HD" tile

**Expected Result:**

The tile shows a single price and no percentage badge or struck-through price.

*Passes on 2026-12-18: the tile shows a "New" badge and one price, $120.00. That price is again the price before tax (Open question 1).*

---

### TC-09 — Show the iMac tile's new price on the product page to a signed-in shopper

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Sale Badges |
| **Summary** | Show the iMac tile's new price on the product page to a signed-in shopper |
| **Preconditions** | A fresh account `qa.badges.<random>@example.com` is registered and signed in; user is on the store home page |

**Steps:**

1. Scroll to "Featured"
2. Click the "iMac" tile

**Expected Result:**

The iMac product page shows the price $140.00, the new price on the tile.

*Not run. Added because the store can price differently for signed-in customers; blocked by Open question 1 like TC-01.*

---

## Traceability

- TC-01 -> `AC-02` - happy path (tile price = product price), P1
- TC-02 -> `AC-02` - data (second product), P2
- TC-03 -> `AC-01` - happy path (badge), P2
- TC-04 -> `AC-01` - boundary (rounding), P2
- TC-05 -> `AC-01` - data (remaining tiles), P2
- TC-06 -> `AC-01` - boundary (the AC's example), P3
- TC-07 -> inferred (no AC) - data (struck-through price), P3
- TC-08 -> `AC-01` - negative (no discount, no badge), P3
- TC-09 -> inferred (no AC) - data (signed-in shopper), P3

Manual-only: none.

## Open questions for the team

1. **Is the new price on a tile meant to be the price before tax?** In all 8 sale tiles, and on the "Top Products" tiles, the price shown equals the product's "Ex Tax" price, while the product page and cart charge the price with tax. If that is intended, the tile must say so, and TC-01, TC-02 and TC-09 change. Draft bug `NO-STORY/BUG-02` covers this.
2. **How is the badge percentage rounded?** `AC-01`'s example (17.6% → -18%) fits rounding to the nearest whole percent and rounding up. Canon EOS 5D (21.4% → -22%) and iPhone (22.3% → -23%) fit only rounding up; iPod Nano (23.1% → -23%) and Nikon D300 (27.3% → -27%) fit only rounding to the nearest. No rule matches all 8 badges, so TC-04 and four rows of TC-05 can't be fixed yet.
3. **What should the struck-through price be?** For 7 of the 8 tiles it matches neither the product-page price nor the price before tax (for example iPod Shuffle: $180.00 struck through, $182.00 on the product page, $150.00 before tax). `AC-01` also doesn't say whether it includes tax. TC-07 depends on the answer.
