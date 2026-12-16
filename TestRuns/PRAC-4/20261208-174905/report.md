# Test execution — PRAC-4

| | |
|---|---|
| Source | `TestCases/PRAC-4-test-cases.md` |
| Site | https://ecommerce-playground.lambdatest.io/index.php?route=product/product&product_id=89 |
| Browser | Chrome 158.0.8127.108 (headless), viewport 1348x748 CSS px @ 1x (screen 800x600) |
| Executed | 2026-12-08 18:20 (10.8 min) |
| Result | 2 ⚠️ Error · 9 ❌ Failed · 5 ✅ Passed |

## Summary

| ID | Jira | Verdict | Checks | Evidence |
|---|---|---|---|---|
| TC-01 | PRAC-53 | ⚠️ Error | - | [video](TC-01/recording.avi) |
| TC-02 | PRAC-54 | ❌ Failed | 1/2 | [video](TC-02/recording.avi) · [final](TC-02/final.png) |
| TC-03 | PRAC-55 | ❌ Failed | 1/2 | [video](TC-03/recording.avi) · [final](TC-03/final.png) |
| TC-04 | PRAC-56 | ❌ Failed | 1/2 | [video](TC-04/recording.avi) · [final](TC-04/final.png) |
| TC-05 | PRAC-57 | ✅ Passed | 1/1 | [video](TC-05/recording.avi) · [final](TC-05/final.png) |
| TC-06 | PRAC-58 | ✅ Passed | 1/1 | [video](TC-06/recording.avi) · [final](TC-06/final.png) |
| TC-07 | PRAC-59 | ❌ Failed | 1/2 | [video](TC-07/recording.avi) · [final](TC-07/final.png) |
| TC-08 | PRAC-60 | ❌ Failed | 1/2 | [video](TC-08/recording.avi) · [final](TC-08/final.png) |
| TC-09 | PRAC-61 | ⚠️ Error | - | [video](TC-09/recording.avi) |
| TC-10-r1 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r1/recording.avi) · [final](TC-10-r1/final.png) |
| TC-10-r3 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r3/recording.avi) · [final](TC-10-r3/final.png) |
| TC-10-r5 | PRAC-62 | ✅ Passed | 1/1 | [video](TC-10-r5/recording.avi) · [final](TC-10-r5/final.png) |
| TC-11 | PRAC-63 | ❌ Failed | 2/3 | [video](TC-11/recording.avi) · [final](TC-11/final.png) |
| TC-12-a | PRAC-64 | ❌ Failed | 0/1 | [video](TC-12-a/recording.avi) · [final](TC-12-a/final.png) |
| TC-12-b | PRAC-64 | ❌ Failed | 0/1 | [video](TC-12-b/recording.avi) · [final](TC-12-b/final.png) |
| TC-13 | PRAC-65 | ❌ Failed | 0/2 | [video](TC-13/recording.avi) · [final](TC-13/final.png) |

## TC-01 — Submitting a valid name, review text and star rating shows the pending-approval confirmation

**Verdict:** ⚠️ Error · 96.2s · The HTTP request to the remote WebDriver server for URL http://localhost:54244/session/b4bf4f5cdb4e6d610e804107077e9a65/url timed out after 60 seconds.

**Logs:** [console](TC-01/console.log) — 0 errors/warnings · [network](TC-01/network.log) — 0 failed requests

## TC-02 — A review text shorter than 25 characters is rejected with the length warning

**Verdict:** ❌ Failed · 51.7s

**Logs:** [console](TC-02/console.log) — 0 errors/warnings · [network](TC-02/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-02/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-02/step-02.png) |
| 3 | Enter "Automated QA test review" — 24 characters — in the "Your Review" field | done | [step 3](TC-02/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-02/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-02/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A red alert appears beneath the "Write a review" heading reading "Warning: Review Text must be between 25 and 1000 characters!" | `textContains`  "Warning: Review Text must be between 25 and 1000 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |
| 2. No success message is shown — the review is not submitted | `textNotContains`  "Thank you for your review" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-03 — Submitting with no star rating selected is rejected with the rating warning

**Verdict:** ❌ Failed · 55.2s

**Logs:** [console](TC-03/console.log) — 0 errors/warnings · [network](TC-03/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form with no star rating selected | done | [step 1](TC-03/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-03/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-03/step-03.png) |
| 4 | Leave every star rating control unselected | done | [step 4](TC-03/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-03/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. A red alert appears beneath the "Write a review" heading reading "Warning: Please select a review rating!" | `textContains`  "Warning: Please select a review rating!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |
| 2. No success message is shown — the review is not submitted | `textNotContains`  "Thank you for your review" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-04 — A newly submitted review is not shown in the Reviews list or the review count

**Verdict:** ❌ Failed · 34.0s

**Logs:** [console](TC-04/console.log) — 0 errors/warnings · [network](TC-04/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), whose Reviews list currently reads "There are no reviews for this product." | done | [step 1](TC-04/step-01.png) |
| 2 | Submit a valid review as in TC-01 and confirm the success alert appears | done | [step 2](TC-04/step-02.png) |
| 3 | Reload the product page | done | [step 3](TC-04/step-03.png) |
| 4 | Open the "Reviews" tab and read the review list | done | [step 4](TC-04/step-04.png) |
| 5 | Read the review count shown beside the star rating on the review form | done | [step 5](TC-04/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The Reviews list still reads "There are no reviews for this product." | `textContains` css=#tab-review "There are no reviews for this product." | Be the first to write a review for this product. Write a review Your Name Your Review Rating Bad Good CONTINUE | ❌ |
| 2. The review count still reads "0 reviews" | `textContains` xpath=//a[contains(normalize-space(),'reviews')][1] "0 reviews" | 0 reviews | ✅ |

## TC-05 — A review text of exactly 25 characters is accepted

**Verdict:** ✅ Passed · 53.0s

**Logs:** [console](TC-05/console.log) — 0 errors/warnings · [network](TC-05/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-05/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-05/step-02.png) |
| 3 | Enter "Automated QA test review." — exactly 25 characters — in the "Your Review" field | done | [step 3](TC-05/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-05/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-05/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-06 — A review text of exactly 1000 characters is accepted

**Verdict:** ✅ Passed · 24.9s

**Logs:** [console](TC-06/console.log) — 0 errors/warnings · [network](TC-06/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-06/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-06/step-02.png) |
| 3 | Enter a review text of exactly 1000 characters, built by repeating "Automated test review. " and trimming to length, in the "Your Review" field | done | [step 3](TC-06/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-06/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-06/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown — 1000 characters is the inclusive upper limit. | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-07 — A review text of 1001 characters is rejected with the length warning

**Verdict:** ❌ Failed · 45.4s

**Logs:** [console](TC-07/console.log) — 0 errors/warnings · [network](TC-07/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-07/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-07/step-02.png) |
| 3 | Enter a review text of exactly 1001 characters in the "Your Review" field | done | [step 3](TC-07/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-07/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-07/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The red alert "Warning: Review Text must be between 25 and 1000 characters!" is shown | `textContains`  "Warning: Review Text must be between 25 and 1000 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |
| 2. The "Your Review" field does not truncate the typed text — the whole 1001 characters are sent | `valueEquals` css=#input-text "Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated te" | Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. Automated test review. A… | ✅ |

## TC-08 — An empty Name is rejected with the name length warning

**Verdict:** ❌ Failed · 18.5s

**Logs:** [console](TC-08/console.log) — 0 errors/warnings · [network](TC-08/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-08/step-01.png) |
| 2 | Leave the "Your Name" field empty | done | [step 2](TC-08/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-08/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-08/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-08/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The red alert "Warning: Review Name must be between 3 and 25 characters!" is shown | `textContains`  "Warning: Review Name must be between 3 and 25 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |
| 2. No success message is shown — the review is not submitted | `textNotContains`  "Thank you for your review" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ✅ |

## TC-09 — Choosing the "0" clear-rating control counts as no rating

**Verdict:** ⚠️ Error · 67.3s · The HTTP request to the remote WebDriver server for URL http://localhost:51387/session/9aae51f75a1d5696a25bfc1b27391cea/url timed out after 60 seconds.

**Logs:** [console](TC-09/console.log) — 0 errors/warnings · [network](TC-09/network.log) — 0 failed requests

## TC-10-r1 — The 1, 3 and 5 star ratings are each accepted (rating 1)

**Verdict:** ✅ Passed · 28.4s

**Logs:** [console](TC-10-r1/console.log) — 0 errors/warnings · [network](TC-10-r1/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-10-r1/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r1/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r1/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 1) | done | [step 4](TC-10-r1/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-10-r1/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 1-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-10-r3 — The 1, 3 and 5 star ratings are each accepted (rating 3)

**Verdict:** ✅ Passed · 43.7s

**Logs:** [console](TC-10-r3/console.log) — 0 errors/warnings · [network](TC-10-r3/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-10-r3/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r3/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r3/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 3) | done | [step 4](TC-10-r3/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-10-r3/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 3-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-10-r5 — The 1, 3 and 5 star ratings are each accepted (rating 5)

**Verdict:** ✅ Passed · 20.3s

**Logs:** [console](TC-10-r5/console.log) — 0 errors/warnings · [network](TC-10-r5/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-10-r5/step-01.png) |
| 2 | Enter "QA Bot" in the "Your Name" field | done | [step 2](TC-10-r5/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-10-r5/step-03.png) |
| 4 | Select the star rating under test — repeat the case once for each of 1, 3 and 5 (this run: 5) | done | [step 4](TC-10-r5/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-10-r5/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| The success alert "Thank you for your review. It has been submitted to the webmaster for approval." is shown for the 5-star rating | `textContains`  "Thank you for your review. It has been submitted to the webmaster for approval." | …ummy website for Web Automation Testing Thank you for your review. It has been submitted to the webmaster for approval. | ✅ |

## TC-11 — A successful submission clears the name, review text and star rating

**Verdict:** ❌ Failed · 29.1s

**Logs:** [console](TC-11/console.log) — 0 errors/warnings · [network](TC-11/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89) and has just submitted a valid review as in TC-01, with the success alert on screen | done | [step 1](TC-11/step-01.png) |
| 2 | Read the "Your Name" field | done | [step 2](TC-11/step-02.png) |
| 3 | Read the "Your Review" field | done | [step 3](TC-11/step-03.png) |
| 4 | Read the star rating controls | done | [step 4](TC-11/step-04.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. The "Your Name" field is empty | `valueEquals` css=#input-author "" | QA Bot | ❌ |
| 2. The "Your Review" field is empty | `valueEquals` css=#input-text "" |  | ✅ |
| 3. No star rating is selected | `countEquals` css=#form-review input[name='rating']:checked "0" | 0 | ✅ |

## TC-12-a — A Name shorter than 3 or longer than 25 characters is rejected (2-character name ("QA"))

**Verdict:** ❌ Failed · 22.1s

**Logs:** [console](TC-12-a/console.log) — 0 errors/warnings · [network](TC-12-a/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-12-a/step-01.png) |
| 2 | Enter a Name of the length under test — run the case once with a 2-character name ("QA") and once with a 26-character name (this run: "QA") | done | [step 2](TC-12-a/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-12-a/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-12-a/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-12-a/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Both lengths produce the red alert "Warning: Review Name must be between 3 and 25 characters!" (this run: 2-character name ("QA")) | `textContains`  "Warning: Review Name must be between 3 and 25 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |

## TC-12-b — A Name shorter than 3 or longer than 25 characters is rejected (26-character name)

**Verdict:** ❌ Failed · 29.9s

**Logs:** [console](TC-12-b/console.log) — 0 errors/warnings · [network](TC-12-b/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-12-b/step-01.png) |
| 2 | Enter a Name of the length under test — run the case once with a 2-character name ("QA") and once with a 26-character name (this run: "QA Bot Automated Name 26ch") | done | [step 2](TC-12-b/step-02.png) |
| 3 | Enter "Automated test review. Please ignore this entry." in the "Your Review" field | done | [step 3](TC-12-b/step-03.png) |
| 4 | Select the 5-star rating | done | [step 4](TC-12-b/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-12-b/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| Both lengths produce the red alert "Warning: Review Name must be between 3 and 25 characters!" (this run: 26-character name) | `textContains`  "Warning: Review Name must be between 3 and 25 characters!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |

## TC-13 — The missing-rating warning masks the review-text warning when both are invalid

**Verdict:** ❌ Failed · 27.2s

**Logs:** [console](TC-13/console.log) — 0 errors/warnings · [network](TC-13/network.log) — 0 failed requests

| # | Step | Result | Screenshot |
|---|---|---|---|
| 1 | Precondition: Customer is on the `Apple Cinema 30"` product page (product_id=89), scrolled to the "Write a review" form | done | [step 1](TC-13/step-01.png) |
| 2 | Leave the "Your Name" field empty | done | [step 2](TC-13/step-02.png) |
| 3 | Enter "x" in the "Your Review" field | done | [step 3](TC-13/step-03.png) |
| 4 | Leave every star rating control unselected | done | [step 4](TC-13/step-04.png) |
| 5 | Click the "Write Review" button | done | [step 5](TC-13/step-05.png) |

| Expected | Check | Actual | Result |
|---|---|---|---|
| 1. Exactly one alert is shown, not three | `countEquals` xpath=//*[contains(@class,'alert-danger') or contains(@class,'invalid-feedback') or contains(@class,'text-danger')][normalize-space()!=''] "1" | 0 | ❌ |
| 2. That alert reads "Warning: Please select a review rating!" | `textContains`  "Warning: Please select a review rating!" | This is a dummy website for Web Automation Testing All Categories Search 0 Shop by Category Home Special HOT Blog Mega Menu AddOns FEATURED My account Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more SAVE60 Software Apple Cinema 30" Apple Cinema 30" Brand:… | ❌ |

## Reviewer notes

**Site has changed since the cases were written.** The review form is now inside the "Reviews" tab (opened by the "Write a review" link), the submit button is labelled **"CONTINUE"** (as `AC-01` says, not "Write Review"), the rating is five visible radios 1–5 with **no "0" control**, the name field is `#input-author`, and validation is shown **per field** without the "Warning:" prefix (e.g. "Review Text must be between 25 and 1000 characters!"), matching `AC-02`'s "field validation error". The success message is a green toast at the top-right, not under the heading. Plan choice (not a softening): the step "Click the "Write Review" button" targets the form's only submit button `#button-review`; the precondition "scrolled to the Write a review form" clicks the "Write a review" link.

**Per-case review**
| Case | Verdict | Review |
|---|---|---|
| TC-01 | Error here (WebDriver timeout) → **Passed** in the first pass and in `rerun-TC-01/` | Text matches exactly; toast is green but at top-right, not "directly beneath the heading" (Open question 1/3 area; layout changed). |
| TC-02, TC-07, TC-08, TC-12-a/b | Failed | Field-level message shown with the right rule ("Review Text must be between 25 and 1000 characters!", "Review Name must be between 3 and 25 characters!") but without "Warning:" and not as a red alert beneath the heading. Review not submitted (TC-02/TC-08 check 2 pass; TC-07: textarea kept all 1001 chars). This is **Open question 3** (AC-02 says field validation; site now does that) → AC/test-case dispute, not a defect. |
| TC-03 | Failed | **No message at all** when no rating is selected (final.png, quick capture 0.3 s after click in `bug-repro-quick-capture/`). AC-03 requires an explicit warning → `BugReports/PRAC-4/BUG-01`. Reproduced in 3 runs. |
| TC-13 | Failed | Empty name + "x" + no rating: no alert at all (0 instead of 1). Same root cause → `BUG-01`. |
| TC-04 | Failed | Check 2 passed ("0 reviews"). Check 1: the list reads "Be the first to write a review for this product." instead of "There are no reviews for this product." — the intent (review not publicly visible) holds; wording changed with the theme → test-data drift, not a defect. |
| TC-09 | Error (WebDriver timeout here; in the first pass and in `rerun-TC-09/`: no `rating=0` control) | The clear-rating "0" control no longer exists; the case cannot be run as written → test-case issue. |
| TC-11 | Failed | Text and rating are cleared after success but **"Your Name" keeps "QA Bot"**. No AC requires a reset; keeping the name looks like intended platform behaviour (OpenCart keeps the author) → expected-result dispute for the team, not drafted as a bug. |
| TC-05, TC-06, TC-10-r1/r3/r5 | Passed | Success toast text confirmed in final.png. |

**Writes to the shared site:** each full pass submits 8 valid reviews (TC-01, TC-04, TC-05, TC-06, TC-10 ×3, TC-11); all are the fixed test strings, held for moderation.

**Infrastructure:** WebDriver 60 s timeouts from machine load hit TC-01 and TC-09 in this pass; they were re-run into `rerun-TC-01/` and `rerun-TC-09/` because a `--case` re-run into this folder overwrites report.md.
