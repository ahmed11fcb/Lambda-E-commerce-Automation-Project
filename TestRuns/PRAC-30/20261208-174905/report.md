# Test execution — PRAC-30

| | |
|---|---|
| Source | `TestCases/PRAC-30-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:53 (985.9 min) |
| Result | 3 ⚠️ Error · 6 ❌ Failed · 4 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | - | ⚠️ Error | - | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | - | ❌ Failed | 1/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | - | ❌ Failed | 0/1 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | - | ✅ Passed | 1/1 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | - | ✅ Passed | 2/2 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | - | ❌ Failed | 0/1 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | - | ❌ Failed | 1/2 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | - | ❌ Failed | 0/2 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | - | ❌ Failed | 0/1 | [video](TC-09/recording.avi) · [final](TC-09/final.png) |
| TC-10 | - | ✅ Passed | 2/2 | [video](TC-10/recording.avi) · [final](TC-10/final.png) |
| TC-11 | - | ✅ Passed | 1/1 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12 | - | ⚠️ Error | - | [video](TC-12/recording.avi) · [final](TC-12/final.png) |
| TC-13 | - | ⚠️ Error | - |  |

## TC-01 — Adding a product to the wishlist from a product listing page adds it and updates the header Wishlist count

**Verdict:** ⚠️ Error · 31.5s · Step 2 could not be performed: No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='iMac']]//*[@aria-label='Add to Wish List' or @title='Add to Wish List' or @data-bs-original-title='Add to Wish List'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/do…

**Logs:** [console](TC-01/console.log) — 3 errors/warnings · [network](TC-01/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and is viewing a product listing page containing "iMac" | done | [step 1](TC-01/step-01.png) |
| 2 | Click "Add to Wish List" for "iMac" | ⚠️ No visible element for xpath=//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()='iMac']]//*[@aria-label='Add to Wish List' or @title='Add to Wish List' or @data-bs-original-title='Add to Wish List'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/do… | [step 2](TC-01/step-02.png) |

## TC-02 — Adding a product to the wishlist from the product detail page adds it and updates the header Wishlist count

**Verdict:** ❌ Failed · 31.9s

**Logs:** [console](TC-02/console.log) — 3 errors/warnings · [network](TC-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and is viewing the product detail page for "MacBook" | done | [step 1](TC-02/step-01.png) |
| 2 | Click "Add to Wish List" on the product detail page | done | [step 2](TC-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A confirmation that "MacBook" was added to the wishlist is shown | `textContains` xpath=//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!=''] "Success: You have added MacBook to your wish list" | Wish List (1) Success: You have added MacBook to your wish list ! Wish List (1) | ✅ |
| 2. The header Wishlist count increases by one (fresh account: 0 -> 1) | `textContains` css=header a[title='Wish List'] "1" |  | ❌ |

## TC-03 — Wishlist page lists the products the shopper has saved

**Verdict:** ❌ Failed · 38.8s

**Logs:** [console](TC-03/console.log) — 3 errors/warnings · [network](TC-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and has already added "iMac" to the wishlist (TC-01) | done | [step 1](TC-03/step-01.png) |
| 2 | Open the Wishlist page | done | [step 2](TC-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" is listed on the Wishlist page. | `visible` xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac']  | No visible element for xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## TC-04 — Wishlist page offers the option to add a saved product to the cart

**Verdict:** ✅ Passed · 30.8s

**Logs:** [console](TC-04/console.log) — 3 errors/warnings · [network](TC-04/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in, is on the Wishlist page, and "iMac" is listed there | done | [step 1](TC-04/step-01.png) |
| 2 | Click "Add to Cart" next to "iMac" on the Wishlist page | done | [step 2](TC-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" is added to the shopping cart. | `textContains` xpath=//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!=''] "Success: You have added iMac to your shopping cart" | 1 item(s) - $170.00 Success: You have added iMac to your shopping cart ! View Cart Checkout | ✅ |

## TC-05 — Wishlist page offers the option to remove a saved product

**Verdict:** ✅ Passed · 30.2s

**Logs:** [console](TC-05/console.log) — 6 errors/warnings · [network](TC-05/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in, is on the Wishlist page, and "iMac" is listed there — see Open question 2 for the exact remove control | done | [step 1](TC-05/step-01.png) |
| 2 | Use the remove option next to "iMac" on the Wishlist page | done | [step 2](TC-05/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" no longer appears on the Wishlist page. (still on the Wishlist page) | `textEquals` css=h1 "My Wishlist" | My Wishlist | ✅ |
| "iMac" no longer appears on the Wishlist page. | `notVisible` xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac']  | not visible | ✅ |

## TC-06 — Removing a product from the wishlist updates the header Wishlist count

**Verdict:** ❌ Failed · 36.2s

**Logs:** [console](TC-06/console.log) — 6 errors/warnings · [network](TC-06/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in, is on the Wishlist page, and "iMac" is listed there | done | [step 1](TC-06/step-01.png) |
| 2 | Use the remove option next to "iMac" on the Wishlist page | done | [step 2](TC-06/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The header Wishlist count decreases by one (1 -> 0). | `textContains` css=header a[title='Wish List'] "0" |  | ❌ |

## TC-07 — Adding the same product to the wishlist twice does not create a duplicate entry

**Verdict:** ❌ Failed · 51.0s

**Logs:** [console](TC-07/console.log) — 3 errors/warnings · [network](TC-07/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and has already added "iMac" to the wishlist (TC-01) | done | [step 1](TC-07/step-01.png) |
| 2 | Click "Add to Wish List" for "iMac" again, from the same or a different page | done | [step 2](TC-07/step-02.png) |
| 3 | Verification: open the Wishlist page via the confirmation's "Wish List" link | done | [step 3](TC-07/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" still appears exactly once on the Wishlist page | `countEquals` xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac'] "1" | 1 | ✅ |
| ... and the header Wishlist count does not increase a second time (stays 1) | `textContains` css=header a[title='Wish List'] "1" |  | ❌ |

## TC-08 — Wishlist page with no saved products shows an empty-state message

**Verdict:** ❌ Failed · 35.3s

**Logs:** [console](TC-08/console.log) — 3 errors/warnings · [network](TC-08/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and has never added a product to the wishlist | done | [step 1](TC-08/step-01.png) |
| 2 | Open the Wishlist page | done | [step 2](TC-08/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The page shows an empty-wishlist message instead of a product list (on the Wishlist page) | `textEquals` css=h1 "My Wishlist" | No visible element for css=h1 after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| The page shows an empty-wishlist message instead of a product list — wording captured live: "Your wish list is empty." | `textContains` css=#content "Your wish list is empty." | New Customer Register Account By creating an account you will be able to shop faster, be up to date on an order's status, and keep track of the orders you have previously made. Continue Returning Customer I am a returning customer E-Mail Address Password Forgotten Password Login | ❌ |

## TC-09 — Guest clicking "Add to Wish List" is not silently allowed to save a product

**Verdict:** ❌ Failed · 27.5s

**Logs:** [console](TC-09/console.log) — 3 errors/warnings · [network](TC-09/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is not logged in and is viewing a product listing or product detail page | done | [step 1](TC-09/step-01.png) |
| 2 | Click "Add to Wish List" for a product | done | [step 2](TC-09/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The shopper is prompted to log in (or is redirected to the login page) instead of the product being silently saved — Needs verification, OQ1 | `textContains` xpath=//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!=''] "You must login or create an account to save iMac to your wish list" | No visible element for xpath=//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!=''] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## TC-10 — Guest opening the Wishlist page is not shown a normal saved-items list

**Verdict:** ✅ Passed · 14.6s

**Logs:** [console](TC-10/console.log) — 3 errors/warnings · [network](TC-10/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Wishlist page | done | [step 1](TC-10/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The shopper is prompted to log in (or is redirected to the login page) | `urlContains`  "route=account/login" | https://ecommerce-playground.lambdatest.io/?route=account/login&language=en-gb | ✅ |
| ... instead of seeing a saved-items list | `countEquals` css=#wishlist "0" | 0 | ✅ |

## TC-11 — Wishlist contents persist after logging out and back in

**Verdict:** ✅ Passed · 48.3s

**Logs:** [console](TC-11/console.log) — 3 errors/warnings · [network](TC-11/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in to a registered test account and has already added "iMac" to the wishlist (TC-01) | done | [step 1](TC-11/step-01.png) |
| 2 | Log out | done | [step 2](TC-11/step-02.png) |
| 3 | Log back in with the same account | done | [step 3](TC-11/step-03.png) |
| 4 | Verification: open the Wishlist page from the My Account page's "Wish List" link | done | [step 4](TC-11/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| "iMac" still appears on the Wishlist page. | `visible` xpath=//div[@id='wishlist']//td/a[normalize-space()='iMac']  | visible | ✅ |

## TC-12 — Wishlist contents persist after refreshing the page

**Verdict:** ⚠️ Error · 2004.4s · Step 1 could not be performed: invalid session id: session deleted as the browser has closed the connection

**Logs:** [console](TC-12/console.log) — 3 errors/warnings · [network](TC-12/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in and is on the Wishlist page with "iMac" listed there | ⚠️ invalid session id: session deleted as the browser has closed the connection | [step 1](TC-12/step-01.png) |

## TC-13 — Removing the last saved product returns the wishlist to the empty state

**Verdict:** ⚠️ Error · 56773.4s · invalid session id: session deleted as the browser has closed the connection

**Logs:** [console](TC-13/console.log) — 0 errors/warnings · [network](TC-13/network.log) — 0 failed requests

## Reviewer notes

Reviewed 2026-12-09. The table above is the final full run. TC-12 and TC-13 hit a ChromeDriver "session deleted as the browser has closed the connection" crash, which is infrastructure. I re-ran each into its own folder: `rerun-TC-12/` (Passed 2/2; it used `rerun-TC-12/plan-tc12b.json`, identical apart from a fresh e-mail because the crashed attempt had already registered the original one) and `rerun-TC-13/` (Failed 1/2, the finding below).

**Overall verdicts after review:** 5 Passed (TC-04, TC-05, TC-10, TC-11, TC-12) · 7 Failed (TC-02, TC-03, TC-06, TC-07, TC-08, TC-09, TC-13) · 1 Error (TC-01) · 0 NotRun.

No case was manualOnly. Each case registers a fresh made-up account (`qa.runner.prac30.<rnd>.tcNN@example.com`, made-up password) in its precondition step.

### Plan fixes made (test-side)
- Toasts render in `#notification-box-top`, not `#alert`. Locator fixed after the first run.
- The runner joins text nodes with spaces, so "...to your <a>wish list</a>!" reads "wish list !". Confirmation checks drop the trailing "!". The message text is otherwise unchanged.
- TC-11: after login the page heading isn't an `h1` "My Account". The wait now targets the account page's tokenised Wish List link.
- TC-13: `#wishlist` is now scoped to `#content #wishlist`.
- Extra steps: TC-07 opens the Wishlist page through the toast's "Wish List (N)" link, and TC-11 through My Account > Wish List. Both are labelled `Verification:`. Preconditions that need "on the Wishlist page" use the toast link, which carries `customer_token`. The header link does not (Finding 1).

### Findings
1. **Header "Wish List" icon logs a signed-in shopper out** (TC-03, TC-08 Failed). `header a[title="Wish List"]` points to `index.php?route=account/wishlist` without `customer_token`. The store answers with a redirect to login, "Warning: Invalid token session. Please login again!", and ends the session (`TC-03/final.png`). Reproduced in two full runs and by HTTP. The header "My Account" icon (`route=account/account`, no token) behaves the same way (HTTP-verified). Draft: `BugReports/PRAC-30/BUG-01-header-wishlist-link-logs-shopper-out.md`.
2. **Removing a wishlist item logs the shopper out and injects the login page into the list** (TC-13 Failed in the full run and in `rerun-TC-13`). After Remove, "Success: You have removed an item from your wishlist" shows, but `#wishlist` is reloaded from `index.php?route=account/wishlist.list&language=`, which has no token and no language. That request 302s to login, which ends the session, and the login page's markup (nav menu, spinner) is rendered inside the list (`rerun-TC-13/TC-13/final.png`). Console: `Identifier 'Chain' has already been declared`, `textOverflowReadmore is not a function`. TC-05 and TC-06 show the same broken list (`TC-06/final.png`). TC-05 still passes on its literal Expected Result ("iMac no longer appears"). Draft: `BugReports/PRAC-30/BUG-02-wishlist-remove-logs-out-and-breaks-list.md`.
3. **Listing tiles have no "Add to Wish List" control** (TC-01 Error). Same root cause as PRAC-22's draft `BugReports/PRAC-22/BUG-02-listing-tiles-missing-action-buttons.md`. Not filed twice.

### AC disputes / open questions (not filed as bugs)
- **Header Wishlist count (Open question 4)**: TC-02, TC-06 and TC-07 fail only on the header count. The header heart icon carries no count at all, before or after adding or removing. The count is shown only in the toast ("Wish List (1)"). The confirmations themselves pass. TC-07's duplicate guard works: the toast after the 2nd add still reads "Wish List (1)" (`TC-07/second-add-toast.png.png`) and iMac is listed once. Needs a PO decision: reword the AC to the toast (as PRAC-22 did for Compare), or raise the missing count as a bug.
- **Guest add (Open question 1)**: TC-09 Failed. A guest clicking "Add to Wish List" sees **no feedback at all** (`TC-09/final.png`). The server answers `{"error":"You must login or create an account to save iMac to your wish list!","total":"Wish List (1)"}`, but the theme shows neither the error nor a login prompt. The product is not saved to an account. Expected behaviour is unconfirmed by the story, so this is listed here. If the team confirms "prompt to log in", it becomes a bug (the error message is silently dropped).
- TC-10 (guest opens Wishlist → login page) passed against the assumed reading of Open question 1.
- Open questions 2 and 3 were resolved by observation: Remove is a per-row red "Remove" button, and the empty message is "Your wish list is empty." (seen by HTTP; in the browser it is never reached because of Finding 2).
