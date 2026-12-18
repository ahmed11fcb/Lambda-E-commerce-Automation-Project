# Test execution — PRAC-21

| | |
|---|---|
| Source | `TestCases/PRAC-21-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-17 15:20 (0.4 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-28 | - | ❌ Failed | 6/7 | [video](TC-28/recording.avi) · [final](TC-28/final.png) |

## TC-28 — Grid order and Sort By dropdown agree after browser Back

**Verdict:** ❌ Failed · 26.4s

**Logs:** [console](TC-28/console.log) — 3 errors/warnings · [network](TC-28/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the Laptops listing (path=18) with Sort By at Default and note the first five tiles | done | [step 1](TC-28/step-01.png) |
| 2 | Select "Name (A - Z)" in the "Sort By" dropdown | done | [step 2](TC-28/step-02.png) |
| 3 | Click the browser Back button | done | [step 3](TC-28/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1a. First tile is HTC Touch HD, as before sorting | `textEquals` css=#product-list .product-thumb h4.title a "HTC Touch HD" | HTC Touch HD | ✅ |
| 1b. Second tile is Palm Treo Pro | `textEquals` css=#product-list .product-thumb h4.title a "Palm Treo Pro" | Palm Treo Pro | ✅ |
| 1c. Third tile is Canon EOS 5D | `textEquals` css=#product-list .product-thumb h4.title a "Canon EOS 5D" | Canon EOS 5D | ✅ |
| 1d. Fourth tile is Nikon D300 | `textEquals` css=#product-list .product-thumb h4.title a "Nikon D300" | Nikon D300 | ✅ |
| 1e. Fifth tile is iPod Touch | `textEquals` css=#product-list .product-thumb h4.title a "iPod Touch" | iPod Touch | ✅ |
| 2. The Sort By dropdown shows "Default", matching the grid (TC-28) | `textEquals` css=#input-sort option:checked "Default" | Name (A - Z) | ❌ |
| (context) back on the Laptops listing | `urlContains`  "path=18" | https://ecommerce-playground.lambdatest.io/index.php?route=product/category&path=18 | ✅ |
