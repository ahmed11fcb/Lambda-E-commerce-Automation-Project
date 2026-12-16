# Test execution — PRAC-4

| | |
|---|---|
| Source | `TestCases/PRAC-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-09 17:06 (5.4 min) |
| Result | 12 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-53 | ✅ Passed | 1/1 | [video](TC-01/recording.avi) · [final](TC-01/final.png) |
| TC-02 | PRAC-54 | ✅ Passed | 2/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-04 | PRAC-56 | ✅ Passed | 2/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-57 | ✅ Passed | 1/1 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-58 | ✅ Passed | 1/1 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-59 | ✅ Passed | 2/2 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-60 | ✅ Passed | 2/2 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-10-r1 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r1/recording.avi) · [final](TC-10-r1/final.png) |
| TC-10-r3 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r3/recording.avi) · [final](TC-10-r3/final.png) |
| TC-10-r5 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r5/recording.avi) · [final](TC-10-r5/final.png) |
| TC-12-a | PRAC-64 | ✅ Passed | 1/1 | [video](TC-12-a/recording.avi) · [final](TC-12-a/final.png) |
| TC-12-b | PRAC-64 | ✅ Passed | 1/1 | [video](TC-12-b/recording.avi) · [final](TC-12-b/final.png) |

## TC-01 — Submitting a valid name, review text and star rating shows the pending-approval confirmation

**Verdict:** ✅ Passed · 23.0s

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-01/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-01/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-01/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-01/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-01/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| A green success notification appears at the top right of the page reading "Thank you for your review. It has been submitted to the webmaster for approval." | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-02 — A review text shorter than 25 characters is rejected with the length warning

**Verdict:** ✅ Passed · 27.2s

**Logs:** [console](TC-02/console.log) — 0 errors/warnings · [network](TC-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-02/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-02/step-02.png) |
| 3 | Enter "Automated QA test review" — 24 characters — in the "Your Review" field | done | [step 3](TC-02/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-02/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-02/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The red validation message "Review Text must be between 25 and 1000 characters!" appears directly beneath the "Your Review" field | `textEquals` css=#input-text ~ #error-text "Review Text must be between 25 and 1000 characters!" | Review Text must be between 25 and 1000 characters! | ✅ |
| 2. No success message is shown — the review is not submitted | `textNotContains`  "Thank you for your review" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-04 — A newly submitted review is not shown in the Reviews list or the review count

**Verdict:** ✅ Passed · 29.7s

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), whose Reviews list currently reads "Be the first to write a review for this product." | done | [step 1](TC-04/step-01.png) |
| 2 | Submit a valid review as in TC-01 and confirm the success alert appears | done | [step 2](TC-04/step-02.png) |
| 3 | Reload the product page | done | [step 3](TC-04/step-03.png) |
| 4 | Open the "Reviews" tab and read the review list | done | [step 4](TC-04/step-04.png) |
| 5 | Read the review count shown beside the product's star rating, next to the "Write a review" link | done | [step 5](TC-04/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The Reviews list still reads "Be the first to write a review for this product." — the review is held for webmaster approval and is not publicly visible | `textContains` css=#tab-review "Be the first to write a review for this product." | Be the first to write a review for this product. Write a review Your Name Your Review Rating Bad Good CONTINUE | ✅ |
| 2. The review count still reads "0 reviews" | `textContains` xpath=//a[contains(normalize-space(),'reviews')][1] "0 reviews" | 0 reviews | ✅ |

## TC-05 — A review text of exactly 25 characters is accepted

**Verdict:** ✅ Passed · 21.1s

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-05/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-05/step-02.png) |
| 3 | Enter "Automated QA test review." — exactly 25 characters — in the "Your Review" field | done | [step 3](TC-05/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-05/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-05/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-06 — A review text of exactly 1000 characters is accepted

**Verdict:** ✅ Passed · 19.2s

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-06/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-06/step-02.png) |
| 3 | Enter a review text of exactly 1000 characters, built by repeating "Automated test review. " and trimming to length, in the "Your Review" field | done | [step 3](TC-06/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-06/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-06/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown — 1000 characters is the inclusive upper limit. | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-07 — A review text of 1001 characters is rejected with the length warning

**Verdict:** ✅ Passed · 54.0s

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-07/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-07/step-02.png) |
| 3 | Enter a review text of exactly 1001 characters in the "Your Review" field | done | [step 3](TC-07/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-07/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-07/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The red validation message "Review Text must be between 25 and 1000 characters!" is shown beneath the "Your Review" field | `textEquals` css=#input-text ~ #error-text "Review Text must be between 25 and 1000 characters!" | Review Text must be between 25 and 1000 characters! | ✅ |
| 2. The "Your Review" field does not truncate the typed text — the whole 1001 characters are sent | `valueEquals` css=#input-text "Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated te" | Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. A… | ✅ |

## TC-08 — An empty Name is rejected with the name length warning

**Verdict:** ✅ Passed · 18.4s

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-08/step-01.png) |
| 2 | Leave the "Your Name" field empty | done | [step 2](TC-08/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-08/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-08/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-08/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The red validation message "Review Name must be between 3 and 25 characters!" is shown beneath the "Your Name" field | `textEquals` css=#input-author ~ #error-author "Review Name must be between 3 and 25 characters!" | Review Name must be between 3 and 25 characters! | ✅ |
| 2. No success message is shown — the review is not submitted | `textNotContains`  "Thank you for your review" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-10-r1 — The 1, 3 and 5 star ratings are each accepted (rating 1)

**Verdict:** ✅ Passed · 17.9s

**Logs:** [console](TC-10-r1/console.log) — 0 errors/warnings · [network](TC-10-r1/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-10-r1/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r1/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r1/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 1) | done | [step 4](TC-10-r1/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-10-r1/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 1-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-10-r3 — The 1, 3 and 5 star ratings are each accepted (rating 3)

**Verdict:** ✅ Passed · 38.5s

**Logs:** [console](TC-10-r3/console.log) — 0 errors/warnings · [network](TC-10-r3/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-10-r3/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r3/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r3/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 3) | done | [step 4](TC-10-r3/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-10-r3/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 3-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-10-r5 — The 1, 3 and 5 star ratings are each accepted (rating 5)

**Verdict:** ✅ Passed · 18.0s

**Logs:** [console](TC-10-r5/console.log) — 0 errors/warnings · [network](TC-10-r5/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-10-r5/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r5/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r5/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 5) | done | [step 4](TC-10-r5/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-10-r5/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 5-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-12-a — A Name shorter than 3 or longer than 25 characters is rejected (2-character name ("QA"))

**Verdict:** ✅ Passed · 22.6s

**Logs:** [console](TC-12-a/console.log) — 0 errors/warnings · [network](TC-12-a/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-12-a/step-01.png) |
| 2 | Enter a Name of the length under test — run the case once with a 2-character name ("QA") and once with a 26-character name (this run: "QA") | done | [step 2](TC-12-a/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-12-a/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-12-a/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-12-a/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Both lengths produce the red validation message "Review Name must be between 3 and 25 characters!" beneath the "Your Name" field (this run: 2-character name ("QA")) | `textEquals` css=#input-author ~ #error-author "Review Name must be between 3 and 25 characters!" | Review Name must be between 3 and 25 characters! | ✅ |

## TC-12-b — A Name shorter than 3 or longer than 25 characters is rejected (26-character name)

**Verdict:** ✅ Passed · 25.6s

**Logs:** [console](TC-12-b/console.log) — 0 errors/warnings · [network](TC-12-b/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) | done | [step 1](TC-12-b/step-01.png) |
| 2 | Enter a Name of the length under test — run the case once with a 2-character name ("QA") and once with a 26-character name (this run: "QA Bot Automated Name 26ch") | done | [step 2](TC-12-b/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-12-b/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-12-b/step-04.png) |
| 5 | Click the "CONTINUE" button | done | [step 5](TC-12-b/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Both lengths produce the red validation message "Review Name must be between 3 and 25 characters!" beneath the "Your Name" field (this run: 26-character name) | `textEquals` css=#input-author ~ #error-author "Review Name must be between 3 and 25 characters!" | Review Name must be between 3 and 25 characters! | ✅ |
