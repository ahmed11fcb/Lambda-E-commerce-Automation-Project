# Test execution — PRAC-28-probe

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 17:52 (0.5 min) |
| Result | 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| P-01 | - | ❌ Failed | 0/1 | [final](P-01/final.png) |
| P-02 | - | ❌ Failed | 0/1 | [final](P-02/final.png) |

## P-01 — Probe: submit the live form with all its fields filled

**Verdict:** ❌ Failed · 16.0s

**Logs:** [console](P-01/console.log) — 0 errors/warnings · [network](P-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | fill | done | [step 1](P-01/step-01.png) |
| 2 | agree | done | [step 2](P-01/step-02.png) |
| 3 | submit | done | [step 3](P-01/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| probe dump | `textContains`  "zzzz-probe" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Your Account Has Been Created! Your Accou… | ❌ |

## P-02 — Probe: submit empty form

**Verdict:** ❌ Failed · 13.3s

**Logs:** [console](P-02/console.log) — 0 errors/warnings · [network](P-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | submit | done | [step 1](P-02/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| probe dump | `textContains`  "zzzz-probe" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Account Register Register Account If you already … | ❌ |
