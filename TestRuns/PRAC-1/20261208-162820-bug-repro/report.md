# Test execution — PRAC-1

| | |
|---|---|
| Source | `TestCases/PRAC-1-test-cases.md (TC-02, TC-07, TC-10, TC-11) - bug reproduction` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-08 16:28 (1.1 min) |
| Result | 3 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| BUG-01 | - | ❌ Failed | 1/3 | [video](BUG-01/recording.avi) · [final](BUG-01/final.png) |
| BUG-02 | - | ❌ Failed | 1/2 | [video](BUG-02/recording.avi) · [final](BUG-02/final.png) |
| BUG-03 | - | ❌ Failed | 2/3 | [video](BUG-03/recording.avi) · [final](BUG-03/final.png) |

## BUG-01 — Header category dropdown opens but its options are not visible

**Verdict:** ❌ Failed · 33.4s

**Logs:** [console](BUG-01/console.log) — 3 errors/warnings · [network](BUG-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Wait for the home page to finish loading | done | [step 1](BUG-01/step-01.png) |
| 2 | Click the "All Categories" dropdown in the header search bar | done | [step 2](BUG-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) the dropdown reports itself open | `countEquals` css=button.pg-cat-btn[aria-expanded="true"] "1" | 1 | ✅ |
| The category list is shown and "Laptops & Notebooks" can be selected | `visible` xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='Laptops & Notebooks']  | No visible element for xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='Laptops & Notebooks'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| Every category option is visible | `countAtLeast` css=.pg-search-cat .dropdown-menu a.dropdown-item "1" | 0 | ❌ |

## BUG-02 — Header category dropdown has no "All Categories" option

**Verdict:** ❌ Failed · 23.1s

**Logs:** [console](BUG-02/console.log) — 3 errors/warnings · [network](BUG-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Wait for the home page to finish loading | done | [step 1](BUG-02/step-01.png) |
| 2 | Click the "All Categories" dropdown in the header search bar | done | [step 2](BUG-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) the dropdown holds 8 category options in the page source | `countEquals` css=.pg-search-cat .dropdown-menu a.dropdown-item "8" | 8 | ✅ |
| The list includes an "All Categories" option to clear a selected category | `countAtLeast` xpath=//div[contains(@class,'pg-search-cat')]//a[normalize-space(.)='All Categories'] "1" | 0 | ❌ |

## BUG-03 — Header search box is cleared on the search results page

**Verdict:** ❌ Failed · 10.7s

**Logs:** [console](BUG-03/console.log) — 3 errors/warnings · [network](BUG-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Enter "iMac" in the header search box | done | [step 1](BUG-03/step-01.png) |
| 2 | Click the "Search" button | done | [step 2](BUG-03/step-02.png) |
| 3 | Look at the header search box on the results page | done | [step 3](BUG-03/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) the search results page for "iMac" opens | `textEquals` css=h1 "Search - iMac" | Search - iMac | ✅ |
| The header search box still contains "iMac" | `valueEquals` css=form.pg-search input[name="search"] "iMac" |  | ❌ |
| (context) the results-page Search Criteria box contains "iMac" | `valueEquals` css=#input-search "iMac" | iMac | ✅ |
