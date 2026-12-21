# Test execution — NO-STORY

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 15:32 (1.6 min) |
| Result | 1 ✅ Passed · 4 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-01 | - | ✅ Passed | 1/1 | [video](BUG-01/recording.avi) · [final](BUG-01/final.png) |
| BUG-01b | - | ❌ Failed | 1/3 | [video](BUG-01b/recording.avi) · [final](BUG-01b/final.png) |
| BUG-02 | - | ❌ Failed | 1/3 | [video](BUG-02/recording.avi) · [final](BUG-02/final.png) |
| BUG-02b | - | ❌ Failed | 1/2 | [video](BUG-02b/recording.avi) · [final](BUG-02b/final.png) |
| BUG-02c | - | ❌ Failed | 0/1 | [video](BUG-02c/recording.avi) · [final](BUG-02c/final.png) |

## BUG-01 — Header: Blog link opens an empty About Us page

**Verdict:** ✅ Passed · 21.1s

**Logs:** [console](BUG-01/console.log) — 4 errors/warnings · [network](BUG-01/network.log) — 4 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the home page | done | [step 1](BUG-01/step-01.png) |
| 2 | Click "Blog" in the header navigation | done | [step 2](BUG-01/step-02.png) |
| 3 | Open the theme's blog route directly: index.php?route=extension/maza/blog/home | done | [step 3](BUG-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) The theme's blog route shows "The page you requested cannot be found!" | `titleContains`  "not be found" | The page you requested cannot be found! | ✅ |

## BUG-01b — Header: Blog link destination

**Verdict:** ❌ Failed · 23.4s

**Logs:** [console](BUG-01b/console.log) — 3 errors/warnings · [network](BUG-01b/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Click "Blog" in the header navigation | done | [step 1](BUG-01b/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A blog page opens (page title contains "Blog") | `titleContains`  "Blog" | About Us | ❌ |
| (context) The link points to information page 4 | `urlContains`  "information_id=4" | https://ecommerce-playground.lambdatest.io/index.php?route=information/information&information_id=4 | ✅ |
| 2. The page shows content (a heading, posts or text) | `countAtLeast` css=main h1, main h2, main p, main article, #content h1, #content p "1" | 0 | ❌ |

## BUG-02 — Deals of the Day: HTC Touch HD charged $146.00, not the $120.00 deal price

**Verdict:** ❌ Failed · 26.1s

**Logs:** [console](BUG-02/console.log) — 4 errors/warnings · [network](BUG-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Scroll to "Deals of the Day" on the home page | done | [step 1](BUG-02/step-01.png) |
| 2 | Click the "HTC Touch HD" deal tile | done | [step 2](BUG-02/step-02.png) |
| 3 | Click "Add to Cart" | done | [step 3](BUG-02/step-03.png) |
| 4 | Open the cart (index.php?route=checkout/cart) | done | [step 4](BUG-02/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) HTC Touch HD is in the cart | `textContains` css=#content "HTC Touch HD" | …IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL HTC Touch HD - Model: Product 1 - Reward Points: 400… | ✅ |
| 1. The cart total charges the $120.00 deal price shown on the tile | `textContains` xpath=(//*[normalize-space()='Total']/ancestor::tr[1])[last()] "$120.00" | Total $146.00 | ❌ |
| 2. The regular price $146.00 is not charged | `textNotContains` css=#content "$146.00" | Shopping Cart (0.15kg) IMAGE PRODUCT QUANTITY UNIT PRICE TOTAL HTC Touch HD - Model: Product 1 - Reward Points: 400 $146.00 $146.00 Sub-Total $120.00 Eco Tax (-2.00) $2.00 VAT (20%) $24.00 Total $146.00 What would you like to do next? Choose if you have a discount code or reward points you want to u… | ❌ |

## BUG-02b — Featured: iMac tile $170.00 -> $140.00 vs product page

**Verdict:** ❌ Failed · 16.2s

**Logs:** [console](BUG-02b/console.log) — 3 errors/warnings · [network](BUG-02b/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Scroll to the iMac tile in "Featured" | done | [step 1](BUG-02b/step-01.png) |
| 2 | Open the iMac product page | done | [step 2](BUG-02b/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) The iMac's price excluding tax is $140.00 | `textContains` css=#content "Ex Tax: $140.00" | …tock 0 reviews / Write a review $170.00 Ex Tax: $140.00 Qty ADD TO CART DESCRIPTION REVIEWS (0)… | ✅ |
| 1. The product page sells the iMac at the $140.00 sale price, not $170.00 | `textNotContains` css=#content h1 ~ *, #content "$170.00" | iMac Brand: Apple Product Code: Product 14 Availability: In Stock 0 reviews / Write a review $170.00 Ex Tax: $140.00 Qty ADD TO CART DESCRIPTION REVIEWS (0) Just when you thought iMac had everything, now there´s even more. More powerful Intel Core 2 Duo processors. And more memory standard. Combine … | ❌ |

## BUG-02c — Special Offers page lists no products

**Verdict:** ❌ Failed · 10.7s

**Logs:** [console](BUG-02c/console.log) — 3 errors/warnings · [network](BUG-02c/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Click "Special" in the header navigation | done | [step 1](BUG-02c/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The discounted products from the home page are listed as special offers | `textNotContains` css=#content "There are no special offer products to list" | Special Offers There are no special offer products to list. Continue | ❌ |
