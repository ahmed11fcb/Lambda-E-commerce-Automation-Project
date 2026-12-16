# Test execution — PRAC-28-probe3-20261209

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:56 (0.2 min) |
| Result | 1 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| P-06 | - | ❌ Failed | 0/4 | [final](P-06/final.png) |

## P-06 — Probe: submit empty form with Privacy Policy toggle on, read inline messages

**Verdict:** ❌ Failed · 14.9s

**Logs:** [console](P-06/console.log) — 0 errors/warnings · [network](P-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | agree | done | [step 1](P-06/step-01.png) |
| 2 | submit | done | [step 2](P-06/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| first | `textContains` css=#error-firstname "zzzz" | First Name must be between 1 and 32 characters! | ❌ |
| last | `textContains` css=#error-lastname "zzzz" | Last Name must be between 1 and 32 characters! | ❌ |
| email | `textContains` css=#error-email "zzzz" | E-Mail Address does not appear to be valid! | ❌ |
| password | `textContains` css=#error-password "zzzz" | Password must be between 6 and 40 characters! | ❌ |
