# Test execution — PRAC-28-probe-20261209

| | |
|---|---|
| Source | `TestCases/PRAC-28-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=account/register |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 16:52 (2.4 min) |
| Result | 4 ❌ Failed · 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| P-01 | - | ❌ Failed | 0/2 | [final](P-01/final.png) |
| P-02 | - | ❌ Failed | 0/2 | [final](P-02/final.png) |
| P-03 | - | ❌ Failed | 0/2 | [final](P-03/final.png) |
| P-04 | - | ❌ Failed | 0/1 | [final](P-04/final.png) |
| P-05 | - | ✅ Passed | 2/2 | [final](P-05/final.png) |

## P-01 — Probe: all fields filled, Privacy Policy toggle left off

**Verdict:** ❌ Failed · 39.2s

**Logs:** [console](P-01/console.log) — 0 errors/warnings · [network](P-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | fill | done | [step 1](P-01/step-01.png) |
| 2 | submit | done | [step 2](P-01/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| alert dump | `textContains` css=.alert "zzzz-probe" | No visible element for css=.alert after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| h1 dump | `textContains` css=h1 "zzzz-probe" | Register Account | ❌ |

## P-02 — Probe: malformed e-mail

**Verdict:** ❌ Failed · 31.7s

**Logs:** [console](P-02/console.log) — 0 errors/warnings · [network](P-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | fill | done | [step 1](P-02/step-01.png) |
| 2 | submit | done | [step 2](P-02/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| email feedback dump | `textContains` xpath=//input[@id='input-email']/following-sibling::*[1] "zzzz-probe" | No visible element for xpath=//input[@id='input-email']/following-sibling::*[1] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| h1 dump | `textContains` css=h1 "zzzz-probe" | Register Account | ❌ |

## P-03 — Probe: duplicate e-mail

**Verdict:** ❌ Failed · 45.3s

**Logs:** [console](P-03/console.log) — 0 errors/warnings · [network](P-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | create | done | [step 1](P-03/step-01.png) |
| 2 | again | done | [step 2](P-03/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| alert dump | `textContains` css=.alert "zzzz-probe" | No visible element for css=.alert after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |
| email feedback dump | `textContains` xpath=//input[@id='input-email']/following-sibling::*[1] "zzzz-probe" | No visible element for xpath=//input[@id='input-email']/following-sibling::*[1] after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | ❌ |

## P-04 — Probe: one-character password

**Verdict:** ❌ Failed · 18.1s

**Logs:** [console](P-04/console.log) — 0 errors/warnings · [network](P-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | fill | done | [step 1](P-04/step-01.png) |
| 2 | submit | done | [step 2](P-04/step-02.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| password feedback dump | `textContains` xpath=//input[@id='input-password']/following-sibling::*[1] "zzzz-probe" | Password must be between 6 and 40 characters! | ❌ |

## P-05 — Probe: newsletter toggle default

**Verdict:** ✅ Passed · 11.8s

**Logs:** [console](P-05/console.log) — 0 errors/warnings · [network](P-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | look | done | [step 1](P-05/step-01.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| toggle off by default | `countEquals` css=#input-newsletter:checked "0" | 0 | ✅ |
| privacy off by default | `countEquals` css=input[name='agree']:checked "0" | 0 | ✅ |
