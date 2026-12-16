# Test execution — PRAC-21

| | |
|---|---|
| Source | `TestCases/PRAC-21-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:33 (6.0 min) |
| Result | 7 ✅ Passed · 2 ⚠️ Error · 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-66 | ✅ Passed | 2/2 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-67 | ⚠️ Error | - | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-68 | ❌ Failed | 1/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-69 | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-70 | ✅ Passed | 1/1 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-71 | ✅ Passed | 1/1 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-72 | ✅ Passed | 2/2 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-73 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-74 | ✅ Passed | 2/2 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-75 | ✅ Passed | 2/2 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |

## TC-01 — Sorting by "Price (Low > High)" reorders the grid from the lowest price upward

**Verdict:** ✅ Passed · 23.4s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page, which holds 75 products across more than one page | done | [step 1](TC-01/step-01.png) |
| 2 | Open the "Sort By:" dropdown | done | [step 2](TC-01/step-02.png) |
| 3 | Select "Price (Low > High)" | done | [step 3](TC-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The listing reloads with "Price (Low > High)" still selected in the "Sort By:" dropdown | `textEquals` css=#input-sort option:checked "Price (Low > High)" | Price (Low > High) | ✅ |
| 1. The listing reloads (context: sort applied in URL) | `urlContains`  "sort=p.price&order=ASC" | https://ecommerce-playground.lambdatest.io/?route=product/category&language=en-gb&sort=p.price&order=ASC&path=18 | ✅ |

## TC-02 — Changing "Show" from 15 to 50 reloads the grid and updates the pagination control

**Verdict:** ⚠️ Error · 40.3s · Step 1 could not be performed: Cannot locate element with text: 15; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page with "Show:" set to its default value of "15" | ⚠️ Cannot locate element with text: 15; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-02/step-01.png) |

## TC-03 — Clicking a later page number loads that page and updates the page indicator

**Verdict:** ❌ Failed · 18.1s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is on page 1 of the paginated "Laptops & Notebooks" listing (5 pages at the default page size) | done | [step 1](TC-03/step-01.png) |
| 2 | Click page number "3" in the pagination control | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The pagination control marks "3" as the current page | `textEquals` css=ul.pagination li.active "3" | 3 | ✅ |
| 2. The result summary reads "Showing 31 to 45 of 75 (5 Pages)" | `textEquals` xpath=//*[contains(text(),'Showing')] "Showing 31 to 45 of 75 (5 Pages)" | Showing 21 to 30 of 75 (8 Pages) | ❌ |

## TC-04 — A selected sort order is preserved when navigating to a later page

**Verdict:** ✅ Passed · 39.2s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has selected "Price (Low > High)" in the "Sort By:" dropdown on the "Laptops & Notebooks" listing | done | [step 1](TC-04/step-01.png) |
| 2 | Note the highest price shown on page 1 | done | [step 2](TC-04/step-02.png) |
| 3 | Click page number "2" in the pagination control | done | [step 3](TC-04/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "Sort By:" dropdown still shows "Price (Low > High)" on page 2 | `textEquals` css=#input-sort option:checked "Price (Low > High)" | Price (Low > High) | ✅ |
| (context) page 2 is loaded | `urlContains`  "page=2" | https://ecommerce-playground.lambdatest.io/?route=product/category&language=en-gb&path=18&sort=p.price&order=ASC&page=2 | ✅ |

## TC-05 — Sorting by "Price (High > Low)" reorders the grid from the highest price downward

**Verdict:** ✅ Passed · 29.8s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page | done | [step 1](TC-05/step-01.png) |
| 2 | Open the "Sort By:" dropdown | done | [step 2](TC-05/step-02.png) |
| 3 | Select "Price (High > Low)" | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The listing reloads with "Price (High > Low)" still selected in the "Sort By:" dropdown | `textEquals` css=#input-sort option:checked "Price (High > Low)" | Price (High > Low) | ✅ |

## TC-06 — Sorting by "Name (A - Z)" orders the grid alphabetically by product name

**Verdict:** ✅ Passed · 37.8s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page | done | [step 1](TC-06/step-01.png) |
| 2 | Open the "Sort By:" dropdown | done | [step 2](TC-06/step-02.png) |
| 3 | Select "Name (A - Z)" | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The listing reloads with "Name (A - Z)" still selected in the "Sort By:" dropdown | `textEquals` css=#input-sort option:checked "Name (A - Z)" | Name (A - Z) | ✅ |

## TC-07 — The last page of a listing shows only the remaining partial set of products

**Verdict:** ✅ Passed · 42.3s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page (75 products) with "Show:" set to "50", so the listing spans 2 pages | done | [step 1](TC-07/step-01.png) |
| 2 | Click the last page number in the pagination control | done | [step 2](TC-07/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The last page shows 25 product tiles, not a full 50 | `countEquals` css=.product-thumb "25" | 25 | ✅ |
| 2. The result summary reads "Showing 51 to 75 of 75 (2 Pages)" | `textEquals` xpath=//*[contains(text(),'Showing')] "Showing 51 to 75 of 75 (2 Pages)" | Showing 51 to 75 of 75 (2 Pages) | ✅ |

## TC-08 — A page size large enough to hold the whole listing removes the pagination links

**Verdict:** ⚠️ Error · 29.8s · Step 1 could not be performed: Cannot locate element with text: 15; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is viewing the "Laptops & Notebooks" category page (75 products) with "Show:" at its default value of "15" and a 5-page pagination control visible | ⚠️ Cannot locate element with text: 15; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-08/step-01.png) |

## TC-09 — Refreshing the page after changing sort order and page size preserves both selections

**Verdict:** ✅ Passed · 58.5s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has set "Sort By:" to "Price (Low > High)" and "Show:" to "50" on the "Laptops & Notebooks" listing | done | [step 1](TC-09/step-01.png) |
| 2 | Refresh the browser page | done | [step 2](TC-09/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "Sort By:" dropdown still shows "Price (Low > High)" | `textEquals` css=#input-sort option:checked "Price (Low > High)" | Price (Low > High) | ✅ |
| 2. The "Show:" dropdown still shows "50" | `textEquals` css=#input-limit option:checked "50" | 50 | ✅ |

## TC-10 — A selected "Show" value is preserved when navigating to a later page

**Verdict:** ✅ Passed · 38.6s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper has set "Show:" to "50" on the "Laptops & Notebooks" listing | done | [step 1](TC-10/step-01.png) |
| 2 | Click page number "2" in the pagination control | done | [step 2](TC-10/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "Show:" dropdown still shows "50" on page 2 | `textEquals` css=#input-limit option:checked "50" | 50 | ✅ |
| 2. The result summary reads "Showing 51 to 75 of 75 (2 Pages)", so the 50-per-page size is still in force | `textEquals` xpath=//*[contains(text(),'Showing')] "Showing 51 to 75 of 75 (2 Pages)" | Showing 51 to 75 of 75 (2 Pages) | ✅ |

## Reviewer notes

**Run:** 2026-12-08 · Chrome 158.0.8127.108 headless, viewport 1348×748 · result **7 Passed · 1 Failed · 2 Error · 0 NotRun**.

**Locators:** live inspect 2026-12-08 — `#input-sort`, `#input-limit` (single visible copy each now), tiles `.product-thumb`, `ul.pagination` / `li.active`, summary text "Showing …". The SpecFlow `.content-sort-by`/`.content-product-limit` containers no longer exist.

**Visual / read-out verdicts for ordering ERs (runner has no sort check)** — prices/names read per tile with a scratch probe plan:
- TC-01 ER2 ✅ Price (Low > High) page 1: $98, $98, $122 ×8 — non-decreasing. Verdict Passed stands.
- TC-04 ER2 ✅ page 1 ends $122.00, page 2 starts $122.00, $122.00, $122.00 — ascending order continues. Passed stands.
- TC-05 ER2 ✅ Price (High > Low): $2,000, $2,000, $1,202 ×3, $602 ×2, $337.99 ×2, $242 — non-increasing. Passed stands.
- TC-06 ER2 ✅ Name (A - Z): Apple Cinema 30" ×8, Canon EOS 5D ×2 — ascending. Passed stands.
- TC-03 ER3 ✅ page 1 product ids 28–41 vs page 3 ids 53–62 — different products (names repeat in the demo data, ids don't).

**Finding — page size default is 10 and "15" is not offered (`BugReports/PRAC-21/BUG-01-show-default-10-no-15-option.md`):**
- TC-03 ❌ Failed: summary reads "Showing 21 to 30 of 75 (8 Pages)" instead of "Showing 31 to 45 of 75 (5 Pages)"; ER1 (page 3 marked current) passed. Reproduced on a separate re-run.
- TC-02 and TC-08 ⚠️ Error at the precondition: "Show:" options are 10 | 25 | 50 | 75 | 100, so `select "15"` fails ("Cannot locate element with text: 15"). The 15→50 / 15→100 transitions could therefore not be executed as written. For information only (not a verdict): `limit=100` gives 75 tiles, no page links, "Showing 1 to 75 of 75 (1 Pages)" (TC-08's ERs would hold); 50-per-page behaviour is covered by TC-07/TC-10 (Passed).
- The case file's test data recorded 15 / 5 pages as confirmed live on 2026-09-11, and AC-02 says "from 15 to 50", so this is treated as a deviation from the AC, not a test problem.

**Open questions:** Q3 (TC-08 rewritten to the 100-per-page boundary) is still a team decision; TC-08 errored on the separate "15" precondition, not on that substitution. Label "Show:" vs AC-02's "Items Per Page" — known naming note, not a defect.

**Infra:** TC-09 hit a WebDriver HTTP timeout in the first pass (shared machine); it passed in this final run.
