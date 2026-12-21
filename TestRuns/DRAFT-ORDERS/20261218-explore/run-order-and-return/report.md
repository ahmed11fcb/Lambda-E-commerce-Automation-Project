# Test execution — DRAFT-ORDERS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 18:29 (1.9 min) |
| Result | 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| X-01 | - | ✅ Passed | - | [video](X-01/recording.avi) · [final](X-01/final.png) |

## X-01 — Signed-in order history and returns: empty states, place an order, view it, request a return

**Verdict:** ✅ Passed · 113.8s

**Logs:** [console](X-01/console.log) — 6 errors/warnings · [network](X-01/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.orders.1797611367@example.com | done | [step 1](X-01/step-01.png) |
| 2 | Continue to My Account | done | [step 2](X-01/step-02.png) |
| 3 | Open order history (empty) | done | [step 3](X-01/step-03.png) |
| 4 | Add iMac to the cart | done | [step 4](X-01/step-04.png) |
| 5 | Checkout: save a new shipping address | done | [step 5](X-01/step-05.png) |
| 6 | Choose flat rate shipping | done | [step 6](X-01/step-06.png) |
| 7 | Choose cash on delivery | done | [step 7](X-01/step-07.png) |
| 8 | Confirm the order | done | [step 8](X-01/step-08.png) |
| 9 | Open My Account from the confirmation, then order history | done | [step 9](X-01/step-09.png) |
| 10 | Open the order details | done | [step 10](X-01/step-10.png) |
| 11 | Return the product from the order details | done | [step 11](X-01/step-11.png) |
| 12 | Submit with no reason chosen | done | [step 12](X-01/step-12.png) |
| 13 | Choose Dead On Arrival, opened No, add a comment, submit | done | [step 13](X-01/step-13.png) |
| 14 | Continue from the return success page | done | [step 14](X-01/step-14.png) |
