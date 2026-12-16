# Test execution — PRAC-1

| | |
|---|---|
| Source | `TestCases/PRAC-1-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 17:57 (20.2 min) |
| Result | 9 ✅ Passed · 3 ❌ Failed · 3 ⚠️ Error (final, incl. reviewer override of TC-04, after re-runs of TC-07 and TC-15 — see Reviewer notes) |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-5 | ✅ Passed | 4/4 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-6 | ⚠️ Error | - | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-7 | ✅ Passed | 2/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-8 | ❌ Failed (reviewer override, visual ER 2) | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-9 | ❌ Failed | 2/3 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-10 | ✅ Passed | 3/3 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-11 | ⚠️ Error | - | [video](TC-07/recording.avi) |
| TC-08 | PRAC-12 | ✅ Passed | 2/2 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-13 | ✅ Passed | 3/3 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-14 | ❌ Failed | 0/1 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | PRAC-15 | ⚠️ Error | - | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12 | PRAC-16 | ✅ Passed | 3/3 | [video](TC-12/recording.avi) · [final](TC-12/final.png) |
| TC-13 | PRAC-17 | ✅ Passed | 4/4 | [video](TC-13/recording.avi) · [final](TC-13/final.png) |
| TC-14 | PRAC-18 | ✅ Passed | 4/4 | [video](TC-14/recording.avi) · [final](TC-14/final.png) |
| TC-15 | PRAC-19 | ✅ Passed (re-run) | 3/3 | [video](TC-15/recording.avi) · [final](TC-15/final.png) |

## TC-01 — Search by keyword returns matching products

**Verdict:** ✅ Passed · 30.4s

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "iMac" in the header search box | done | [step 1](TC-01/step-01.png) |
| 2 | Leave the category dropdown on "All Categories" | done | [step 2](TC-01/step-02.png) |
| 3 | Click the "Search" button | done | [step 3](TC-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The search results page opens | `urlContains`  "route=product/search" | https://ecommerce-playground.lambdatest.io/index.php?route=product/search&search=iMac | ✅ |
| 2. The page heading reads "Search - iMac" | `textEquals` css=h1 "Search - iMac" | Search - iMac | ✅ |
| 3. Every product tile shown has "iMac" in its name (at least one tile) | `countAtLeast` css=.product-thumb h4.title a "1" | 8 | ✅ |
| 3. Every product tile shown has "iMac" in its name | `allTextContain` css=.product-thumb h4.title a "iMac" | all 8 contain it | ✅ |

## TC-02 — Search by keyword with a category returns only products in that category

**Verdict:** ⚠️ Error · 33.0s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='Laptops & Notebooks'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "All Categories" dropdown | done | [step 1](TC-02/step-01.png) |
| 2 | Select "Laptops & Notebooks" | ⚠️ No visible element for xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='Laptops & Notebooks'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-02/step-02.png) |

## TC-03 — Search with a keyword matching no products shows the empty-state message

**Verdict:** ✅ Passed · 85.5s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "zzznonexistentproduct123" in the header search box | done | [step 1](TC-03/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The results page shows "There is no product that matches the search criteria." | `textContains` css=#content "There is no product that matches the search criteria." | …ch Products meeting the search criteria There is no product that matches the search criteria. | ✅ |
| 2. No product tiles are displayed | `countEquals` css=.product-thumb "0" | 0 | ✅ |

## TC-04 — Empty search submission prompts the user to enter search criteria

**Verdict:** ✅ Passed · 95.1s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Leave the header search box empty | done | [step 1](TC-04/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The search results page loads | `urlContains`  "route=product/search" | https://ecommerce-playground.lambdatest.io/index.php?route=product/search&search= | ✅ |
| 3. The full product catalogue is not listed | `countEquals` css=.product-thumb "0" | 0 | ✅ |

## TC-05 — Empty results page offers the option to search in subcategories

**Verdict:** ❌ Failed · 251.1s

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User has run a search that returned no products (TC-03) | done | [step 1](TC-05/step-01.png) |
| 2 | Read the empty-results area of the search results page | done | [step 2](TC-05/step-02.png) |
| 3 | Locate the option to search in subcategories | done | [step 3](TC-05/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. (context) the empty-state message is shown | `textContains` css=#content "There is no product that matches the search criteria." | …ch Products meeting the search criteria There is no product that matches the search criteria. | ✅ |
| 1. A "Search in subcategories" option is offered alongside the empty-state message | `textContains` css=#content "Search in subcategories" | …tware Phones & PDAs Cameras MP3 Players Search in subcategories Search Products meeting the search crit… | ✅ |
| 2. The option is selectable | `visible` css=#input-sub-category:not([disabled])  | No visible element for css=#input-sub-category:not([disabled]) after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## TC-06 — Search works from a store page other than the home page

**Verdict:** ✅ Passed · 91.9s

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Click "Blog" in the top navigation bar | done | [step 1](TC-06/step-01.png) |
| 2 | Enter "iMac" in the header search box | done | [step 2](TC-06/step-02.png) |
| 3 | Click the "Search" button | done | [step 3](TC-06/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The search results page opens with results matching "iMac" | `textEquals` css=h1 "Search - iMac" | Search - iMac | ✅ |
| 1. The search results page opens with results matching "iMac" | `allTextContain` css=.product-thumb h4.title a "iMac" | all 8 contain it | ✅ |
| 2. The results are identical to searching from the home page (TC-01: 8 iMac tiles) | `countEquals` css=.product-thumb h4.title a "8" | 8 | ✅ |

## TC-07 — Keyword filtered by a category it does not belong to returns no results

**Verdict:** ⚠️ Error · 83.1s · The HTTP request to the remote WebDriver server for URL http://localhost:58073/session/d11d69d3da51aebe7d53c8684a54c7f0/url timed out after 60 seconds.

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

**Re-run:** ⚠️ Error — Step 2 could not be performed: no visible element for `//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='Laptops & Notebooks']` after 10s (header category options hidden — PRAC-94). Evidence in `TC-07/` is from this re-run.

## TC-08 — Search is case-insensitive

**Verdict:** ✅ Passed · 80.0s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "imac" (all lowercase) in the header search box | done | [step 1](TC-08/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-08/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The results are the same set of products returned for "iMac" in TC-01 | `allTextContain` css=.product-thumb h4.title a "iMac" | all 8 contain it | ✅ |
| The results are the same set of products returned for "iMac" in TC-01 (8 tiles) | `countEquals` css=.product-thumb h4.title a "8" | 8 | ✅ |

## TC-09 — Partial keyword returns every product whose name contains it

**Verdict:** ✅ Passed · 54.4s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "Mac" in the header search box | done | [step 1](TC-09/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-09/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The results include "iMac" | `visible` xpath=//div[contains(@class,'product-thumb')]//h4//a[normalize-space(.)='iMac']  | visible | ✅ |
| 1. The results include the "MacBook" products | `visible` xpath=//div[contains(@class,'product-thumb')]//h4//a[starts-with(normalize-space(.),'MacBook')]  | visible | ✅ |
| 2. Every tile shown has "Mac" somewhere in its name | `allTextContain` css=.product-thumb h4.title a "Mac" | all 10 contain it | ✅ |

## TC-10 — Search term is retained in the search box on the results page

**Verdict:** ❌ Failed · 62.8s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "iMac" in the header search box | done | [step 1](TC-10/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-10/step-02.png) |
| 3 | Look at the header search box on the results page | done | [step 3](TC-10/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The header search box on the results page still contains "iMac" | `valueEquals` css=form.pg-search input[name="search"] "iMac" |  | ❌ |

## TC-11 — Selecting "All Categories" searches across every category

**Verdict:** ⚠️ Error · 41.9s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='All Categories'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-11/console.log) — 3 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the "All Categories" dropdown | done | [step 1](TC-11/step-01.png) |
| 2 | Select "All Categories" | ⚠️ No visible element for xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='All Categories'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-11/step-02.png) |

## TC-12 — Leading and trailing spaces in the keyword are ignored

**Verdict:** ✅ Passed · 99.4s

**Logs:** [console](TC-12/console.log) — 3 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "  iMac  " (two spaces before and after the word) in the header search box | done | [step 1](TC-12/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-12/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The results are the same set of products returned for "iMac" in TC-01 (8 tiles) | `countEquals` css=.product-thumb h4.title a "8" | 8 | ✅ |
| 1. The results are the same set of products returned for "iMac" in TC-01 | `allTextContain` css=.product-thumb h4.title a "iMac" | all 8 contain it | ✅ |
| 2. The empty-state message is not shown | `textNotContains` css=#content "There is no product that matches the search criteria." | Search - iMac Search Criteria Search in product descriptions All Categories Desktops PC Mac Laptops Macs Windows Components Mice and Trackballs Monitors Printers Scanners Web Cameras Tablets Software Phones & PDAs Cameras MP3 Players Search in subcategories Search Products meeting the search criteri… | ✅ |

## TC-13 — Search with only special characters shows the empty state without an error

**Verdict:** ✅ Passed · 66.5s

**Logs:** [console](TC-13/console.log) — 3 errors/warnings · [network](TC-13/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "@#$%&" in the header search box | done | [step 1](TC-13/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](TC-13/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The results page shows "There is no product that matches the search criteria." | `textContains` css=#content "There is no product that matches the search criteria." | …ch Products meeting the search criteria There is no product that matches the search criteria. | ✅ |
| 2. No server error or stack trace is displayed | `textNotContains`  "Fatal error" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Search Search - @#$%& Search Criteria Search in p… | ✅ |
| 2. No server error or stack trace is displayed | `textNotContains`  "Stack trace" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Search Search - @#$%& Search Criteria Search in p… | ✅ |
| 2. No server error or stack trace is displayed | `textNotContains`  "Exception" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Search Search - @#$%& Search Criteria Search in p… | ✅ |

## TC-14 — Refreshing the results page keeps the same results

**Verdict:** ✅ Passed · 55.5s

**Logs:** [console](TC-14/console.log) — 3 errors/warnings · [network](TC-14/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: User has searched for "iMac" and is on the search results page | done | [step 1](TC-14/step-01.png) |
| 2 | Refresh the browser page | done | [step 2](TC-14/step-02.png) |
| 3 | Compare the results with what was shown before the refresh | done | [step 3](TC-14/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The same products are listed in the same order (8 iMac tiles, compare step-01 vs step-03) | `countEquals` css=.product-thumb h4.title a "8" | 8 | ✅ |
| 1. The same products are listed in the same order | `allTextContain` css=.product-thumb h4.title a "iMac" | all 8 contain it | ✅ |
| 2. The page heading still reads "Search - iMac" | `textEquals` css=h1 "Search - iMac" | Search - iMac | ✅ |
| 3. No form re-submission warning appears (GET results URL reloaded) | `urlContains`  "search=iMac" | https://ecommerce-playground.lambdatest.io/index.php?route=product/search&search=iMac | ✅ |

## TC-15 — Pressing Enter in the search box submits the search

**Verdict:** ✅ Passed · 111.1s

**Logs:** [console](TC-15/console.log) — 3 errors/warnings · [network](TC-15/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "iMac" in the header search box | done | [step 1](TC-15/step-01.png) |
| 2 | Press the Enter key | done | [step 2](TC-15/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The search results page opens | `urlContains`  "route=product/search" | https://ecommerce-playground.lambdatest.io/index.php?route=product/search&search=iMac | ✅ |
| The search results page opens with the same results as clicking Search in TC-01 | `textEquals` css=h1 "Search - iMac" | Search - iMac | ✅ |
| The same results as clicking the "Search" button in TC-01 (8 iMac tiles) | `countEquals` css=.product-thumb h4.title a "8" | 8 | ✅ |

_(Section from the re-run; first-pass result: Error - WebDriver timeout on navigation (site slow under parallel load))_


## Reviewer notes

Reviewed 2026-12-08. Final: **9 Passed · 3 Failed · 3 Error · 0 NotRun** (15 cases). The site was very slow during this run (six parallel executions), which caused WebDriver 60 s timeouts unrelated to the product.

**Re-runs / plan fixes**
- TC-07 (first pass: WebDriver timeout navigating) — re-run once: Error at step 2, same as TC-02 (PRAC-94). Evidence in `TC-07/` is from the re-run.
- TC-15 (first pass: WebDriver timeout navigating) — re-run once: Passed 3/3. Evidence in `TC-15/` is from the re-run.
- No locators or checks were changed. `report.first-pass.md` keeps the original full-run report.

**Visual judgements / overrides**
- TC-04 (PRAC-8) — runner Passed ER 1 and ER 3 (0 product tiles; the full catalogue is *not* listed — the "full listing" behaviour described in Open question 1 no longer reproduces). ER 2 "The page prompts the user to enter search criteria" is not machine-checkable; `TC-04/final.png` shows heading "Search -" (trailing dash, no term) and "There is no product that matches the search criteria." — no prompt to enter criteria. **Overridden to Failed.** Case is under Open question 1 (AC-04 disputed) → not filed as a bug.
- TC-13 (PRAC-17) — ER 3: `final.png` shows `@#$%&` rendered as plain text in the heading and Keywords box; nothing injected into markup. Passed stands.
- TC-14 (PRAC-18) — step-01 vs step-03 screenshots show the same 8 iMac tiles in the same order; no resubmission dialog. Passed stands.
- TC-06/08/12/15 — "same results as TC-01" was checked as 8 tiles all named iMac (the TC-01 count observed on 2026-12-08).

**Findings (non-pass)**
| ID | Jira | Verdict | Cause | Classification |
|---|---|---|---|---|
| TC-02 | PRAC-6 | Error | Step 2: header category dropdown opens but "Laptops & Notebooks" option is not visible (`step-01.png`/`step-02.png`) | Existing bug PRAC-94 |
| TC-07 | PRAC-11 | Error | Same as TC-02 | Existing bug PRAC-94 |
| TC-11 | PRAC-15 | Error | Step 2: no visible "All Categories" option in header dropdown | Existing bugs PRAC-94 + PRAC-95 |
| TC-10 | PRAC-14 | Failed | Header search box value is empty on the results page (`final.png`; the in-page Keywords box does hold "iMac") | Existing bug PRAC-96 |
| TC-05 | PRAC-9 | Failed | "Search in subcategories" checkbox is shown but **disabled** (greyed) when category is "All Categories" — ER 2 "selectable" fails | Open question 2 (control/behaviour undefined) — not filed |
| TC-04 | PRAC-8 | Failed (override) | No prompt to enter search criteria on empty submission | Open question 1 (AC-04 disputed) — not filed |

**Open questions**: TC-04 → OQ1, TC-05 → OQ2, TC-07 → OQ3 (TC-07 could not reach the assertion because of PRAC-94).

**Unrelated observations**: 3 brand-logo images return HTTP 404 on every page (see `network.log`) — noise, already noted in BugReports/PRAC-1/README.md.

No new product bug was found by this run; no Jira writes were made.
