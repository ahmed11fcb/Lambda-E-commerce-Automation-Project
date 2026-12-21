# Test execution — DRAFT-ORDERS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 18:31 (2.2 min) |
| Result | 2 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| X-02 | - | ✅ Passed | - | [video](X-02/recording.avi) · [final](X-02/final.png) |
| X-03 | - | ✅ Passed | - | [video](X-03/recording.avi) · [final](X-03/final.png) |

## X-02 — Order details: totals, history, Buy Again

**Verdict:** ✅ Passed · 95.3s

**Logs:** [console](X-02/console.log) — 4 errors/warnings · [network](X-02/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.orders.1797611512@example.com | done | [step 1](X-02/step-01.png) |
| 2 | Continue to My Account | done | [step 2](X-02/step-02.png) |
| 3 | Add iMac to the cart | done | [step 3](X-02/step-03.png) |
| 4 | Checkout: save a new shipping address | done | [step 4](X-02/step-04.png) |
| 5 | Choose flat rate shipping | done | [step 5](X-02/step-05.png) |
| 6 | Choose cash on delivery | done | [step 6](X-02/step-06.png) |
| 7 | Confirm the order | done | [step 7](X-02/step-07.png) |
| 8 | Open My Account from the confirmation, then order history | done | [step 8](X-02/step-08.png) |
| 9 | Open the order details | done | [step 9](X-02/step-09.png) |
| 10 | Scroll order details to totals and history | done | [step 10](X-02/step-10.png) |
| 11 | Click Buy Again | done | [step 11](X-02/step-11.png) |
| 12 | Open the cart | done | [step 12](X-02/step-12.png) |

## X-03 — Guest return form validation

**Verdict:** ✅ Passed · 36.8s

**Logs:** [console](X-03/console.log) — 3 errors/warnings · [network](X-03/network.log) — 3 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Open the return form as a guest | done | [step 1](X-03/step-01.png) |
| 2 | Clear quantity, submit empty | done | [step 2](X-03/step-02.png) |
| 3 | Fill made-up data with an order id that does not exist and an invalid email | done | [step 3](X-03/step-03.png) |
| 4 | Fix the email, keep the unknown order id, submit | done | [step 4](X-03/step-04.png) |
