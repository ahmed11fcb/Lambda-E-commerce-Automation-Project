# Test execution 2026-12-08 — results and draft bug reports

Site: https://ecommerce-playground.lambdatest.io/ · Chrome 158 headless, viewport 1348×748 · run folders `TestRuns/<KEY>/20261208-174905/` (each `report.md` ends with `## Reviewer notes`).

## Execution

| Story | Cases | Passed | Failed | Error | Main cause of non-passes |
|---|---|---|---|---|---|
| PRAC-1 Keyword search | 15 | 9 | 3 | 3 | PRAC-94/95/96 (already filed); `TC-04`, `TC-05` are open questions |
| PRAC-2 Faceted filtering | 11 | 0 | 0 | 11 | Filter sidebar gone → PRAC-97 |
| PRAC-3 Product options | 11 | 1 | 2 | 8 | Option labels/prices changed → PRAC-98/02/04/05 |
| PRAC-4 Product reviews | 13 | 6 | 9 | 1 | Error wording changed (open question 3); PRAC-102 |
| PRAC-21 Sort & paginate | 10 | 7 | 1 | 2 | Page size 10, no "15" → PRAC-103 |
| PRAC-22 Compare | 12 | 6 | 0 | 6 | Compare icon / tile buttons gone → PRAC-104/02 |
| PRAC-26 Cart update/remove | 12 | 5 | 7 | 0 | PRAC-106/02 |
| PRAC-27 Cart → checkout | 7 | 6 | 0 | 1 | `TC-07` is open question 3 |
| PRAC-28 Registration | 16 | 0 | 1 | 15 | Telephone / Password Confirm fields gone → PRAC-108/02 |
| PRAC-29 Login & password | 9 | 9 | 0 | 0 | — (PRAC-110 seen in a passing case) |
| PRAC-30 Wishlist | 13 | 5 | 7 | 1 | PRAC-111/02; header count is open question 4 |
| **Total** | **129** | **54** | **30** | **48** | |

PRAC-4 counts use the final verdicts after re-runs (`TC-10` and `TC-12` were split into sub-runs, so the PRAC-4 row adds up to 16 results).

## Bug reports — logged in Jira 2026-12-09 (PRAC-97 … PRAC-112)

| # | File | Title | Sev / Pri | Related |
|---|---|---|---|---|
| 1 | [PRAC-111](https://your-domain.atlassian.net/browse/PRAC-111) · [report](PRAC-30/BUG-01-header-wishlist-link-logs-shopper-out.md) | Header: "Wish List" icon logs a signed-in shopper out with "Invalid token session" | High / P1 | PRAC-30 `TC-03`, `TC-08` |
| 2 | [PRAC-112](https://your-domain.atlassian.net/browse/PRAC-112) · [report](PRAC-30/BUG-02-wishlist-remove-logs-out-and-breaks-list.md) | Wishlist: removing an item logs the shopper out and renders the login page inside the list | High / P2 | PRAC-30 `TC-13` |
| 3 | [PRAC-97](https://your-domain.atlassian.net/browse/PRAC-97) · [report](PRAC-2/BUG-01-filter-sidebar-missing.md) | Category listing: product filter sidebar (Price, Availability, Manufacturer) is missing | High / P2 | PRAC-31 … PRAC-41 |
| 4 | [PRAC-99](https://your-domain.atlassian.net/browse/PRAC-99) · [report](PRAC-3/BUG-02-option-label-surcharge-mismatch.md) | Product options: Size labels show surcharges $2.00 higher than the cart charges | High / P2 | PRAC-42, 44, 47–52 |
| 5 | [PRAC-108](https://your-domain.atlassian.net/browse/PRAC-108) · [report](PRAC-28/BUG-01-register-form-missing-telephone-field.md) | Account registration: Register Account form has no Telephone field | High / P2 ⚠ | PRAC-28 |
| 6 | [PRAC-109](https://your-domain.atlassian.net/browse/PRAC-109) · [report](PRAC-28/BUG-02-register-form-missing-password-confirm-field.md) | Account registration: Register Account form has no Password Confirm field | Medium / P2 ⚠ | PRAC-28 `TC-03`, `TC-08` |
| 7 | [PRAC-106](https://your-domain.atlassian.net/browse/PRAC-106) · [report](PRAC-26/BUG-01-line-total-undercounts-eco-tax.md) | Shopping Cart: line "Total" for quantity > 1 is lower than unit price × quantity | Medium / P2 | PRAC-88, 92, 93; PRAC-51 |
| 8 | [PRAC-107](https://your-domain.atlassian.net/browse/PRAC-107) · [report](PRAC-26/BUG-02-header-cart-count-always-zero.md) | Header cart: cart icon always shows "0", no "N item(s) - $total" summary | Medium / P2 | PRAC-90 |
| 9 | [PRAC-105](https://your-domain.atlassian.net/browse/PRAC-105) · [report](PRAC-22/BUG-02-listing-tiles-missing-action-buttons.md) | Product listing: tiles have no "Compare this Product" / "Add to Wish List" buttons | Medium / P2 | PRAC-78, 82–84; PRAC-30 `TC-01`, `TC-14` |
| 10 | [PRAC-98](https://your-domain.atlassian.net/browse/PRAC-98) · [report](PRAC-3/BUG-01-price-not-updated-on-option-change.md) | Product options: main price does not change when a Size option is selected | Medium / P2 | PRAC-44, 48–50 |
| 11 | [PRAC-102](https://your-domain.atlassian.net/browse/PRAC-102) · [report](PRAC-4/BUG-01-no-rating-no-validation-message.md) | Product reviews: submitting without a star rating shows no validation message | Medium / P2 | PRAC-55, PRAC-65 |
| 12 | [PRAC-104](https://your-domain.atlassian.net/browse/PRAC-104) · [report](PRAC-22/BUG-01-header-compare-icon-missing.md) | Header: Compare icon linking to the comparison page is missing | Medium / P3 | PRAC-76, PRAC-87 |
| 13 | [PRAC-100](https://your-domain.atlassian.net/browse/PRAC-100) · [report](PRAC-3/BUG-04-out-of-stock-no-badge-add-to-cart-enabled.md) | Product page: out-of-stock product has no badge; Add to Cart neither disabled nor flagged | Medium / P3 | PRAC-45 (PRAC-46) |
| 14 | [PRAC-103](https://your-domain.atlassian.net/browse/PRAC-103) · [report](PRAC-21/BUG-01-show-default-10-no-15-option.md) | Category listing: "Show" dropdown defaults to 10 and offers no "15" | Medium / P3 ⚠ | PRAC-67, 68, 73 |
| 15 | [PRAC-110](https://your-domain.atlassian.net/browse/PRAC-110) · [report](PRAC-29/BUG-01-forgotten-password-success-shows-text-success.md) | Forgotten Password: confirmation shows the raw language key "text_success" | Low / P3 | PRAC-29 `TC-03` |
| 16 | [PRAC-101](https://your-domain.atlassian.net/browse/PRAC-101) · [report](PRAC-3/BUG-05-quantity-accepts-letters.md) | Product page: quantity field accepts "abc" | Low / P4 | PRAC-52 |

⚠ = the site changed after the cases were verified (2026-09-11); the AC still requires the old behaviour. Product must decide whether this is a regression (file the bug) or the AC is out of date (update the story/cases instead).

Merged duplicate (not filed): [PRAC-3/BUG-03](PRAC-3/BUG-03-cart-line-total-wrong.md) → PRAC-106.

Already in Jira: PRAC-94, PRAC-95, PRAC-96 — see [PRAC-1/README.md](PRAC-1/README.md).

## Not filed — open questions for the team

- PRAC-1 `TC-04` (empty search), `TC-05` (subcategory option disabled under All Categories)
- PRAC-4 `TC-02/07/08/12` (field-level errors instead of a "Warning:" alert), `TC-09` (no "0" clear-rating control), `TC-11` (Name kept after submit)
- PRAC-26 `TC-05` (Update applies per row), `TC-07/08` (qty 0 / "abc" silently removes the line)
- PRAC-27 `TC-07` (empty cart has no Checkout control); "Continue Shopping" vs "Continue"
- PRAC-28 newsletter is a "Subscribe" toggle, not Yes/No radios; button is "Continue", not "Register"
- PRAC-29 reset page reveals whether an e-mail is registered; no field-level login validation
- PRAC-30 `TC-06`, `TC-14`–`TC-16` no wishlist count in the header (open question 4; case ids per the 2026-12-14 revision of `TestCases/PRAC-30-test-cases.md`). The earlier `TC-09` "guest gets no log in prompt" note is superseded: the 2026-12-14 SpecFlow run showed "You must login or create an account to save iMac to your wish list!"
- Other observations: cart page console error `$(...).observe is not a function` — possibly related to PRAC-107 (it is thrown at the call that appears to trigger the header-cart refresh); not confirmed. Brand logos htc/nikon/hp 404 on every page — unrelated.

## Test-side follow-ups

The site moved to a new theme (OpenCart 4 style). Many `SpecFlowSeleniumTests` locators and several case files describe the old UI (listing `.product-layout`, `.button-cart`, `#alert` → `#notification-box-top`, login `input[type=submit]` → `<button>`, category h1 "Laptops"). Account pages need `customer_token` in the URL.
