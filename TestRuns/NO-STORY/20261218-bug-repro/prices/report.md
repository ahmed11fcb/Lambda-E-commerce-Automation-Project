# Test execution — NO-STORY

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 15:36 (0.4 min) |
| Result | 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-02d | - | ✅ Passed | 2/2 | [video](BUG-02d/recording.avi) · [final](BUG-02d/final.png) |

## BUG-02d — Product-page prices of the other 6 sale-tile products

**Verdict:** ✅ Passed · 21.5s

**Logs:** [console](BUG-02d/console.log) — 3 errors/warnings · [network](BUG-02d/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open Canon EOS 5D (product_id=30) | done | [step 1](BUG-02d/step-01.png) |
| 2 | Open iPod Touch (product_id=32) | done | [step 2](BUG-02d/step-02.png) |
| 3 | Open iPhone (product_id=40) | done | [step 3](BUG-02d/step-03.png) |
| 4 | Open iPod Shuffle (product_id=34) | done | [step 4](BUG-02d/step-04.png) |
| 5 | Open iPod Nano (product_id=36) | done | [step 5](BUG-02d/step-05.png) |
| 6 | Open Nikon D300 (product_id=31) | done | [step 6](BUG-02d/step-06.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) Nikon D300 (last page opened) shows Ex Tax: $80.00 | `textContains` css=#content "Ex Tax: $80.00" | …Stock 0 reviews / Write a review $98.00 Ex Tax: $80.00 Qty ADD TO CART DESCRIPTION REVIEWS (0)… | ✅ |
| (context) Nikon D300 shows $98.00 | `textContains` css=#content "$98.00" | …ty: In Stock 0 reviews / Write a review $98.00 Ex Tax: $80.00 Qty ADD TO CART DESCRIPT… | ✅ |
