# Test execution — PRAC-4

| | |
|---|---|
| Source | `TestCases/PRAC-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:31 (0.3 min) |
| Result | 1 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-53 | ✅ Passed | 1/1 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |

## TC-01 — Submitting a valid name, review text and star rating shows the pending-approval confirmation

**Verdict:** ✅ Passed · 19.5s

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-01/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-01/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-01/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-01/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-01/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| A green success alert appears directly beneath the "Write a review" heading reading "Thank you for your review. It has been submitted to the webmaster for approval." | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |
