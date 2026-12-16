# Test execution — PRAC-22

| | |
|---|---|
| Source | `TestCases/PRAC-22-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:57 (7.6 min) |
| Result | 1 ✅ Passed · 4 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-02 | PRAC-77 | ✅ Passed | 1/1 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-78 | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-07 | PRAC-82 | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-83 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-84 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |

## TC-02 — "Continue" on the empty compare page returns the shopper to the homepage

**Verdict:** ✅ Passed · 15.7s

**Logs:** [console](TC-02/console.log) — 6 errors/warnings · [network](TC-02/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the empty compare page reached in TC-01 | done | [step 1](TC-02/step-01.png) |
| 2 | Click the "Continue" button | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The store homepage opens — the browser lands on `?route=common/home&language=en-gb`. | `urlContains`  "?route=common/home&language=en-gb" | https://ecommerce-playground.lambdatest.io/?route=common/home&language=en-gb | ✅ |

## TC-03 — Adding two products from the product listing page adds both and reports a count of 2

**Verdict:** ⚠️ Error · 34.7s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list | done | [step 1](TC-03/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-03/step-02.png) |

## TC-07 — Products from different categories are compared in the same table as same-category ones

**Verdict:** ⚠️ Error · 55.4s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list | done | [step 1](TC-07/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile (a laptop) | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-07/step-02.png) |

## TC-08 — Adding the same product twice leaves one column and the count unchanged

**Verdict:** ⚠️ Error · 47.7s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list | done | [step 1](TC-08/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-08/step-02.png) |

## TC-09 — Adding a fifth product keeps four columns and drops the first product added

**Verdict:** ⚠️ Error · 70.7s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with "Show" set to "100", so all 75 products are on one page, and an empty comparison list | done | [step 1](TC-09/step-01.png) |
| 2 | Click "Compare this Product" on "MacBook", then "MacBook Air", then "MacBook Pro", then "Sony VAIO" | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-09/step-02.png) |
