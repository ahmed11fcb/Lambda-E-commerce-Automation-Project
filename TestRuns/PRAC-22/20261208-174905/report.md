# Test execution — PRAC-22

| | |
|---|---|
| Source | `TestCases/PRAC-22-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:31 (7.9 min) |
| Result | 6 ⚠️ Error · 6 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-76 | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-77 | ✅ Passed | 1/1 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-78 | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-79 | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-80 | ✅ Passed | 20/20 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-81 | ✅ Passed | 4/4 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-82 | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-83 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-84 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-85 | ✅ Passed | 4/4 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | PRAC-86 | ✅ Passed | 3/3 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12 | PRAC-87 | ⚠️ Error | - | [video](TC-12/recording.avi) · [final](TC-12/final.png) |

## TC-01 — Compare page shows the empty-state message when no products have been added

**Verdict:** ⚠️ Error · 22.3s · Step 1 could not be performed: No visible element for css=header a[aria-label='Compare'], header a[title='Compare'], header a[aria-label='Product Compare'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Click the Compare icon in the store header | ⚠️ No visible element for css=header a[aria-label='Compare'], header a[title='Compare'], header a[aria-label='Product Compare'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-01/step-01.png) |

## TC-02 — "Continue" on the empty compare page returns the shopper to the homepage

**Verdict:** ✅ Passed · 25.8s

**Logs:** [console](TC-02/console.log) — 6 errors/warnings · [network](TC-02/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the empty compare page reached in TC-01 | done | [step 1](TC-02/step-01.png) |
| 2 | Click the "Continue" button | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The store homepage opens — the browser lands on `index.php?route=common/home`. | `urlContains`  "route=common/home" | https://ecommerce-playground.lambdatest.io/?route=common/home&language=en-gb | ✅ |

## TC-03 — Adding two products from the product listing page adds both and reports a count of 2

**Verdict:** ⚠️ Error · 49.0s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with an empty comparison list | done | [step 1](TC-03/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-03/step-02.png) |

## TC-04 — Adding a product from its product page adds it and reports a count of 1

**Verdict:** ✅ Passed · 51.1s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "MacBook" product page (product_id=43) with an empty comparison list | done | [step 1](TC-04/step-01.png) |
| 2 | Click the "Compare this Product" button on the product page | done | [step 2](TC-04/step-02.png) |
| 3 | Verification: open the compare page (Expected Result 2) | done | [step 3](TC-04/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 2. The compare page then lists "MacBook" as its only column | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1] "1" | 1 | ✅ |
| 2. The compare page then lists "MacBook" as its only column | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][1] "MacBook" | MacBook | ✅ |

## TC-05 — Compare page shows the compared products side by side with their attribute rows

**Verdict:** ✅ Passed · 28.1s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has added "MacBook" and "MacBook Air" to compare (TC-03) | done | [step 1](TC-05/step-01.png) |
| 2 | Open the compare page | done | [step 2](TC-05/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. "MacBook" and "MacBook Air" are shown as two columns of one table, under the "Product Details" header | `textContains` css=#content table thead "Product Details" | Product Details | ✅ |
| 1. ... two columns of one table ... | `countEquals` css=#content table "1" | 1 | ✅ |
| 1. "MacBook" and "MacBook Air" are shown as two columns | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1] "2" | 2 | ✅ |
| 1. "MacBook" ... column | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][1] "MacBook" | MacBook | ✅ |
| 1. "MacBook Air" ... column | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][2] "MacBook Air" | MacBook Air | ✅ |
| 2. The table carries a row for "Product" | `visible` xpath=//table//tr/td[1][normalize-space()='Product']  | visible | ✅ |
| 2. The table carries a row for "Image" | `visible` xpath=//table//tr/td[1][normalize-space()='Image']  | visible | ✅ |
| 2. The table carries a row for "Price" | `visible` xpath=//table//tr/td[1][normalize-space()='Price']  | visible | ✅ |
| 2. The table carries a row for "Model" | `visible` xpath=//table//tr/td[1][normalize-space()='Model']  | visible | ✅ |
| 2. The table carries a row for "Brand" | `visible` xpath=//table//tr/td[1][normalize-space()='Brand']  | visible | ✅ |
| 2. The table carries a row for "Availability" | `visible` xpath=//table//tr/td[1][normalize-space()='Availability']  | visible | ✅ |
| 2. The table carries a row for "Rating" | `visible` xpath=//table//tr/td[1][normalize-space()='Rating']  | visible | ✅ |
| 2. The table carries a row for "Summary" | `visible` xpath=//table//tr/td[1][normalize-space()='Summary']  | visible | ✅ |
| 2. The table carries a row for "Weight" | `visible` xpath=//table//tr/td[1][normalize-space()='Weight']  | visible | ✅ |
| 2. The table carries a row for "Dimensions (L x W x H)" | `visible` xpath=//table//tr/td[1][normalize-space()='Dimensions (L x W x H)']  | visible | ✅ |
| 3. The "Price" row shows "$602.00" for "MacBook" | `textEquals` xpath=//table//tr[td[1][normalize-space()='Price']]/td[2] "$602.00" | $602.00 | ✅ |
| 3. ... "$1,202.00" for "MacBook Air" | `textEquals` xpath=//table//tr[td[1][normalize-space()='Price']]/td[3] "$1,202.00" | $1,202.00 | ✅ |
| 4. The "Rating" row shows a star strip ... (MacBook) | `countEquals` xpath=//table//tr[td[1][normalize-space()='Rating']]/td[2]//i[contains(@class,'fa-star')] "5" | 5 | ✅ |
| 4. The "Rating" row shows a star strip ... (MacBook Air) | `countEquals` xpath=//table//tr[td[1][normalize-space()='Rating']]/td[3]//i[contains(@class,'fa-star')] "5" | 5 | ✅ |
| 4. ... and "Based on 0 reviews." for each product | `allTextContain` xpath=//table//tr[td[1][normalize-space()='Rating']]/td[position()>1] "Based on 0 reviews." | all 2 contain it | ✅ |

## TC-06 — A single compared product renders the comparison table, not the empty-state message

**Verdict:** ✅ Passed · 51.2s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has added only "MacBook" to compare | done | [step 1](TC-06/step-01.png) |
| 2 | Open the compare page | done | [step 2](TC-06/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The table is rendered with "MacBook" as its only product column and all of its attribute rows | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1] "1" | 1 | ✅ |
| 1. The table is rendered with "MacBook" as its only product column | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][1] "MacBook" | MacBook | ✅ |
| 1. ... and all of its attribute rows | `countEquals` xpath=//table//tr/td[1][normalize-space()='Product' or normalize-space()='Image' or normalize-space()='Price' or normalize-space()='Model' or normalize-space()='Brand' or normalize-space()='Availability' or normalize-space()='Rating' or normalize-space()='Summary' or normalize-space()='Weight' or normalize-space()='Dimensions (L x W x H)'] "10" | 10 | ✅ |
| 2. The message "You have not chosen any products to compare." is not shown | `textNotContains` css=#content "You have not chosen any products to compare." | Product Comparison Product Details Product MacBook Image Price $602.00 Model Product 16 Brand Apple Availability 9837 Rating Based on 0 reviews. Summary Intel Core 2 Duo processor Powered by an Intel Core 2 Duo processor at speeds up to 2.16GHz, t.. Weight 0.00kg Dimensions (L x W x H) 0.00mm x 0.00… | ✅ |

## TC-07 — Products from different categories are compared in the same table as same-category ones

**Verdict:** ⚠️ Error · 34.9s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with an empty comparison list | done | [step 1](TC-07/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile (a laptop) | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-07/step-02.png) |

## TC-08 — Adding the same product twice leaves one column and the count unchanged

**Verdict:** ⚠️ Error · 39.9s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with an empty comparison list | done | [step 1](TC-08/step-01.png) |
| 2 | Click "Compare this Product" on the "MacBook" tile | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-08/step-02.png) |

## TC-09 — Adding a fifth product keeps four columns and drops the first product added

**Verdict:** ⚠️ Error · 35.2s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.…

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on the "Laptops & Notebooks" listing page (path=18) with an empty comparison list | done | [step 1](TC-09/step-01.png) |
| 2 | Click "Compare this Product" on "MacBook", then "MacBook Air", then "MacBook Pro", then "Sony VAIO" | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='MacBook']]//*[@aria-label='Compare this Product' or @title='Compare this Product' or @data-bs-original-title='Compare this Product'] after 10s.; For documentation on this error, please visit: https://www.… | [step 2](TC-09/step-02.png) |

## TC-10 — Removing a product from the comparison table drops its column

**Verdict:** ✅ Passed · 47.5s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has added "MacBook" and "MacBook Air" to compare (TC-03) and is on the compare page | done | [step 1](TC-10/step-01.png) |
| 2 | Click "Remove" in the "MacBook" column | done | [step 2](TC-10/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The compare page reloads ... | `textEquals` css=h1 "Product Comparison" | Product Comparison | ✅ |
| 1. The compare page reloads with "MacBook Air" as its only product column | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1] "1" | 1 | ✅ |
| 1. ... "MacBook Air" as its only product column | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][1] "MacBook Air" | MacBook Air | ✅ |
| 2. "MacBook" is no longer listed | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][normalize-space()='MacBook'] "0" | 0 | ✅ |

## TC-11 — The comparison table survives a refresh of the compare page

**Verdict:** ✅ Passed · 35.1s

**Logs:** [console](TC-11/console.log) — 3 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has added "MacBook" and "MacBook Air" to compare (TC-03) and is on the compare page | done | [step 1](TC-11/step-01.png) |
| 2 | Refresh the browser page | done | [step 2](TC-11/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The table still shows "MacBook" and "MacBook Air" side by side, in the same order. | `countEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1] "2" | 2 | ✅ |
| ... "MacBook" first | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][1] "MacBook" | MacBook | ✅ |
| ... "MacBook Air" second | `textEquals` xpath=//table//tr[td[1][normalize-space()='Product']]/td[position()>1][2] "MacBook Air" | MacBook Air | ✅ |

## TC-12 — The comparison list survives navigating to the homepage and back

**Verdict:** ⚠️ Error · 51.2s · Step 3 could not be performed: No visible element for css=header a[aria-label='Compare'], header a[title='Compare'], header a[aria-label='Product Compare'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-12/console.log) — 6 errors/warnings · [network](TC-12/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has added "MacBook" and "MacBook Air" to compare (TC-03) | done | [step 1](TC-12/step-01.png) |
| 2 | Open the store homepage | done | [step 2](TC-12/step-02.png) |
| 3 | Click the Compare icon in the store header | ⚠️ No visible element for css=header a[aria-label='Compare'], header a[title='Compare'], header a[aria-label='Product Compare'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 3](TC-12/step-03.png) |

## Reviewer notes

Reviewed 2026-12-08. Final counts: **6 Passed · 6 Error · 0 Failed · 0 NotRun**. Every Error below was reproduced in two full runs (18:12 and the final run) and confirmed from the screenshots; none is a locator or timing problem.

### Plan fixes made (test-side, not findings)
- First run: confirmation toasts were awaited inside `#alert`; the theme actually renders them in `#notification-box-top`. Toast locator fixed, whole plan re-run. Product-page adds (TC-04/05/06/10/11) then passed. The first run's TC-05/08/09 WebDriver 60 s timeouts were site slowness under load and did not recur.
- Listing URL uses `&limit=100`: the listing now shows 10 per page (8 pages), so MacBook (id 43) is no longer on page 1 as the Test data table says. Same listing (path=18), just one page.
- Preconditions "has added MacBook and MacBook Air (TC-03)" are set up through the product pages (product_id 43/44). The listing tiles can't do it (see Finding 2).
- TC-03/TC-04 have an extra `Verification: open the compare page` step for the "the compare page then lists ..." Expected Results. Toast Expected Results (count/confirmation) are asserted with `waitFor` inside the step, because checks run only at the end. Evidence: `TC-04/toast.png.png`.

### Findings
1. **No Compare icon in the store header** (TC-01 PRAC-76, TC-12 PRAC-87 → Error at "Click the Compare icon in the store header"). The header holds only Wish List, My Account and Cart icons (`TC-01/final.png`). The case file's Open question 1 records an `aria-label="Compare"` header icon as present on 2026-09-11, so this is a regression. The compare page is still reachable via Mega-nav "AddOns > Compare Products" and via the toast's "Product Compare (N)" button. Draft: `BugReports/PRAC-22/BUG-01-header-compare-icon-missing.md`.
2. **Listing tiles have no "Compare this Product" control** (TC-03 PRAC-78, TC-07 PRAC-82, TC-08 PRAC-83, TC-09 PRAC-84 → Error on the first tile click). Hovering the tile shows no action bar (`TC-03/step-02.png`). The served HTML of the category, search and home listings has no compare, wish-list or cart buttons on any tile. Draft: `BugReports/PRAC-22/BUG-02-listing-tiles-missing-action-buttons.md`. Also blocks PRAC-30 TC-01.
   - Supplementary (not a verdict): an HTTP spot-check of the same session behaviour via `product/compare.add` confirms the duplicate guard (count stays 1) and the 4-product cap (5th add keeps 4, drops the first). So TC-08/TC-09's underlying behaviour works. Only the listing trigger is missing.

### Visual / judged results
- TC-04: `toast.png.png` shows "Product Compare (1)" header and "Success: You have added MacBook to your product comparison!". Matches ER1.
- TC-05: table, rows, prices and ratings all asserted (20/20). The screenshot matches.

### Open questions
- TC-03/TC-04/TC-08/TC-09 assert the count on the toast per Open question 1. The header has no count, and now no Compare icon at all.
- The extra attribute-group rows (Memory, Processor) appear for MacBook as Open question 2 describes. They were not asserted.
