# Bug Report

**Bug ID:** Draft BUG-02

**Title:** Home page deals: cart charges the regular price, not the sale price shown on "Deals of the Day" and "Featured" tiles

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-18

**Severity:** High (shoppers are charged more than the advertised sale price on every discounted tile; no workaround gets the advertised price)

**Priority:** P2 (follows severity; the tiles are on the home page)

**Related:** No PRAC story covers specials or deals yet. The draft "Specials & Promotions" Epic (stories "Deals of the Day with a countdown" and "Sale badges show the real saving") would own it. Supporting evidence: the Special Offers page lists no special-price products (`BUG-02-special-offers-empty.png`). Related to PRAC-99, another price that is shown but not charged.

## Environment

- **OS & Version:** Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production: https://ecommerce-playground.lambdatest.io/

## Description

The 8 sale-badged tiles on the home page each show a red sale price that the store never charges: the product page and the cart charge the regular price with tax. In every case the red price is the product's price excluding tax, so the advertised discount is the tax, not a reduction.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/ in a fresh session.
2. Scroll to "Deals of the Day".
3. Observe the "HTC Touch HD" tile: badge "-20%", "$150.00" struck through, "$120.00" in red.
4. Click "HTC Touch HD".
5. Observe the price on the product page.
6. Click "Add to Cart".
7. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart.
8. Observe the Unit Price, the Total column and the "Total" row.

## Expected Result

- The product page shows the same $120.00 price as the tile, and the cart charges $120.00. This follows the tile's own claim: a "-20%" badge and a struck-through price.
- No PRAC AC covers deals yet, so this expectation comes from the tile.

## Actual Result

- Product page (step 5): **$146.00**, "Ex Tax: $120.00". No struck-through price or special price.
- Cart (step 8): Unit Price **$146.00**, Total **$146.00**; rows Sub-Total $120.00, Eco Tax (-2.00) $2.00, VAT (20%) $24.00, **Total $146.00**.
- So $120.00 is the price before tax. The shopper pays $146.00, $26.00 more than advertised.
- The same pattern holds for all 8 sale tiles. Tile prices are from `BUG-02-deal-tiles.png` and `BUG-02-featured-tiles.png`. Each product-page price was captured in the browser run in the screenshot named in the last column:

  | Section | Product (id) | Tile: struck-through → sale | Product page price | Ex Tax | Product-page evidence |
  |---|---|---|---|---|---|
  | Deals of the Day | HTC Touch HD (28) | $150.00 → $120.00 (−20%) | $146.00 | $120.00 | `BUG-02-htc-product-page-146.png` |
  | Deals of the Day | Canon EOS 5D (30) | $140.00 → $110.00 (−22%) | $134.00 | $110.00 | `BUG-02-product-30-page.png` |
  | Deals of the Day | iPod Touch (32) | $200.00 → $160.00 (−20%) | $194.00 | $160.00 | `BUG-02-product-32-page.png` |
  | Deals of the Day | iPhone (40) | $130.00 → $101.00 (−23%) | $123.20 | $101.00 | `BUG-02-product-40-page.png` |
  | Featured | iPod Shuffle (34) | $180.00 → $150.00 (−17%) | $182.00 | $150.00 | `BUG-02-product-34-page.png` |
  | Featured | iPod Nano (36) | $130.00 → $100.00 (−23%) | $122.00 | $100.00 | `BUG-02-product-36-page.png` |
  | Featured | iMac (41) | $170.00 → $140.00 (−18%) | $170.00 | $140.00 | `BUG-02-imac-product-page-170.png` |
  | Featured | Nikon D300 (31) | $110.00 → $80.00 (−27%) | $98.00 | $80.00 | `BUG-02-product-31-page.png` |

- The Special Offers page (header "Special") reads "There are no special offer products to list.", which agrees that no special price exists.
- Not part of this bug:
  - The struck-through "original" prices also differ from the product-page prices, except for iMac. For example, iPod Shuffle shows $180.00 struck through but is sold at $182.00.
  - The deals countdown runs (for example 00 : 22 : 59 : 55 counting down).

## Attachments & Logs

- **Screenshots / Screen Recording:**
  - From case `BUG-02`:
    - `BUG-02-deal-tiles.png` (step 3: the four "Deals of the Day" tiles)
    - `BUG-02-htc-product-page-146.png` (step 5)
    - `BUG-02-htc-cart-total-146.png` (step 8)
    - `BUG-02-recording.avi` (steps 1–8)
  - From case `BUG-02b`: `BUG-02-featured-tiles.png` and `BUG-02-imac-product-page-170.png`.
  - From case `BUG-02c`: `BUG-02-special-offers-empty.png`.
  - From case `prices/BUG-02d`:
    - `BUG-02-product-30-page.png`, `-31-`, `-32-`, `-34-`, `-36-` and `-40-page.png`
    - `BUG-02-product-pages-recording.avi`
  - Local: `TestRuns/NO-STORY/20261218-bug-repro/`.
- **Console / Network Logs:** `BUG-02-console.log`, `BUG-02-network.log` (from case `BUG-02`). None relevant. Unrelated:
  - 3 × HTTP 404 for brand logos (`htc.png`, `hp.png`, `nikon.png`) on every page;
  - `TypeError: $(...).observe is not a function` on the cart page (possibly related to PRAC-107, not confirmed).
