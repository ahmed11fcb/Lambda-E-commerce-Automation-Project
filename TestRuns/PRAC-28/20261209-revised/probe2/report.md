# Test execution — PRAC-28-probe2-20261209

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:55 (0.8 min) |
| Result | 2 ❌ Failed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| P-01 | - | ❌ Failed | 0/1 | [video](P-01/recording.avi) · [final](P-01/final.png) |
| P-03 | - | ❌ Failed | 0/2 | [video](P-03/recording.avi) · [final](P-03/final.png) |

## P-01 — Probe: all fields filled, Privacy Policy toggle left off (immediate check)

**Verdict:** ❌ Failed · 13.2s

**Logs:** [console](P-01/console.log) — 0 errors/warnings · [network](P-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | fill | done | [step 1](P-01/step-01.png) |
| 2 | submit | done | [step 2](P-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| alert dump | `textContains` css=#alert "zzzz-probe" | Warning: You must agree to the Privacy Policy! | ❌ |

## P-03 — Probe: duplicate e-mail (immediate check)

**Verdict:** ❌ Failed · 33.4s

**Logs:** [console](P-03/console.log) — 0 errors/warnings · [network](P-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | create | done | [step 1](P-03/step-01.png) |
| 2 | logout and reopen | done | [step 2](P-03/step-02.png) |
| 3 | again | done | [step 3](P-03/step-03.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| alert dump | `textContains` css=#alert "zzzz-probe" | Warning: E-Mail Address is already registered! | ❌ |
| email error dump | `textContains` css=#error-email "zzzz-probe" | No visible element for css=#error-email after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
