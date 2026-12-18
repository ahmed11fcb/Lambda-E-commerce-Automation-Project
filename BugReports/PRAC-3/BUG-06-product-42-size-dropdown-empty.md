# Bug Report

**Bug ID:** Draft BUG-06

**Title:** Product page: Apple Cinema 30" (product_id=42) has a required "Size" dropdown with no selectable value, so it can never be added to the cart

**Reporter:** TBD (set from Jira on creation)

**Date:** 2026-12-17

**Severity:** High (core flow blocked for this product; another product with the same name can be bought)

**Priority:** P2 (follows severity)

**Related:** Story PRAC-3 · `TC-19` (not yet published) · `AC-01` · "Defects to raise separately" item 1 in `TestCases/PRAC-3-test-cases.md` · see also PRAC-98, PRAC-99 (same product name, product_id=89)

## Environment

- **OS & Version:** Microsoft Windows 11 Pro 10.0.26300
- **Browser / App Version:** Chrome 159.0.8154.59 (headed)
- **Device / Screen Resolution:** Desktop, 1920x1200 display at 125% scaling (viewport 1536x770)
- **Environment:** Production — https://ecommerce-playground.lambdatest.io/ (public demo store)

## Description

The `Apple Cinema 30"` product at product_id=42 (the product `AC-01` names) has a required "Size" option whose dropdown contains only the "--- Please Select ---" placeholder. Because there is no value to choose, every "Add to Cart" is rejected with "Size required!", so no shopper can buy this product.

## Steps to Reproduce

1. Open https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=42 (`Apple Cinema 30"`, $122.00).
2. Under "Available Options", open the required "Size" dropdown and read its entries.
3. Leave the quantity at its default "2" and click "ADD TO CART".
4. Observe the message under the "Size" dropdown.
5. Open https://ecommerce-playground.lambdatest.io/index.php?route=checkout/cart.
6. Observe the cart contents.

## Expected Result

- Besides the "--- Please Select ---" placeholder, the "Size" dropdown offers at least one value the customer can select (`TC-19`, `AC-01`), so the product can be configured and added to the cart.

## Actual Result

- The shopper opens the "Size" dropdown and sees only "--- Please Select ---"; there is nothing to choose.
- Technical: the dropdown `#input-option-231` has exactly one `<option>` (the placeholder). "Size" is the only option on the page; nothing else blocks the add.
- Clicking "ADD TO CART" shows "Size required!" beneath the dropdown (red border on the field); no success notification appears.
- The cart then reads "Your shopping cart is empty!".
- Reproduced 2026-12-17 in a headed run and in the 2026-12-17 SpecFlow run (scenario "The story's own Apple Cinema 30 product offers a selectable size": "the "Size" dropdown offers nothing besides its placeholder"). First seen 2026-09-11 and recorded in the test-case file, but never filed until now.
- Workaround: a different product with the same name, product_id=89, has a populated "Size" list and can be bought (with its own defects PRAC-98, PRAC-99). The test-case file notes the same empty-option problem on several `sdf`-named products (product_id 30, 51, 70, 95); not re-checked on 2026-12-17.

## Attachments & Logs

- **Screenshots / Screen Recording:** `BUG-06-size-dropdown-placeholder-only.png` (dropdown showing only the placeholder), `BUG-06-size-required-error.png` ("Size required!" after Add to Cart), `BUG-06-cart-empty-after-add.png` (cart empty), `BUG-06-recording.avi` — local: `TestRuns/PRAC-3/20261217-bug-repro/` (runner cases `BUG-06`, `BUG-06b`, `BUG-06c`; see `report.md`)
- **Console / Network Logs:** `BUG-06-console.log`, `BUG-06-network.log` — none relevant. The only entries are the three brand-logo 404s (`image/catalog/demo/manufacturer/htc.png`, `hp.png`, `nikon.png`) seen on every page, which are unrelated.
