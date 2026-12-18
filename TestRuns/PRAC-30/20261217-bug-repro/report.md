# Test execution — PRAC-30

| | |
|---|---|
| Source | `TestCases/PRAC-30-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:23 (4.6 min) |
| Result | 4 ❌ Failed · 2 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-20-run1 | - | ❌ Failed | 0/3 | [video](TC-20-run1/recording.avi) · [final](TC-20-run1/final.png) |
| TC-20-run2 | - | ❌ Failed | 0/3 | [video](TC-20-run2/recording.avi) · [final](TC-20-run2/final.png) |
| TC-20-persist | - | ❌ Failed | 0/2 | [video](TC-20-persist/recording.avi) · [final](TC-20-persist/final.png) |
| TC-20-ctl-setup | - | ✅ Passed | 1/1 | [video](TC-20-ctl-setup/recording.avi) · [final](TC-20-ctl-setup/final.png) |
| TC-20-ctl-check | - | ✅ Passed | 2/2 | [video](TC-20-ctl-check/recording.avi) · [final](TC-20-ctl-check/final.png) |
| TC-17 | - | ❌ Failed | 1/2 | [video](TC-17/recording.avi) · [final](TC-17/final.png) |

## TC-20-run1 — TC-20 repro 1: account A's saved iMac must not appear in account B's wishlist (same browser)

**Verdict:** ❌ Failed · 51.0s

**Logs:** [console](TC-20-run1/console.log) — 3 errors/warnings · [network](TC-20-run1/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register account B (qa.runner.prac30.4qvql028.tc20b1@example.com), never add anything | done | [step 1](TC-20-run1/step-01.png) |
| 2 | Log B out; confirm logout page and that the account page now redirects to Login | done | [step 2](TC-20-run1/step-02.png) |
| 3 | Register account A (qa.runner.prac30.4qvql028.tc20a1@example.com) (registration signs A in) | done | [step 3](TC-20-run1/step-03.png) |
| 4 | As A, open the iMac product page and click Add to Wish List | done | [step 4](TC-20-run1/step-04.png) |
| 5 | Log A out; confirm logout page and that the account page now redirects to Login | done | [step 5](TC-20-run1/step-05.png) |
| 6 | Log in as B (qa.runner.prac30.4qvql028.tc20b1@example.com) | done | [step 6](TC-20-run1/step-06.png) |
| 7 | Open Edit Account (confirm B's e-mail), then Wish List from the account column (customer_token link) | done | [step 7](TC-20-run1/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Account B's Wishlist page shows "Your wish list is empty." (TC-20) | `textContains` css=#content "Your wish list is empty." | My Wishlist Image Product Name Model Stock Unit Price Action iMac Product 14 9175 $170.00 Add to Cart Remove Continue | ❌ |
| No "iMac" row in account B's wishlist (TC-20) | `countEquals` xpath=//div[@id='content']//td/a[normalize-space()='iMac'] "0" | 1 | ❌ |
| (context) iMac text absent from B's wishlist content | `textNotContains` css=#content "iMac" | My Wishlist Image Product Name Model Stock Unit Price Action iMac Product 14 9175 $170.00 Add to Cart Remove Continue | ❌ |

## TC-20-run2 — TC-20 repro 2: account A's saved iMac must not appear in account B's wishlist (same browser)

**Verdict:** ❌ Failed · 53.9s

**Logs:** [console](TC-20-run2/console.log) — 3 errors/warnings · [network](TC-20-run2/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register account B (qa.runner.prac30.4qvql028.tc20b2@example.com), never add anything | done | [step 1](TC-20-run2/step-01.png) |
| 2 | Log B out; confirm logout page and that the account page now redirects to Login | done | [step 2](TC-20-run2/step-02.png) |
| 3 | Register account A (qa.runner.prac30.4qvql028.tc20a2@example.com) (registration signs A in) | done | [step 3](TC-20-run2/step-03.png) |
| 4 | As A, open the iMac product page and click Add to Wish List | done | [step 4](TC-20-run2/step-04.png) |
| 5 | Log A out; confirm logout page and that the account page now redirects to Login | done | [step 5](TC-20-run2/step-05.png) |
| 6 | Log in as B (qa.runner.prac30.4qvql028.tc20b2@example.com) | done | [step 6](TC-20-run2/step-06.png) |
| 7 | Open Edit Account (confirm B's e-mail), then Wish List from the account column (customer_token link) | done | [step 7](TC-20-run2/step-07.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Account B's Wishlist page shows "Your wish list is empty." (TC-20) | `textContains` css=#content "Your wish list is empty." | My Wishlist Image Product Name Model Stock Unit Price Action iMac Product 14 9175 $170.00 Add to Cart Remove Continue | ❌ |
| No "iMac" row in account B's wishlist (TC-20) | `countEquals` xpath=//div[@id='content']//td/a[normalize-space()='iMac'] "0" | 1 | ❌ |
| (context) iMac text absent from B's wishlist content | `textNotContains` css=#content "iMac" | My Wishlist Image Product Name Model Stock Unit Price Action iMac Product 14 9175 $170.00 Add to Cart Remove Continue | ❌ |

## TC-20-persist — Fresh browser: log in as run-1 account B only - is A's iMac now stored in B's account?

**Verdict:** ❌ Failed · 37.2s

**Logs:** [console](TC-20-persist/console.log) — 3 errors/warnings · [network](TC-20-persist/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Log in as B (qa.runner.prac30.4qvql028.tc20b1@example.com) in a new browser | done | [step 1](TC-20-persist/step-01.png) |
| 2 | Confirm identity and open Wish List from the account column | done | [step 2](TC-20-persist/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Account B's Wishlist page shows "Your wish list is empty." (TC-20) | `textContains` css=#content "Your wish list is empty." | My Wishlist Image Product Name Model Stock Unit Price Action iMac Product 14 9175 $170.00 Add to Cart Remove Continue | ❌ |
| No "iMac" row in account B's wishlist (TC-20) | `countEquals` xpath=//div[@id='content']//td/a[normalize-space()='iMac'] "0" | 1 | ❌ |

## TC-20-ctl-setup — Control setup: register B-control and log out; register A-control and save iMac (browser then closed)

**Verdict:** ✅ Passed · 43.3s

**Logs:** [console](TC-20-ctl-setup/console.log) — 3 errors/warnings · [network](TC-20-ctl-setup/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register B-control (qa.runner.prac30.4qvql028.tc20bctl@example.com) | done | [step 1](TC-20-ctl-setup/step-01.png) |
| 2 | Log out | done | [step 2](TC-20-ctl-setup/step-02.png) |
| 3 | Register A-control (qa.runner.prac30.4qvql028.tc20actl@example.com) | done | [step 3](TC-20-ctl-setup/step-03.png) |
| 4 | Add iMac to A-control's wishlist | done | [step 4](TC-20-ctl-setup/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| (context) iMac saved for A-control | `textContains` xpath=//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!=''] "iMac" | Wish List (1) Success: You have added iMac to your wish list ! Wish List (1) | ✅ |

## TC-20-ctl-check — Control: B-control logs in from a NEW browser (no A session) - wishlist should be empty

**Verdict:** ✅ Passed · 31.6s

**Logs:** [console](TC-20-ctl-check/console.log) — 3 errors/warnings · [network](TC-20-ctl-check/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Log in as B-control (qa.runner.prac30.4qvql028.tc20bctl@example.com) | done | [step 1](TC-20-ctl-check/step-01.png) |
| 2 | Confirm identity and open Wish List | done | [step 2](TC-20-ctl-check/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Account B's Wishlist page shows "Your wish list is empty." (TC-20) | `textContains` css=#content "Your wish list is empty." | My Wishlist Your wish list is empty. Continue | ✅ |
| No "iMac" row in account B's wishlist (TC-20) | `countEquals` xpath=//div[@id='content']//td/a[normalize-space()='iMac'] "0" | 0 | ✅ |

## TC-17 — Remove iMac when iMac and MacBook are saved - MacBook stays listed

**Verdict:** ❌ Failed · 57.0s

**Logs:** [console](TC-17/console.log) — 6 errors/warnings · [network](TC-17/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.runner.prac30.4qvql028.tc17@example.com | done | [step 1](TC-17/step-01.png) |
| 2 | Add iMac from its product page | done | [step 2](TC-17/step-02.png) |
| 3 | Add MacBook from its product page and open the Wishlist from the toast's token link | done | [step 3](TC-17/step-03.png) |
| 4 | Click Remove on the iMac row | done | [step 4](TC-17/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| MacBook still appears on the Wishlist page (TC-17) | `visible` xpath=//div[@id='wishlist']//td/a[normalize-space()='MacBook']  | No visible element for xpath=//div[@id='wishlist']//td/a[normalize-space()='MacBook'] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| (context) shopper still signed in | `visible` css=#column-right a[href*='route=account/logout']  | visible | ✅ |
