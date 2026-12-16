# PRAC-27 — Proceed from Cart to Checkout

| | |
|---|---|
| Story | [PRAC-27](https://your-domain.atlassian.net/browse/PRAC-27) — Proceed from Cart to Checkout |
| Status | To Do |
| Priority | High |
| Feature | Checkout |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 7 (4 from AC, 3 inferred) |

> As a shopper, I want to move from my cart into the checkout flow, So that I can
> complete my purchase.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `iMac` — **product_id=41** | the product added to make the cart non-empty (`TC-02`, `TC-03`, `TC-04`, `TC-05`, `TC-06`) | used in the 2026-12-08 run (`TC-04` lists it at quantity 1); price not recorded |
| `index.php?route=checkout/checkout` | checkout page — direct-navigation target in `TC-01` and `TC-05`; `TC-02` and `TC-06` assert the URL contains `route=checkout/checkout` | yes — confirmed reachable; shows the empty-cart state when the cart is empty and the checkout form otherwise (lands on `?route=checkout/checkout&language=en-gb`, 2026-12-08) |
| `Your shopping cart is empty!` | exact empty-cart message asserted in `TC-01`, `TC-05`, `TC-07` | yes — confirmed on the live store |
| `Checkout` | button label on the cart page (`AC-02`, `TC-02`, `TC-06`, `TC-07`) | yes — confirmed present when the cart has items; not shown on the empty-cart page (2026-12-09, see Open question 3) |
| `Continue Shopping` | button label on the cart page when the cart has items (`AC-03` says "Continue"; `TC-03`, `TC-04`) | yes — confirmed 2026-12-09, returns to the homepage (an empty cart shows "Continue" instead) |
| `route=common/home` | part of the homepage URL asserted in `TC-03` | yes — "Continue Shopping" lands on `?route=common/home&language=en-gb` (2026-12-08 and 2026-12-09) |
| `First Name` | checkout-form field whose presence shows the checkout form opened (`TC-02`) | yes — visible after "Checkout" (2026-12-08) |
| `Register Account` / `Guest Checkout` | the two radios on the checkout page; "Register Account" is selected by default (`TC-06`) | yes — seen 2026-12-08/09 (Open question 1); the earlier "exact label unknown" is resolved by that observation |

## Index

| ID | Summary | Priority |
|---|---|---|
| TC-01 | Opening the checkout page directly with an empty cart shows the empty-cart state | P1 |
| TC-02 | Clicking "Checkout" from the cart page with items in the cart opens the checkout flow | P1 |
| TC-03 | Clicking "Continue Shopping" from the cart page returns the shopper to the homepage | P1 |
| TC-04 | Preserve the cart contents after clicking "Continue Shopping" from the cart page | P2 |
| TC-05 | Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state | P2 |
| TC-06 | Offer a guest option at checkout without forcing account registration or login | P2 |
| TC-07 | Clicking "Checkout" on the cart page while the cart is empty does not proceed to checkout steps | P3 — **Blocked — Open question 3** |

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
```

Every acceptance criterion is covered by at least one P1 case. `TC-05`, `TC-06` and `TC-07` have no
AC behind them — raise them with the team, since they may be gaps in the acceptance criteria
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
