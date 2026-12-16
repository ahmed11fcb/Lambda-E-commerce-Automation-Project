# Test execution — PRAC-2

| | |
|---|---|
| Source | `TestCases/PRAC-2-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:22 (10.4 min) |
| Result | 11 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-31 | ⚠️ Error | - | [video](TC-01/recording.avi) |
| TC-02 | PRAC-32 | ⚠️ Error | - | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-33 | ⚠️ Error | - | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-34 | ⚠️ Error | - | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-35 | ⚠️ Error | - | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-36 | ⚠️ Error | - | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-37 | ⚠️ Error | - | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-38 | ⚠️ Error | - | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-39 | ⚠️ Error | - | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | PRAC-40 | ⚠️ Error | - | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | PRAC-41 | ⚠️ Error | - | [video](TC-11/recording.avi) · [final](TC-11/final.png) |

## TC-01 — Adjusting the price slider range updates the grid to only products within that range

**Verdict:** ⚠️ Error · 77.2s · The HTTP request to the remote WebDriver server for URL http://localhost:58585/session/7b3f2f159bfeec9030975cd0bb5e2d1c/url timed out after 60 seconds.

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

## TC-02 — Checking an availability filter checkbox reloads the grid with matching products

**Verdict:** ⚠️ Error · 98.0s · Step 2 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-02/console.log) — 5 errors/warnings · [network](TC-02/network.log) — 5 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category sidebar with no filters applied | done | [step 1](TC-02/step-01.png) |
| 2 | Check the "In stock" checkbox in the sidebar | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-02/step-02.png) |

## TC-03 — Clicking "Clear Filters" resets the grid to show all products in the parent category

**Verdict:** ⚠️ Error · 71.5s · Step 1 could not be performed: No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: A price range and an "In stock" filter are currently applied to the "Laptops & Notebooks" listing | ⚠️ No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-03/step-01.png) |

## TC-04 — A filter combination with zero matching products shows a no-results message

**Verdict:** ⚠️ Error · 69.7s · Step 2 could not be performed: No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category page with the left filter sidebar visible | done | [step 1](TC-04/step-01.png) |
| 2 | Set the price filter to a narrow range that matches no product | ⚠️ No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-04/step-02.png) |

## TC-05 — Combining a price range and an availability filter narrows results to products satisfying both

**Verdict:** ⚠️ Error · 65.8s · Step 2 could not be performed: No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-05/console.log) — 3 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category page with the left filter sidebar visible | done | [step 1](TC-05/step-01.png) |
| 2 | Set the price filter to a range that matches several products | ⚠️ No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-05/step-02.png) |

## TC-06 — Manually deselecting every active filter checkbox also resets the grid

**Verdict:** ⚠️ Error · 57.5s · Step 1 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-06/console.log) — 3 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The "In stock" and "Apple" filter checkboxes are currently applied to the "Laptops & Notebooks" listing | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-06/step-01.png) |

## TC-07 — Setting the price range to the full minimum-to-maximum span shows every product in the category

**Verdict:** ⚠️ Error · 35.7s · Step 2 could not be performed: No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category page with the left filter sidebar visible | done | [step 1](TC-07/step-01.png) |
| 2 | Set the price filter's minimum boundary to the lowest available value | ⚠️ No visible element for css=#mz-filter-0 input[name='mz_fp[min]'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-07/step-02.png) |

## TC-08 — Filtering by "Out Of Stock" availability returns only out-of-stock products

**Verdict:** ⚠️ Error · 25.2s · Step 2 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Out Of Stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category sidebar with no filters applied | done | [step 1](TC-08/step-01.png) |
| 2 | Check the "Out Of Stock" checkbox in the sidebar | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Out Of Stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-08/step-02.png) |

## TC-09 — Filtering by a manufacturer checkbox returns only that manufacturer's products

**Verdict:** ⚠️ Error · 44.0s · Step 2 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Apple'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is viewing the "Laptops & Notebooks" category sidebar with no filters applied | done | [step 1](TC-09/step-01.png) |
| 2 | Check the "Apple" manufacturer checkbox in the sidebar | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Apple'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 2](TC-09/step-02.png) |

## TC-10 — Applied filters remain in effect after refreshing the results page

**Verdict:** ⚠️ Error · 37.2s · Step 1 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The "In stock" filter checkbox is currently applied to the "Laptops & Notebooks" listing | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='In stock'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-10/step-01.png) |

## TC-11 — Selecting a second manufacturer checkbox broadens results to include both manufacturers

**Verdict:** ⚠️ Error · 39.9s · Step 1 could not be performed: No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Apple'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](TC-11/console.log) — 3 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: The "Apple" manufacturer checkbox is currently applied to the "Laptops & Notebooks" listing | ⚠️ No visible element for xpath=//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='Apple'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 1](TC-11/step-01.png) |

## Reviewer notes

**Run:** 2026-12-08 · Chrome 158.0.8127.108 headless, viewport 1348×748 · https://ecommerce-playground.lambdatest.io/ · result **0 Passed · 11 Error · 0 Failed · 0 NotRun**.

**Finding (all 11 cases) — the filter sidebar no longer exists on the category page.** Locators are the ones the SpecFlow suite uses (`SpecFlowSeleniumTests/Pages/productListingPage.cs`, scoped to `#mz-filter-0`) and the ones the case file's Open questions 1–3 recorded as live on 2026-09-11. Live inspect on 2026-12-08 of `index.php?route=product/category&path=18`: the left column holds only the category list (Desktops (75) … MP3 Players (75)); there is no `#mz-filter-0`/`#mz-filter-1`, no `[data-mz-reset]`, no `input[name^='mz_fp']` and no checkbox anywhere on the page, hidden ones included (also none on Tablets, `path=57`). Screenshots (e.g. `TC-02/step-02.png`) confirm: no Price / Availability / Manufacturer filters. This is not a locator problem — there is no element of any kind to retarget. The filter back end still answers a hand-written URL (`&mz_fp=500-1000&limit=100` → "Showing 1 to 7 of 7 (1 Pages)"), so only the UI is gone. → Drafted `BugReports/PRAC-2/BUG-01-filter-sidebar-missing.md` (reproduced: `TC-02` re-run gave the same Error).

**Infra timeouts:** TC-01 hit a WebDriver HTTP timeout (machine shared by parallel runs) in this full run; it was re-run alone into `rerun-TC-01/` and ended with the same Error as the others (no `mz_fp[min]` input). TC-08/TC-09 timed out in an earlier pass and errored on the missing sidebar in this final run.

**Checks not machine-checkable (would have been judged visually / by price read-out):** TC-01 ER1–2, TC-02, TC-05, TC-08, TC-09, TC-11 — stock status and manufacturer are not shown on tiles (see the case file's "Notes from automating"). The `textNotContains "Out Of Stock"` checks in TC-02/05/10 would be weak for that reason; none ran.

**Open questions:** TC-03 targets the "Clear all" X (`[data-mz-reset='all']`) per Open question 1 — the AC's "Clear Filters" label is still a team decision (AC dispute), but the case cannot get that far anyway. TC-04's own notes say the steps as written can't reach zero results; untestable now regardless.

**Other observation (not tested by any ER):** the category heading reads "Laptops" while the page title/breadcrumb data still say "Laptops & Notebooks"; "Show" defaults to 10 (see PRAC-21 run).
