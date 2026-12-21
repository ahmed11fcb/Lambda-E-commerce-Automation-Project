# Test execution — DRAFT-ORDERS

| | |
|---|---|
| Site | https://ecommerce-playground.lambdatest.io/ |
| Browser | Chrome 159.0.8154.59, viewport 1536x770 CSS px @ 1.25x (screen 1536x960) |
| Executed | 2026-12-18 18:28 (1.0 min) |
| Result | 1 ⚠️ Error |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| X-01 | - | ⚠️ Error | - | [video](X-01/recording.avi) · [final](X-01/final.png) |

## X-01 — Signed-in order history and returns: empty states, place an order, view it, request a return

**Verdict:** ⚠️ Error · 60.3s · Step 7 could not be performed: No visible element for css=#input-shipping-firstname after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception

**Logs:** [console](X-01/console.log) — 6 errors/warnings · [network](X-01/network.log) — 6 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Register qa.orders.1797611292@example.com | done | [step 1](X-01/step-01.png) |
| 2 | Continue to My Account | done | [step 2](X-01/step-02.png) |
| 3 | Open order history (empty) | done | [step 3](X-01/step-03.png) |
| 4 | Back, open Returns from the footer | done | [step 4](X-01/step-04.png) |
| 5 | Check if still signed in: open account/account via header menu link | done | [step 5](X-01/step-05.png) |
| 6 | Add iMac to the cart | done | [step 6](X-01/step-06.png) |
| 7 | Checkout: save a new shipping address | ⚠️ No visible element for css=#input-shipping-firstname after 10s.; For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception | [step 7](X-01/step-07.png) |
