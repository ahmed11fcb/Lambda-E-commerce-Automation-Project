# PRAC-27 — Proceed from Cart to Checkout

| | |
|---|---|
| Story | [PRAC-27](https://your-domain.atlassian.net/browse/PRAC-27) — Proceed from Cart to Checkout |
| Status | To Do |
| Priority | High |
| Feature | Checkout |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 15 (8 from AC, 7 inferred) |

> As a shopper, I want to move from my cart into the checkout flow, So that I can
> complete my purchase.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` — **product_id=41** | the product added to make the cart non-empty (`TC-02`, `TC-03`, `TC-04`, `TC-05`, `TC-06`, `TC-08`, `TC-12`, `TC-13`, `TC-15`) | used in the 2026-12-08 run (`TC-04` lists it at quantity 1); price not recorded |
| `index.php?route=checkout/checkout` | checkout page — direct-navigation target in `TC-01` and `TC-05`; `TC-02`, `TC-06` and `TC-08` assert the URL contains `route=checkout/checkout` | yes — confirmed reachable; shows the empty-cart state when the cart is empty and the checkout form otherwise (lands on `?route=checkout/checkout&language=en-gb`, 2026-12-08) |
| `Your shopping cart is empty!` | exact empty-cart message asserted in `TC-01`, `TC-05`, `TC-07`, `TC-15`; asserted absent in `TC-13` | yes — confirmed on the live store |
| `Checkout` | button label on the cart page (`AC-02`, `TC-02`, `TC-06`, `TC-07`, `TC-08`, `TC-09`, `TC-10`, `TC-12`, `TC-13`, `TC-15`) | yes — confirmed present when the cart has items; not shown on the empty-cart page (2026-12-09, see Open question 3) |
| `Continue Shopping` | button label on the cart page when the cart has items (`AC-03` says "Continue"; `TC-03`, `TC-04`, `TC-11`) | yes — confirmed 2026-12-09, returns to the homepage (an empty cart shows "Continue" instead) |
| `route=common/home` | part of the homepage URL asserted in `TC-03` and `TC-14` | yes — "Continue Shopping" lands on `?route=common/home&language=en-gb` (2026-12-08 and 2026-12-09) |
| `First Name` | checkout-form field whose presence shows the checkout form opened (`TC-02`, `TC-13`) | yes — visible after "Checkout" (2026-12-08) |
| `Register Account` / `Guest Checkout` | the two radios on the checkout page; "Register Account" is selected by default (`TC-06`); their absence for a signed-in shopper is checked in `TC-08` | yes for a guest — seen 2026-12-08/09 (Open question 1); the earlier "exact label unknown" is resolved by that observation. For a signed-in shopper: **needs a live check** (Open question 4) |
| `MacBook` — **product_id=43** | the product in the order-summary and multi-line cases (`TC-09`, `TC-10`, `TC-11`); no required options | yes — verified in `TestCases/PRAC-26-test-cases.md` (2026-12-09) and CLAUDE.md product table |
| `Sony VAIO` — **product_id=46** | the second line in `TC-10` and `TC-11`; no required options | yes — verified in `TestCases/PRAC-26-test-cases.md` (2026-12-09) and CLAUDE.md product table |
| `$500.00` / `$602.00` | MacBook "Sub-Total" (ex tax) / "Total" (incl. tax) for one MacBook, expected in the checkout order summary (`TC-09`) | prices yes (CLAUDE.md, PRAC-26 cart page); shown in the **checkout** order summary — **needs a live check** (Open question 5) |
| `Update` | the per-line control on the cart page that applies a quantity change (`TC-10`, `TC-11`) | yes — verified 2026-12-09 in `TestCases/PRAC-26-test-cases.md` (each line has its own form) |
| `Remove` | the per-line control on the cart page that deletes the "iMac" line (`TC-05`, `TC-15`) | yes — verified in `TestCases/PRAC-26-test-cases.md` (`title="Remove"`, a cross icon); used in `TC-05`, which passed 2026-12-08 |
| `2` / `3` | the "MacBook" quantity typed before "Update" (`TC-10` uses "2", `TC-11` uses "3"); "Sony VAIO" stays at "1" | none needed — test inputs; the quantity field and "Update" were verified in `TestCases/PRAC-26-test-cases.md` (2026-12-09) |
| a freshly registered account — First Name "Qa", Last Name "Checkout", e-mail `qa.checkout.<random>@example.com` (`<random>` = new random string per run), password `Qa!Checkout2026x` | the signed-in shopper in `TC-08` | none needed — registered at `index.php?route=account/register` in the precondition |
| `Logout` | account-menu entry showing the shopper is still signed in (`TC-08`) | partly — a `route=account/logout` link after login was seen in the PRAC-29 run of 2026-12-09; on the checkout page: **needs a live check** |
| `index.php?route=checkout/cart` | cart page opened directly with an empty cart (`TC-14` step 1); the other cases reach it with "Open the cart page" | yes — verified 2026-09-11 in `TestCases/PRAC-26-test-cases.md` and CLAUDE.md "Useful routes" |
| `Continue` | the only button on the empty-cart page (`TC-14`) | label yes (2026-12-09, Open question 3); destination yes — `TestCases/PRAC-26-test-cases.md` verified on 2026-12-08 that the link URL contains `route=common/home` |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Opening the checkout page directly with an empty cart shows the empty-cart state | P1 |
| TC-02 | Clicking "Checkout" from the cart page with items in the cart opens the checkout flow | P1 |
| TC-03 | Clicking "Continue Shopping" from the cart page returns the shopper to the homepage | P1 |
| TC-08 | Keep a signed-in shopper signed in when clicking "Checkout" from the cart page | P1 |
| TC-09 | Carry the cart's line and totals into the checkout order summary | P1 |
| TC-04 | Preserve the cart contents after clicking "Continue Shopping" from the cart page | P2 |
| TC-05 | Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state | P2 |
| TC-06 | Offer a guest option at checkout without forcing account registration or login | P2 |
| TC-10 | Carry two cart lines with different quantities into the checkout order summary | P2 |
| TC-11 | Preserve two cart lines with different quantities after clicking "Continue Shopping" | P2 |
| TC-12 | Keep the cart contents after going back from checkout with the browser Back button | P2 |
| TC-07 | Clicking "Checkout" on the cart page while the cart is empty does not proceed to checkout steps | P3 — **Blocked — Open question 3** |
| TC-13 | Keep the checkout page and order summary after refreshing the checkout page | P3 |
| TC-14 | Return to the homepage when clicking "Continue" on the empty cart page | P3 |
| TC-15 | Show the empty-cart state when "Checkout" is clicked after the cart was emptied in another tab | P3 |

---

## Test cases

### TC-01 — Opening the checkout page directly with an empty cart shows the empty-cart state

| | |
|---|---|
| **ID** | TC-01 |
| **Feature** | Checkout |
| **Summary** | Opening the checkout page directly with an empty cart shows the empty-cart state |
| **Preconditions** | Shopper has a fresh session and has added nothing to the cart (the cart is empty) |

**Steps:**

1. Navigate directly to `index.php?route=checkout/checkout`, without going through the cart page

**Expected Result:**

1. The page shows "Your shopping cart is empty!"
2. No shipping, payment, or order-confirmation checkout steps are displayed

---

### TC-02 — Clicking "Checkout" from the cart page with items in the cart opens the checkout flow

| | |
|---|---|
| **ID** | TC-02 |
| **Feature** | Checkout |
| **Summary** | Clicking "Checkout" from the cart page with items in the cart opens the checkout flow |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"

**Expected Result:**

The URL contains `route=checkout/checkout` and the checkout form (the "First Name" field) is
shown — see Open question 1.

---

### TC-03 — Clicking "Continue Shopping" from the cart page returns the shopper to the homepage

| | |
|---|---|
| **ID** | TC-03 |
| **Feature** | Checkout |
| **Summary** | Clicking "Continue Shopping" from the cart page returns the shopper to the homepage |
| **Preconditions** | Shopper has a fresh session, has added "iMac" (product_id=41) to the cart and is on the cart page |

**Steps:**

1. On the cart page, click "Continue Shopping"

**Expected Result:**

The URL contains `route=common/home` and the homepage loads.

---

### TC-04 — Preserve the cart contents after clicking "Continue Shopping" from the cart page

| | |
|---|---|
| **ID** | TC-04 |
| **Feature** | Checkout |
| **Summary** | Preserve the cart contents after clicking "Continue Shopping" from the cart page |
| **Preconditions** | Shopper has a fresh session, has added "iMac" (product_id=41) to the cart and is on the cart page, which lists "iMac" at quantity "1" as the only line |

**Steps:**

1. Click "Continue Shopping"
2. From the homepage, open the cart again

**Expected Result:**

"iMac" is listed in the cart with quantity "1" — see Open question 2.

---

### TC-05 — Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state

| | |
|---|---|
| **ID** | TC-05 |
| **Feature** | Checkout |
| **Summary** | Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click the "Remove" control on the "iMac" line
5. Navigate directly to `index.php?route=checkout/checkout`

**Expected Result:**

The page shows "Your shopping cart is empty!" instead of any checkout step.

---

### TC-06 — Offer a guest option at checkout without forcing account registration or login

| | |
|---|---|
| **ID** | TC-06 |
| **Feature** | Checkout |
| **Summary** | Offer a guest option at checkout without forcing account registration or login |
| **Preconditions** | Shopper has a fresh session, is not logged in and has an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"

**Expected Result:**

The first checkout page shows a "Register Account" radio (selected by default) and a "Guest
Checkout" radio, and no login is required to see them — see Open question 1.

---

### TC-07 — Clicking "Checkout" on the cart page while the cart is empty does not proceed to checkout steps

| | |
|---|---|
| **ID** | TC-07 |
| **Feature** | Checkout |
| **Summary** | Clicking "Checkout" on the cart page while the cart is empty does not proceed to checkout steps |
| **Preconditions** | Shopper has a fresh session and has added nothing to the cart (the cart is empty) |

> **Blocked — Open question 3.** The empty-cart page has no "Checkout" control (live site
> 2026-12-08/09), so step 2 cannot be performed. No bug is filed; the expectation is kept until
> the team answers Open question 3.

**Steps:**

1. Open the cart page
2. Click "Checkout"

**Expected Result:**

The shopper is not taken to any shipping, payment, or confirmation step; the page still shows
"Your shopping cart is empty!" — see Open question 3.

---

### TC-08 — Keep a signed-in shopper signed in when clicking "Checkout" from the cart page

| | |
|---|---|
| **ID** | TC-08 |
| **Feature** | Checkout |
| **Summary** | Keep a signed-in shopper signed in when clicking "Checkout" from the cart page |
| **Preconditions** | Shopper has a fresh session, has registered a new account at `index.php?route=account/register` (First Name "Qa", Last Name "Checkout", e-mail `qa.checkout.<random>@example.com`, password `Qa!Checkout2026x`), is signed in to it and has an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"

**Expected Result:**

1. The URL contains `route=checkout/checkout`
2. The shopper is still signed in: the account menu shows "Logout"
3. The page shows neither a "Register Account" nor a "Guest Checkout" radio

Anything else about the signed-in checkout layout is Pending Open question 4 - record: which
sections the checkout page shows (personal details pre-filled or not, address selection) for a
signed-in shopper.

---

### TC-09 — Carry the cart's line and totals into the checkout order summary

| | |
|---|---|
| **ID** | TC-09 |
| **Feature** | Checkout |
| **Summary** | Carry the cart's line and totals into the checkout order summary |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "MacBook" product page (product_id=43)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"

**Expected Result:**

The checkout order summary lists "MacBook" at quantity "1" with "Sub-Total" "$500.00" and
"Total" "$602.00" — written from the story's "so that I can complete my purchase"; whether
`AC-02` requires it is Open question 5.

*The checkout order summary's layout is not recorded for this store (test data: needs a live
check); if it adds a shipping or other charge to "Total" before a shipping method is chosen,
record the lines shown and raise it rather than failing the case. The same handling applies to
`TestCases/PRAC-26-test-cases.md` `TC-16`.*

---

### TC-10 — Carry two cart lines with different quantities into the checkout order summary

| | |
|---|---|
| **ID** | TC-10 |
| **Feature** | Checkout |
| **Summary** | Carry two cart lines with different quantities into the checkout order summary |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "MacBook" product page (product_id=43)
2. Click "Add to Cart"
3. Open the "Sony VAIO" product page (product_id=46)
4. Click "Add to Cart"
5. Open the cart page
6. Replace the quantity of the "MacBook" line with "2"
7. Click the "Update" control on the "MacBook" line
8. Click "Checkout"

**Expected Result:**

The checkout order summary lists "MacBook" at quantity "2" and "Sony VAIO" at quantity "1" —
see Open question 5.

---

### TC-11 — Preserve two cart lines with different quantities after clicking "Continue Shopping"

| | |
|---|---|
| **ID** | TC-11 |
| **Feature** | Checkout |
| **Summary** | Preserve two cart lines with different quantities after clicking "Continue Shopping" |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "MacBook" product page (product_id=43)
2. Click "Add to Cart"
3. Open the "Sony VAIO" product page (product_id=46)
4. Click "Add to Cart"
5. Open the cart page
6. Replace the quantity of the "MacBook" line with "3"
7. Click the "Update" control on the "MacBook" line
8. Click "Continue Shopping"
9. From the homepage, open the cart again

**Expected Result:**

The cart lists "MacBook" at quantity "3" and "Sony VAIO" at quantity "1" — see Open question 2.

---

### TC-12 — Keep the cart contents after going back from checkout with the browser Back button

| | |
|---|---|
| **ID** | TC-12 |
| **Feature** | Checkout |
| **Summary** | Keep the cart contents after going back from checkout with the browser Back button |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"
5. Click the browser Back button

**Expected Result:**

The cart page lists "iMac" at quantity "1".

---

### TC-13 — Keep the checkout page and order summary after refreshing the checkout page

| | |
|---|---|
| **ID** | TC-13 |
| **Feature** | Checkout |
| **Summary** | Keep the checkout page and order summary after refreshing the checkout page |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page
4. Click "Checkout"
5. Refresh the page

**Expected Result:**

1. The checkout form (the "First Name" field) is still shown
2. The order summary still lists "iMac"
3. The page does not show "Your shopping cart is empty!"

---

### TC-14 — Return to the homepage when clicking "Continue" on the empty cart page

| | |
|---|---|
| **ID** | TC-14 |
| **Feature** | Checkout |
| **Summary** | Return to the homepage when clicking "Continue" on the empty cart page |
| **Preconditions** | Shopper has a fresh session and has added nothing to the cart (the cart is empty) |

**Steps:**

1. Navigate to `index.php?route=checkout/cart`
2. Click "Continue"

**Expected Result:**

The URL contains `route=common/home` and the homepage loads.

---

### TC-15 — Show the empty-cart state when "Checkout" is clicked after the cart was emptied in another tab

| | |
|---|---|
| **ID** | TC-15 |
| **Feature** | Checkout |
| **Summary** | Show the empty-cart state when "Checkout" is clicked after the cart was emptied in another tab |
| **Preconditions** | Shopper has a fresh session and an empty cart |

**Steps:**

1. Open the "iMac" product page (product_id=41)
2. Click "Add to Cart"
3. Open the cart page (tab A)
4. Open the cart page in a second tab of the same browser (tab B)
5. In tab B, click the "Remove" control on the "iMac" line
6. In tab A, without refreshing, click "Checkout"

**Expected Result:**

The page shows "Your shopping cart is empty!" and no shipping, payment, or order-confirmation
checkout steps are displayed (the empty-cart state of `AC-01`).

---

## Traceability

```
TC-01 -> AC-01 - negative, P1
TC-02 -> AC-02 - happy path, P1  (passed 2026-12-08 - flow observed under Open question 1)
TC-03 -> AC-03 - happy path, P1
TC-04 -> AC-03 - state/persistence, P2  (the "without losing the cart's contents" half of AC-03;
                  passed 2026-12-08 and 2026-12-09 - Open question 2 still asks whether it is a requirement)
TC-05 -> inferred (no AC) - negative variation, P2
TC-06 -> inferred (no AC) - data, P2  (AC-02 is silent on guest checkout - Open question 1; passed 2026-12-08)
TC-07 -> inferred (no AC) - edge, P3  (Blocked - Open question 3)
TC-08 -> AC-02 - data (role: signed-in shopper), P1  (layout beyond "still signed in" - Open question 4)
TC-09 -> inferred (no AC) - happy path (summary carries over), P1  (from the story's "so that"; Open question 5 asks whether AC-02 covers it)
TC-10 -> inferred (no AC) - boundary (two lines, quantity 2), P2  (Open question 5)
TC-11 -> AC-03 - boundary (two lines, quantity 3), P2  (Open question 2)
TC-12 -> inferred (no AC) - state/persistence (browser Back), P2
TC-13 -> inferred (no AC) - state/persistence (refresh), P3
TC-14 -> AC-03 - data variation (empty-cart "Continue"), P3
TC-15 -> AC-01 - edge (cart emptied in another tab), P3
```

Every acceptance criterion is covered by at least one P1 case. `TC-05`, `TC-06`, `TC-07`, `TC-09`,
`TC-10`, `TC-12` and `TC-13` have no AC behind them — raise them with the team, since they may be gaps in the acceptance criteria
themselves rather than extra tests. `TC-04` checks wording that is in `AC-03` itself.

## Open questions for the team

1. **`AC-02` does not say whether guest checkout is offered or an account/login is required**
   at the point the shopper clicks "Checkout" from the cart page. This affects both `TC-02`
   (does the checkout flow open directly into shipping details, or into a checkout-options
   screen first?) and `TC-06` (what is the exact guest-checkout control and its label?). Needs
   the intended flow and exact control wording from the team before these cases can be
   automated with confidence.
   *Live site 2026-12-09:* "Checkout" opens a single checkout page (`route=checkout/checkout`)
   with "Register Account" (default) and "Guest Checkout" radios plus personal details,
   shipping address and order summary — no separate checkout-options screen and no forced login.
   Until the team confirms the intended flow, `TC-02` and `TC-06` assert the behaviour observed on
   2026-12-09.
2. **`AC-03` does not say whether "Continue" actually preserves the cart**, only that the
   shopper should end up back on the homepage "without losing the cart's contents." `TC-04`
   asserts the AC's own wording, but needs the team to confirm this is genuinely a
   requirement (rather than an assumption baked into the AC) and not just current behavior.
   *Live site 2026-12-09:* the cart-page button is now labelled "Continue Shopping" (`TC-03`/`TC-04`
   updated); it returns to the homepage and the cart still holds the same item and quantity.
3. **The mechanism behind `TC-07` is unspecified.** When the cart is empty, is the "Checkout"
   button on the cart page disabled (so clicking does nothing), or is it clickable and simply
   re-shows the empty-cart state? The live store showed a "Checkout" control present in the
   cart summary even with an empty cart, described as "functionally unavailable" — the exact
   behavior needs confirming before the automated step asserts on it.
   *Live site 2026-12-09:* the empty-cart page shows only "Your shopping cart is empty!" and a
   "Continue" button — there is no "Checkout" control at all, so step 2 of `TC-07` cannot be
   performed as written.
4. **`AC-02` does not say what the checkout flow looks like for a signed-in shopper.** The
   observed flow (Open question 1) is a guest's: "Register Account" / "Guest Checkout" radios
   plus personal details. For a signed-in shopper, should those radios be absent, should personal
   details be pre-filled, and should a saved address be offered? `TC-08` asserts only that the
   shopper stays signed in (and is not offered to register or check out as a guest); the rest of
   the layout is pending this answer.
5. **`AC-02` says "Checkout" "opens the checkout flow" but not that the cart's lines and totals
   carry over into it.** `TC-09` and `TC-10` expect the order summary to list the same products
   and quantities as the cart, and `TC-09` also expects the same "Sub-Total" and "Total"
   (`TC-10` asserts products and quantities only), following the story's "so that I can complete
   my purchase". Please confirm that this is a requirement of `AC-02`, and which totals the
   summary must show.

## Revision 2026-12-09

Updated to the redesigned site (run `TestRuns/PRAC-27/20261208-174905/`, reviewer notes).

- `TC-03` — button label "Continue" → "Continue Shopping" (summary and step); the cart page with items no longer has a "Continue" button.
- `TC-04` — button label "Continue" → "Continue Shopping" (summary and step 2); expectation unchanged.
- Test data — "Continue" row replaced by "Continue Shopping"; "Checkout" and guest-option rows note what the live site shows.
- Open questions 1–3 — added what the live site does on 2026-12-09; not resolved in the cases.
- Left unchanged: `TC-07` (no "Checkout" control on the empty cart — Open question 3, not a filed bug); `TC-01`, `TC-02`, `TC-05`, `TC-06` passed and needed no change. No filed bug (PRAC-94…112) affects this story's cases.

## Revision 2026-12-14

Review fixes; no case added, removed or renumbered (this story has no Jira sub-tasks). Sources: `TestRuns/PRAC-27/20261208-174905/report.md` (+ Reviewer notes), `TestRuns/PRAC-27/20261209-revised/report.md`, Open questions 1–3 live notes, CLAUDE.md "Live-site facts" (iMac = product_id 41).

- Exact values — "a product" / "at least one item" / "the item(s)" → "iMac" (product_id=41); "the checkout page by its URL" → `index.php?route=checkout/checkout` (`TC-01`, `TC-05`).
- `TC-01` — step 1 "Confirm the shopping cart has no items" (not an action) moved into the precondition (fresh session, empty cart).
- `TC-02` — precondition no longer states the result of the steps; it is now "fresh session and an empty cart". Expected result made exact from Open question 1's live note: URL contains `route=checkout/checkout` and the "First Name" field is shown.
- `TC-03` — precondition names "iMac"; expected result now "URL contains `route=common/home` and the homepage loads".
- `TC-04` — step 1 "Note the item(s)" (not an action) removed; the precondition now names the starting line ("iMac" at quantity "1"). Steps renumbered 1–2. Expected result: "iMac" is listed with quantity "1".
- `TC-05` — precondition is now the true starting state (fresh session, empty cart); the removal step split into "Open the cart page" and "Click the "Remove" control on the "iMac" line"; checkout URL made exact. Expected result unchanged.
- `TC-06` — precondition is now the true starting state (no longer "has just clicked Checkout"); step 2 split into "Open the cart page" and "Click "Checkout""; step 3 "Look at …" removed (not an action) and folded into the expected result, which is now exact from Open question 1: "Register Account" (selected by default) and "Guest Checkout" radios, no login required.
- `TC-07` — step 1 "Confirm the shopping cart has no items" moved into the precondition; marked **Blocked — Open question 3** in its body and in the Index (no "Checkout" control on the empty cart; no bug filed). Expectation kept.
- Test data — iMac row carries product_id=41 and the cases that use it; checkout-URL row names `TC-02`/`TC-06`; added `route=common/home`, `First Name` and the `Register Account` / `Guest Checkout` rows; the "exact label unknown" guest row replaced.
- Traceability — `TC-02`, `TC-04`, `TC-06` no longer "blocked" (they passed on 2026-12-08; `TC-04` again on 2026-12-09); `TC-05`, `TC-07` and `TC-06` marked `inferred (no AC)` (Open question 1: `AC-02` is silent on guest checkout). `TC-04` stays on `AC-03`, because "without losing the cart's contents" is `AC-03`'s own wording. The note under the list and the "Cases" header row now match.
- `TC-` / `AC-` ids in prose backticked.
- Summaries reworded to start with a verb (index, case heading and Summary field), meaning unchanged:
  - `TC-04` — "Preserve the cart contents after clicking "Continue Shopping" from the cart page" (was "Cart contents are preserved …").
  - `TC-06` — "Offer a guest option at checkout without forcing account registration or login" (was "Checkout offers a guest option …").
- Header — "Cases 7 (4 traced to an AC, 3 inferred)" → "7 (4 from AC, 3 inferred)", the same wording as PRAC-21, PRAC-22 and PRAC-26.
- Open question 3 — live note said "step 3 of `TC-07` cannot be performed"; `TC-07` now has two steps and the "Checkout" click is step 2.
- Open question 1 — added that `TC-02` and `TC-06` assert the behaviour observed on 2026-12-09 until the team confirms the intended flow.
- Test data — "Confirm on the live store" cells that read "no — confirmed …" / "no — visible …" / "no — seen …" / "no — "Continue Shopping" lands …" now read "yes — …": they record a live confirmation.
- `TC-02`, `TC-06` — step "Add "iMac" (product_id=41) to the cart" split into "Open the "iMac" product page (product_id=41)" and "Click "Add to Cart""; the cases now have 4 steps. Expected results unchanged.
- `TC-05` — the same split; the case now has 5 steps and the direct navigation is step 5. Expected result unchanged.

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. Existing cases `TC-01`–`TC-07` unchanged and not renumbered.

- Cases added (superseded by the review fixes below):
  - `TC-08` (P1, `AC-02`) — a signed-in shopper stays signed in at checkout ("Logout" shown, no "Register Account" / "Guest Checkout" radios); the rest of the layout pending Open question 4.
  - `TC-09` (P1, `AC-02`) — one MacBook: order summary shows "MacBook", quantity "1", "Sub-Total" "$500.00", "Total" "$602.00" (Open question 5).
  - `TC-10` (P2, `AC-02`, boundary) — MacBook quantity "2" plus Sony VAIO quantity "1" both carried into the order summary (Open question 5).
  - `TC-11` (P2, `AC-03`, boundary) — MacBook quantity "3" plus Sony VAIO quantity "1" unchanged after "Continue Shopping" (Open question 2).
  - `TC-12` (P2, inferred, state) — browser Back from checkout keeps "iMac" at quantity "1" in the cart.
  - `TC-13` (P3, inferred, state) — refreshing checkout keeps the form and order summary; no empty-cart state.
  - `TC-14` (P3, `AC-03`, variant) — "Continue" on the empty cart page lands on `route=common/home`.
  - `TC-15` (P3, `AC-01`, edge) — "Checkout" in a stale tab after the cart was emptied in another tab shows the empty-cart state.
- New open questions: 4 (checkout layout for a signed-in shopper), 5 (whether `AC-02` requires the cart's lines and totals to carry over into checkout).
- Test data: added MacBook (43), Sony VAIO (46), `$500.00` / `$602.00`, `Update`, the `qa.checkout.<random>@example.com` account, `Logout` and the empty-cart `Continue` rows; values not yet seen on the checkout page are marked **needs a live check**. Line "Total" figures are deliberately not asserted (PRAC-106 affects them on the cart page).
- Index, Traceability and the header case count (15: 10 from AC, 5 inferred) updated (superseded by the review fixes below).
- Nothing proposed by the audit was skipped.
- Review fixes (test-case-reviewer, 2026-12-16): Index reordered P1, P2, P3; `TC-09` and `TC-10` retraced from `AC-02` to `inferred (no AC)` (their bodies say Open question 5 decides whether `AC-02` covers them), header now 15 (8 from AC, 7 inferred) and the traceability note lists them; test-data "Used as" lists brought up to date and rows added for `Remove` and the quantities "2" / "3"; the empty-cart "Continue" destination now cites the 2026-12-08 check recorded in `TestCases/PRAC-26-test-cases.md`; `TC-08` and `TC-13` expected results numbered, one outcome per line. No case added, removed or renumbered. Re-review fixes (2026-12-16): the "Cases added" list and the "15: 10 from AC, 5 inferred" line above are marked as superseded; Open question 5 now says the totals apply to `TC-09` only (`TC-10` asserts products and quantities); a test-data row added for `index.php?route=checkout/cart` (`TC-14` step 1); `TC-09` now carries the same shipping-charge note as PRAC-26 `TC-16`. No case added, removed or renumbered.
- The new cases are **not yet automated** (no scenarios in `SpecFlowSeleniumTests/Features/`) and **not yet published to Jira**; they have not been executed on the live site.
