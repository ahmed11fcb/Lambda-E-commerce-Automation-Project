# Test execution — DRAFT-SPECIALS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 15:55 (0.9 min) |
| Result | 3 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| V-01 | - | ✅ Passed | 1/1 | [final](V-01/final.png) |
| V-02 | - | ✅ Passed | 3/3 | [final](V-02/final.png) |
| V-03 | - | ✅ Passed | 1/1 | [final](V-03/final.png) |

## V-01 — Footer Specials link and Continue button

**Verdict:** ✅ Passed · 12.4s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Click Specials in the footer | done | [step 1](V-01/step-01.png) |
| 2 | Click Continue | done | [step 2](V-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) Continue goes to home | `urlContains`  "common/home" | https://ecommerce-playground.lambdatest.io/?route=common/home&language=en-gb | ✅ |

## V-02 — Specials page title, breadcrumb, sort param

**Verdict:** ✅ Passed · 8.0s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open special with sort | done | [step 1](V-02/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) title | `titleContains`  "Special Offers" | Special Offers | ✅ |
| (context) h1 | `textContains` css=h1 "Special Offers" | Special Offers | ✅ |
| (context) empty message | `textContains`  "There are no special offer products to list." | …re SAVE60 Special Offers Special Offers There are no special offer products to list. Continue Information About Us Delivery … | ✅ |

## V-03 — Coupon: empty, made-up, lowercase

**Verdict:** ✅ Passed · 36.3s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Add iMac | done | [step 1](V-03/step-01.png) |
| 2 | Open cart and coupon panel | done | [step 2](V-03/step-02.png) |
| 3 | Apply empty | done | [step 3](V-03/step-03.png) |
| 4 | Apply made-up QA-NOCODE-2026 | done | [step 4](V-03/step-04.png) |
| 5 | Apply lowercase save60 | done | [step 5](V-03/step-05.png) |
| 6 | Click Remove with no coupon applied | done | [step 6](V-03/step-06.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) totals present | `textContains` css=#content "Total" | …00kg) IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL iMac - Model: Product 14 $170.00 $170.0… | ✅ |
