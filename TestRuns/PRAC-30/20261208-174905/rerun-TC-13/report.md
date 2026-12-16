# Test execution — PRAC-30

| | |
|---|---|
| Source | `TestCases/PRAC-30-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 11:20 (0.5 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-13 | - | ❌ Failed | 1/2 | [video](TC-13/recording.avi) · [final](TC-13/final.png) |

## TC-13 — Removing the last saved product returns the wishlist to the empty state

**Verdict:** ❌ Failed · 32.5s

**Logs:** [console](TC-13/console.log) — 6 errors/warnings · [network](TC-13/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Shopper is logged in, is on the Wishlist page, and "iMac" is the only product listed there | done | [step 1](TC-13/step-01.png) |
| 2 | Use the remove option next to "iMac" on the Wishlist page | done | [step 2](TC-13/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The Wishlist page shows the empty-wishlist message from TC-08. | `textEquals` css=h1 "My Wishlist" | My Wishlist | ✅ |
| The Wishlist page shows the empty-wishlist message from TC-08. | `textContains` css=#content #wishlist "Your wish list is empty." | Home Special HOT Blog Mega Menu AddOns FEATURED | ❌ |
