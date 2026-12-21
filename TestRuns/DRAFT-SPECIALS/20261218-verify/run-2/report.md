# Test execution — DRAFT-SPECIALS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 16:00 (1.1 min) |
| Result | 1 ❌ Failed · 2 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| V-04 | - | ❌ Failed | 0/1 | [final](V-04/final.png) |
| V-05 | - | ✅ Passed | 1/1 | [final](V-05/final.png) |
| V-06 | - | ✅ Passed | 2/2 | [final](V-06/final.png) |

## V-04 — Deal tile Add to Cart (iPod Touch)

**Verdict:** ❌ Failed · 29.1s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Scroll to deals | done | [step 1](V-04/step-01.png) |
| 2 | Click Add to Cart on the third deal tile | done | [step 2](V-04/step-02.png) |
| 3 | Open cart | done | [step 3](V-04/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) iPod Touch in cart | `textContains` css=#content "iPod Touch" | Shopping Cart Your shopping cart is empty! Continue | ❌ |

## V-05 — Countdown across reload

**Verdict:** ✅ Passed · 15.2s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Read countdown | done | [step 1](V-05/step-01.png) |
| 2 | Reload and read again | done | [step 2](V-05/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) | `textContains`  "Deals of the Day" | …ets Software Phones Cameras MP3 Players Deals of the Day Grab them before time runs out 00 DAYS … | ✅ |

## V-06 — Coupon: Enter key and markup

**Verdict:** ✅ Passed · 23.3s

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Add iMac and open cart coupon | done | [step 1](V-06/step-01.png) |
| 2 | Type code and press Enter | done | [step 2](V-06/step-02.png) |
| 3 | Markup code | done | [step 3](V-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) total unchanged | `textContains` css=#content "$170.00" | …IT PRICE TOTAL iMac - Model: Product 14 $170.00 $170.00 Sub-Total $140.00 Eco Tax (-2.0… | ✅ |
| (context) still on cart | `urlContains`  "checkout/cart" | https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart | ✅ |
