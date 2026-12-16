# PRAC-4 — Submit Product Review with Star Rating

| | |
|---|---|
| Story | [PRAC-4](https://your-domain.atlassian.net/browse/PRAC-4) — Submit Product Review with Star Rating |
| Status | To Do |
| Priority | Medium |
| Feature | Product Reviews |
| Epic | [PRAC-23](https://your-domain.atlassian.net/browse/PRAC-23) — Product Detail & Reviews |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 26 (18 from AC, 8 inferred) — `TC-14` to `TC-26` not in Jira yet |
| Published to Jira | 2026-09-11 — sub-tasks PRAC-53 … PRAC-65 (revised 2026-12-09, see Revision) |

> As a verified or returning customer, I want to write a text review and give a 1-to-5 star
> rating on a product page, So that I can share my feedback with other shoppers and help them
> make purchasing decisions.

> **Read the open questions before running these cases.** Since the 2026-12-09 revision the
> store matches the AC more closely: the review form sits inside the **"Reviews" tab** (opened
> by the "Write a review" link), the submit button is labelled **"CONTINUE"**, and validation
> messages are shown **per field**. Cases still pending a team decision or a filed bug are
> listed under Open questions and the Revision section.

> **These cases write public content to a shared practice site.** Every review submitted by
> these cases must stay obviously test-generated and inoffensive — the fixed strings in the
> test-data table below. Reviews are held for webmaster approval, so a submitted review never
> becomes publicly visible during a test run; that is what `TC-04` asserts.

## Test data

| Value | Used as | Confirm on the live store |
|---|---|---|
| `Apple Cinema 30"` — **product_id=89** (`index.php?route=product/product&product_id=89`) | the product under test; the same product PRAC-3 uses, so one page object covers both | verified 2026-09-11 |
| `Write a review` | heading of the review form (`#form-review`), inside the "Reviews" tab; the "Write a review" link beside the review count opens that tab | verified 2026-12-09 |
| `CONTINUE` | the label of the form's submit button (`#button-review`, markup "Continue") | verified 2026-12-09 — matches AC-01 |
| `QA Bot` | the Name value (6 characters, inside the 3–25 rule) in `TC-01` to `TC-07`, `TC-09` to `TC-11`, `TC-14`, `TC-15` and `TC-17` to `TC-22`; `TC-24`, `TC-25` and `TC-26` use their own Name values below, and `TC-08`, `TC-13` and `TC-23` enter no Name | verified |
| `Automated test review. Please ignore this entry.` | the standard valid review text (48 characters) | verified — accepted |
| `Automated QA test review.` | review text of **exactly 25 characters**, the lower boundary | verified — accepted |
| `Automated QA test review` | review text of **exactly 24 characters**, one below the boundary | verified — rejected |
| 1000-character text built from `Automated test review. ` | the upper boundary | verified — accepted |
| 1001-character text: `Automated test review. ` repeated and cut to the first 1001 characters (the 1000-character text above plus one more character, "e") | one above the upper boundary (`TC-07`) | verified 2026-12-09 — rejected; this exact string was used in `TestRuns/PRAC-4/20261209-revised/` |
| `QA` | 2-character Name, one below the 3-character lower limit (`TC-12`) | verified 2026-12-09 — rejected |
| `QA Bot Automated Name 26ch` | 26-character Name, one above the 25-character upper limit (`TC-16`) | verified 2026-12-09 — rejected (run `TC-12-b` in `TestRuns/PRAC-4/20261209-revised/`) |
| `x` | 1-character review text used when every field is invalid (`TC-13`) | used 2026-12-08 — no message shown (PRAC-102) |
| `0 reviews` | the review count beside the product's star rating, before and after a submission (`TC-04`) | verified 2026-12-09 |
| `Thank you for your review. It has been submitted to the webmaster for approval.` | exact success text, shown as a green notification at the top right of the page | verified 2026-12-09 |
| `Review Text must be between 25 and 1000 characters!` | exact review-length error text, shown beneath the "Your Review" field | verified 2026-12-09 |
| `Warning: Please select a review rating!` | exact missing-rating error text | verified 2026-09-11 — on 2026-12-09 no message is shown at all (PRAC-102) |
| `Review Name must be between 3 and 25 characters!` | exact name-length error text, shown beneath the "Your Name" field | verified 2026-12-09 — this rule is not in any AC |
| `Be the first to write a review for this product.` | the Reviews list text, which does not change after a submission | verified 2026-12-09 |
| 25 spaces (`"                         "`) | review text made only of whitespace, 25 characters long (`TC-17`) | needs a live check — expected result pending Open question 10 |
| empty review text (`""`) | the "Your Review" field left empty (`TC-18`) | needs a live check |
| `qa.review.<random>@example.com`, First Name `QA`, Last Name `Reviewer`, password `QaReview#2026` | a fresh account registered at `index.php?route=account/register` for the signed-in case (`TC-20`); `<random>` is a new GUID per run | needs a live check |
| `Automated QA tést review.` | 25-character review text containing one multibyte character (`é`, 2 bytes in UTF-8, so 26 bytes) (`TC-21`) | needs a live check |
| the 1000-character text above with its first `e` replaced by `é` (it starts `Automatéd test review. Automated test review. …`) | 1000 characters, 1001 bytes in UTF-8 (`TC-22`) | needs a live check |
| `QAB` | 3-character Name, the lower Name limit (`TC-24`) | needs a live check |
| `QA Bot Automated Name 25c` | 25-character Name, the upper Name limit (`TC-25`): "QA" 2 + space 1 + "Bot" 3 + space 1 + "Automated" 9 + space 1 + "Name" 4 + space 1 + "25c" 3 = 25 | needs a live check |
| `<b>QA</b> Bot` (13 characters) | Name containing HTML markup, read back from the "Your Name" field after submitting (`TC-26`) | needs a live check |
| `<i>Automated test review</i> please ignore.` (43 characters) | review text entered alongside the HTML Name so the form can be submitted (`TC-26`); not read back, because the field is cleared after a submission | needs a live check |

## Index

| ID | Jira | Summary | Priority |
|---|---|---|---|
| TC-01 | [PRAC-53](https://your-domain.atlassian.net/browse/PRAC-53) | Submitting a valid name, review text and star rating shows the pending-approval confirmation | P1 |
| TC-02 | [PRAC-54](https://your-domain.atlassian.net/browse/PRAC-54) | A review text shorter than 25 characters is rejected with the length warning | P1 |
| TC-03 | [PRAC-55](https://your-domain.atlassian.net/browse/PRAC-55) | Submitting with no star rating selected is rejected with the rating warning | P1 |
| TC-04 | [PRAC-56](https://your-domain.atlassian.net/browse/PRAC-56) | A newly submitted review is not shown in the Reviews list or the review count | P1 |
| TC-05 | [PRAC-57](https://your-domain.atlassian.net/browse/PRAC-57) | A review text of exactly 25 characters is accepted | P2 |
| TC-06 | [PRAC-58](https://your-domain.atlassian.net/browse/PRAC-58) | A review text of exactly 1000 characters is accepted | P2 |
| TC-07 | [PRAC-59](https://your-domain.atlassian.net/browse/PRAC-59) | A review text of 1001 characters is rejected with the length warning | P2 |
| TC-08 | [PRAC-60](https://your-domain.atlassian.net/browse/PRAC-60) | An empty Name is rejected with the name length warning | P2 |
| TC-09 | [PRAC-61](https://your-domain.atlassian.net/browse/PRAC-61) | Choosing the "0" clear-rating control counts as no rating | P2 |
| TC-10 | [PRAC-62](https://your-domain.atlassian.net/browse/PRAC-62) | A 1-star rating is accepted | P2 |
| TC-14 | not in Jira yet | A 3-star rating is accepted | P2 |
| TC-15 | not in Jira yet | A 5-star rating is accepted | P2 |
| TC-11 | [PRAC-63](https://your-domain.atlassian.net/browse/PRAC-63) | A successful submission clears the name, review text and star rating | P2 |
| TC-17 | not in Jira yet | Submit a review text of 25 spaces | P2 |
| TC-18 | not in Jira yet | Reject an empty review text with the length warning | P2 |
| TC-19 | not in Jira yet | Correct a too-short review text and resubmit it successfully | P2 |
| TC-20 | not in Jira yet | Submit a review while signed in to a customer account | P2 |
| TC-21 | not in Jira yet | Accept a 25-character review text containing a multibyte character | P2 |
| TC-22 | not in Jira yet | Accept a 1000-character review text containing a multibyte character | P2 |
| TC-12 | [PRAC-64](https://your-domain.atlassian.net/browse/PRAC-64) | A 2-character Name is rejected with the name length warning | P3 |
| TC-16 | not in Jira yet | A 26-character Name is rejected with the name length warning | P3 |
| TC-13 | [PRAC-65](https://your-domain.atlassian.net/browse/PRAC-65) | The missing-rating warning masks the review-text warning when both are invalid | P3 |
| TC-23 | not in Jira yet | Select a star rating using only the keyboard (manual-only) | P3 |
| TC-24 | not in Jira yet | Accept a 3-character Name | P3 |
| TC-25 | not in Jira yet | Accept a 25-character Name | P3 |
| TC-26 | not in Jira yet | Show HTML markup typed into the Name as plain text after submitting, not rendered (pending Open question 7) | P3 |

---

## Test cases

### TC-01 — Submitting a valid name, review text and star rating shows the pending-approval confirmation

| | |
|---|---|
| **ID** | TC-01 |
| **Jira** | [PRAC-53](https://your-domain.atlassian.net/browse/PRAC-53) |
| **Feature** | Product Reviews |
| **Summary** | Submitting a valid name, review text and star rating shows the pending-approval confirmation |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

A green success notification appears at the top right of the page reading
"Thank you for your review. It has been submitted to the webmaster for approval."

---

### TC-02 — A review text shorter than 25 characters is rejected with the length warning

| | |
|---|---|
| **ID** | TC-02 |
| **Jira** | [PRAC-54](https://your-domain.atlassian.net/browse/PRAC-54) |
| **Feature** | Product Reviews |
| **Summary** | A review text shorter than 25 characters is rejected with the length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated QA test review" — 24 characters — in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

1. The red validation message "Review Text must be between 25 and 1000 characters!" appears
   directly beneath the "Your Review" field
2. No success message is shown — the review is not submitted

---

### TC-03 — Submitting with no star rating selected is rejected with the rating warning

| | |
|---|---|
| **ID** | TC-03 |
| **Jira** | [PRAC-55](https://your-domain.atlassian.net/browse/PRAC-55) |
| **Feature** | Product Reviews |
| **Summary** | Submitting with no star rating selected is rejected with the rating warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link), with no star rating selected |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Leave every star rating control unselected
4. Click the "CONTINUE" button

**Expected Result:**

1. A red alert appears beneath the "Write a review" heading reading
   "Warning: Please select a review rating!"
2. No success message is shown — the review is not submitted

---

### TC-04 — A newly submitted review is not shown in the Reviews list or the review count

| | |
|---|---|
| **ID** | TC-04 |
| **Jira** | [PRAC-56](https://your-domain.atlassian.net/browse/PRAC-56) |
| **Feature** | Product Reviews |
| **Summary** | A newly submitted review is not shown in the Reviews list or the review count |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link); the Reviews list currently reads "Be the first to write a review for this product." and the review count reads "0 reviews" |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button
5. Reload the product page
6. Open the "Reviews" tab and read the review list
7. Read the review count shown beside the product's star rating, next to the "Write a review" link

**Expected Result:**

1. After step 4, the notification "Thank you for your review. It has been submitted to the webmaster
   for approval." appears (the submission was accepted — the starting point for this check)
2. After step 6, the Reviews list still reads "Be the first to write a review for this product." — the
   review is held for webmaster approval and is not publicly visible
3. After step 7, the review count still reads "0 reviews"

---

### TC-05 — A review text of exactly 25 characters is accepted

| | |
|---|---|
| **ID** | TC-05 |
| **Jira** | [PRAC-57](https://your-domain.atlassian.net/browse/PRAC-57) |
| **Feature** | Product Reviews |
| **Summary** | A review text of exactly 25 characters is accepted |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated QA test review." — exactly 25 characters — in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success alert "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — 25 characters is inside the stated range, not outside it.

---

### TC-06 — A review text of exactly 1000 characters is accepted

| | |
|---|---|
| **ID** | TC-06 |
| **Jira** | [PRAC-58](https://your-domain.atlassian.net/browse/PRAC-58) |
| **Feature** | Product Reviews |
| **Summary** | A review text of exactly 1000 characters is accepted |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter a review text of exactly 1000 characters, built by repeating
   "Automated test review. " and trimming to length, in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success alert "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — 1000 characters is the inclusive upper limit.

---

### TC-07 — A review text of 1001 characters is rejected with the length warning

| | |
|---|---|
| **ID** | TC-07 |
| **Jira** | [PRAC-59](https://your-domain.atlassian.net/browse/PRAC-59) |
| **Feature** | Product Reviews |
| **Summary** | A review text of 1001 characters is rejected with the length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter the 1001-character review text — "Automated test review. " repeated and cut to the first
   1001 characters (see Test data) — in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

1. The red validation message "Review Text must be between 25 and 1000 characters!" is shown
   beneath the "Your Review" field
2. The "Your Review" field still shows all 1001 characters that were typed — nothing is cut off
   at 1000

---

### TC-08 — An empty Name is rejected with the name length warning

| | |
|---|---|
| **ID** | TC-08 |
| **Jira** | [PRAC-60](https://your-domain.atlassian.net/browse/PRAC-60) |
| **Feature** | Product Reviews |
| **Summary** | An empty Name is rejected with the name length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Leave the "Your Name" field empty
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

1. The red validation message "Review Name must be between 3 and 25 characters!" is shown
   beneath the "Your Name" field
2. No success message is shown — the review is not submitted

---

### TC-09 — Choosing the "0" clear-rating control counts as no rating

| | |
|---|---|
| **ID** | TC-09 |
| **Jira** | [PRAC-61](https://your-domain.atlassian.net/browse/PRAC-61) |
| **Feature** | Product Reviews |
| **Summary** | Choosing the "0" clear-rating control counts as no rating |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the "0" rating control — the clear-stars option shown alongside 1 to 5
4. Click the "CONTINUE" button

**Expected Result:**

The red alert "Warning: Please select a review rating!" is shown — a zero rating is treated
as no rating at all, exactly like leaving the control unselected.

---

### TC-10 — A 1-star rating is accepted

| | |
|---|---|
| **ID** | TC-10 |
| **Jira** | [PRAC-62](https://your-domain.atlassian.net/browse/PRAC-62) |
| **Feature** | Product Reviews |
| **Summary** | A 1-star rating is accepted |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 1-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success alert "Thank you for your review. It has been submitted to the webmaster for
approval." is shown for the 1-star rating.

`TC-10` (1 star), `TC-14` (3 stars) and `TC-15` (5 stars) together cover both ends of the story's
1-to-5 range and its midpoint. Only three of the five ratings are exercised deliberately. Every
accepted submission writes a real, publicly moderated review to a shared practice store, so the
cases take the two boundaries and one interior value rather than all five.

---

### TC-11 — A successful submission clears the name, review text and star rating

| | |
|---|---|
| **ID** | TC-11 |
| **Jira** | [PRAC-63](https://your-domain.atlassian.net/browse/PRAC-63) |
| **Feature** | Product Reviews |
| **Summary** | A successful submission clears the name, review text and star rating |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button and wait for the notification "Thank you for your review. It has
   been submitted to the webmaster for approval."
5. Read the "Your Name" field
6. Read the "Your Review" field
7. Read the star rating controls

**Expected Result:**

1. After step 5, the "Your Name" field is empty
2. After step 6, the "Your Review" field is empty
3. After step 7, no star rating is selected — the form is reset so the same review cannot be submitted twice
   by accident

---

### TC-12 — A 2-character Name is rejected with the name length warning

| | |
|---|---|
| **ID** | TC-12 |
| **Jira** | [PRAC-64](https://your-domain.atlassian.net/browse/PRAC-64) |
| **Feature** | Product Reviews |
| **Summary** | A 2-character Name is rejected with the name length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA" — 2 characters — in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The red validation message "Review Name must be between 3 and 25 characters!" is shown beneath
the "Your Name" field.

`TC-12` (2 characters) and `TC-16` (26 characters) check each side of the 3-to-25 inclusive
limit — a rule no acceptance criterion states.

---

### TC-13 — The missing-rating warning masks the review-text warning when both are invalid

| | |
|---|---|
| **ID** | TC-13 |
| **Jira** | [PRAC-65](https://your-domain.atlassian.net/browse/PRAC-65) |
| **Feature** | Product Reviews |
| **Summary** | The missing-rating warning masks the review-text warning when both are invalid |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Leave the "Your Name" field empty
2. Enter "x" in the "Your Review" field
3. Leave every star rating control unselected
4. Click the "CONTINUE" button

**Expected Result:**

1. Exactly one alert is shown, not three
2. That alert reads "Warning: Please select a review rating!" — the rating check overwrites
   the text check, which overwrites the name check, so a customer with three mistakes is told
   about one and must resubmit to discover the next

---

### TC-14 — A 3-star rating is accepted

| | |
|---|---|
| **ID** | TC-14 |
| **Jira** | not in Jira yet (split from `TC-10` / PRAC-62 on 2026-12-14) |
| **Feature** | Product Reviews |
| **Summary** | A 3-star rating is accepted |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 3-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success alert "Thank you for your review. It has been submitted to the webmaster for
approval." is shown for the 3-star rating.

---

### TC-15 — A 5-star rating is accepted

| | |
|---|---|
| **ID** | TC-15 |
| **Jira** | not in Jira yet (split from `TC-10` / PRAC-62 on 2026-12-14) |
| **Feature** | Product Reviews |
| **Summary** | A 5-star rating is accepted |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success alert "Thank you for your review. It has been submitted to the webmaster for
approval." is shown for the 5-star rating.

Note: duplicates `TC-01` (5 stars, same inputs); may be dropped before publishing, since `TC-01` already covers 5 stars.

---

### TC-16 — A 26-character Name is rejected with the name length warning

| | |
|---|---|
| **ID** | TC-16 |
| **Jira** | not in Jira yet (split from `TC-12` / PRAC-64 on 2026-12-14) |
| **Feature** | Product Reviews |
| **Summary** | A 26-character Name is rejected with the name length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot Automated Name 26ch" — 26 characters — in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The red validation message "Review Name must be between 3 and 25 characters!" is shown beneath
the "Your Name" field.

---

### TC-17 — Submit a review text of 25 spaces

| | |
|---|---|
| **ID** | TC-17 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Submit a review text of 25 spaces |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter 25 space characters, and nothing else, in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

Pending Open question 10 - record: whether the red validation message "Review Text must be
between 25 and 1000 characters!" appears beneath the "Your Review" field, or the success
notification "Thank you for your review. It has been submitted to the webmaster for approval."
appears instead.

---

### TC-18 — Reject an empty review text with the length warning

| | |
|---|---|
| **ID** | TC-18 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Reject an empty review text with the length warning |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Leave the "Your Review" field empty
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

1. The red validation message "Review Text must be between 25 and 1000 characters!" appears
   directly beneath the "Your Review" field
2. No success message is shown — the review is not submitted

---

### TC-19 — Correct a too-short review text and resubmit it successfully

| | |
|---|---|
| **ID** | TC-19 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Correct a too-short review text and resubmit it successfully |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated QA test review" — 24 characters — in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button
5. Type "." at the end of the "Your Review" field so it reads "Automated QA test review." — 25 characters
6. Click the "CONTINUE" button

**Expected Result:**

1. After step 4, the red validation message "Review Text must be between 25 and 1000 characters!"
   appears beneath the "Your Review" field (the starting point for this check)
2. After step 6, the validation message is no longer shown and the notification "Thank you for your
   review. It has been submitted to the webmaster for approval." appears

---

### TC-20 — Submit a review while signed in to a customer account

| | |
|---|---|
| **ID** | TC-20 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Submit a review while signed in to a customer account |
| **Preconditions** | A fresh account was registered at `index.php?route=account/register` with First Name "QA", Last Name "Reviewer", E-Mail `qa.review.<random>@example.com` (new random value per run) and password "QaReview#2026", and the customer is signed in to it; the customer is on the `Apple Cinema 30"` product page (product_id=89) and has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Clear the "Your Name" field
2. Enter "QA Bot" in the "Your Name" field
3. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
4. Select the 5-star rating
5. Click the "CONTINUE" button

**Expected Result:**

The green notification "Thank you for your review. It has been submitted to the webmaster for
approval." appears at the top right of the page — a signed-in (returning) customer can submit a
review, as `AC-01` describes. (Whether anonymous visitors should also be allowed is Open question 8.)

---

### TC-21 — Accept a 25-character review text containing a multibyte character

| | |
|---|---|
| **ID** | TC-21 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Accept a 25-character review text containing a multibyte character |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter "Automated QA tést review." — exactly 25 characters, one of them "é" — in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success notification "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — `AC-02` limits the text in characters, so "é" counts as one character, not
as its two UTF-8 bytes.

---

### TC-22 — Accept a 1000-character review text containing a multibyte character

| | |
|---|---|
| **ID** | TC-22 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Accept a 1000-character review text containing a multibyte character |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot" in the "Your Name" field
2. Enter the 1000-character review text built by repeating "Automated test review. " and
   trimming to length, with its first "e" replaced by "é" so it starts "Automatéd test review. "
   (see Test data), in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success notification "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — the text is 1000 characters (1001 bytes), inside `AC-02`'s inclusive limit.

---

### TC-23 — Select a star rating using only the keyboard (manual-only)

| | |
|---|---|
| **ID** | TC-23 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Select a star rating using only the keyboard (manual-only) |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link), with no star rating selected |

**Steps:**

1. Click in the "Your Name" field (from here on, use only the keyboard)
2. Press Tab until the focus reaches the star rating controls
3. Press the Right Arrow key until the focus is on the 4-star rating control
4. Press Space
5. Read the star rating controls

**Expected Result:**

Pending Open question 12 — the story does not ask for keyboard-only use, so whether this is in
scope (and which keys should work) is not agreed. If the team confirms it is in scope:

1. After step 2, the focus visibly lands on the star rating controls
2. After step 5, the 4-star rating is shown as selected

Manual-only: the rating radios are hidden with `display: none` and painted by their labels (see
Notes from automating), so automation clicks the labels and cannot judge whether the controls
are reachable and visibly focused from the keyboard. Nothing is submitted, so this case writes no
review.

---

### TC-24 — Accept a 3-character Name

| | |
|---|---|
| **ID** | TC-24 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Accept a 3-character Name |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QAB" — 3 characters — in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success notification "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — 3 is the inclusive lower limit the store's own message states ("between 3
and 25 characters"); the rule itself is in no AC (Open question 9).

---

### TC-25 — Accept a 25-character Name

| | |
|---|---|
| **ID** | TC-25 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Accept a 25-character Name |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter "QA Bot Automated Name 25c" — 25 characters — in the "Your Name" field
2. Enter "Automated test review. Please ignore this entry." in the "Your Review" field
3. Select the 5-star rating
4. Click the "CONTINUE" button

**Expected Result:**

The success notification "Thank you for your review. It has been submitted to the webmaster for
approval." is shown — 25 is the inclusive upper limit the store's own message states; the rule
itself is in no AC (Open question 9).

---

### TC-26 — Show HTML markup typed into the Name as plain text after submitting, not rendered (pending Open question 7)

| | |
|---|---|
| **ID** | TC-26 |
| **Jira** | not in Jira yet (added 2026-12-16) |
| **Feature** | Product Reviews |
| **Summary** | Show HTML markup typed into the Name as plain text after submitting, not rendered (pending Open question 7) |
| **Preconditions** | Customer is on the `Apple Cinema 30"` product page (product_id=89), has opened the "Write a review" form in the "Reviews" tab (via the "Write a review" link) |

**Steps:**

1. Enter `"<b>QA</b> Bot"` in the "Your Name" field
2. Enter `"<i>Automated test review</i> please ignore."` in the "Your Review" field
3. Select the 3-star rating
4. Click the "CONTINUE" button
5. Read the "Your Name" field in the "Write a review" form

**Expected Result:**

Pending Open question 7 — this case reads the Name back from the "Your Name" field after a
successful submission, so it relies on the field keeping its value. That is what the live store
did on 2026-12-09, but `TC-11` expects the field to be cleared, and which behaviour is intended is
not agreed. If the team decides the field keeps its value:

1. After step 5, the "Your Name" field shows the literal characters `"<b>QA</b> Bot"` — the tags are
   shown as typed, not applied as bold text, and not stripped.

If the team decides the field is cleared, there is nothing left to read back and this case must
be redesigned; no other read-back point is assumed here.

The "Your Name" field is the only place the input can be shown back: the success notification
does not echo the input, the "Your Review" field is cleared, and the review itself is held for moderation (`TC-04`). How the
stored review renders once approved cannot be checked without the store's admin console and is
out of scope here.

---

## Traceability

```
TC-01 -> AC-01 - happy path, P1
TC-02 -> AC-02 - happy path (the negative the AC describes), P1
TC-03 -> AC-03 - happy path (the negative the AC describes), P1
TC-04 -> AC-01 - state ("submitted for approval" means not yet visible), P1
TC-05 -> AC-02 - boundary (lower limit, inside), P2
TC-06 -> AC-02 - boundary (upper limit, inside), P2
TC-07 -> AC-02 - boundary (upper limit, outside), P2
TC-08 -> inferred (no AC) - negative, required field, P2
TC-09 -> AC-03 - negative (zero rating is no rating), P2
TC-10 -> AC-01 - data variation across the 1-5 range (1 star), P2
TC-14 -> AC-01 - data variation across the 1-5 range (3 stars; split from TC-10 2026-12-14), P2
TC-15 -> AC-01 - data variation across the 1-5 range (5 stars; split from TC-10 2026-12-14), P2
TC-11 -> AC-01 - state (form reset after success), P2
TC-12 -> inferred (no AC) - boundary (2 characters), P3
TC-16 -> inferred (no AC) - boundary (26 characters; split from TC-12 2026-12-14), P3
TC-13 -> inferred (no AC) - error precedence, P3
TC-17 -> AC-02 - edge (whitespace-only text; pending Open question 10; added 2026-12-16), P2
TC-18 -> AC-02 - negative (empty review text; added 2026-12-16), P2
TC-19 -> AC-02 - state / usability (error clears after correcting and resubmitting; added 2026-12-16), P2
TC-20 -> AC-01 - role (signed-in returning customer; added 2026-12-16), P2
TC-21 -> AC-02 - boundary (25 characters with a multibyte character; added 2026-12-16), P2
TC-22 -> AC-02 - boundary (1000 characters with a multibyte character; added 2026-12-16), P2
TC-23 -> inferred (no AC) - non-functional, accessibility, manual-only (pending Open question 12; added 2026-12-16), P3
TC-24 -> inferred (no AC) - boundary (3-character Name, inside; added 2026-12-16), P3
TC-25 -> inferred (no AC) - boundary (25-character Name, inside; added 2026-12-16), P3
TC-26 -> inferred (no AC) - non-functional, security (HTML in the Name not rendered; pending Open question 7; added 2026-12-16), P3
```

Every acceptance criterion is covered by at least one P1 case. TC-08, TC-12, TC-16, TC-13 and
TC-23 to TC-26 have no AC behind them. The Name field's 3-to-25 character rule (TC-08, TC-12,
TC-16, TC-24, TC-25) and the single-alert precedence (TC-13) are real, verified behaviours the
story never describes; keyboard-only rating selection (TC-23) and HTML markup in the Name
(TC-26) are inferred non-functional checks. Raise them with the team as gaps in the acceptance
criteria rather than assuming they are in scope.

`TC-23` is the only manual-only case (keyboard-only rating selection; see its note). The story
does not ask for keyboard-only use, so `TC-23` is pending Open question 12. Reviewer moderation — an admin approving a pending review so it
becomes publicly visible — is out of this story's scope and would need the store's admin
console, so it is deliberately not covered.

## Open questions for the team

Questions 1–5 were **answered on 2026-09-11** by inspecting the live product page markup and
exercising the review endpoint directly. The answers are recorded under each question;
questions 1, 2 and 3 still need a decision from the team, because the AC as written cannot be
followed on the live store.
*2026-12-14:* questions 1 and 2 are now resolved — the live store matches AC-01 (see their
notes); question 3 still needs a decision for the rating message.

1. *(resolved 2026-12-14)* **There is no "Write a Review" tab.** AC-01's Given
   assumes one. On the live store the review form is an inline block in the product page body,
   headed "Write a review", below the buy box. A separate "Reviews" tab exists, but it only
   lists already-approved reviews — it holds no form. Either the AC is corrected to the inline
   form, or the tab is still to be built.
   *Live store 2026-12-09:* the form now sits **inside the "Reviews" tab** (tab label
   "Reviews (0)"), opened by the "Write a review" link beside the review count — close to
   AC-01's Given. The cases were updated to open it that way.
   *Resolved 2026-12-14:* no decision is needed any more — the live store (verified 2026-12-09,
   `TC-01` passed in `TestRuns/PRAC-4/20261209-revised/`) matches AC-01's Given, and every case
   now opens the form from the "Reviews" tab.
2. *(resolved 2026-12-14)* **The submit button is labelled "Write Review", not
   "Continue".** AC-01's When says the customer "clicks Continue". No control called
   "Continue" exists anywhere on the review form. The cases above use the real label.
   *Live store 2026-12-09:* the button is now labelled "Continue" (rendered "CONTINUE"),
   matching AC-01; the cases were updated.
   *Resolved 2026-12-14:* the live label matches AC-01's "clicks Continue" (verified 2026-12-09),
   so no decision is needed; every case now clicks "CONTINUE".
3. *(answered — decision still needed)* **Validation is a single page-level alert, not a field
   validation error.** AC-02 says "the system displays a field validation error". In fact one
   red alert is inserted beneath the "Write a review" heading, and any previous alert is
   removed first — so only ever one message is visible, attached to the form rather than to
   the offending field. AC-03's "explicit validation warning" does match what happens.
   *Live store 2026-12-09:* validation is now **per field**, matching AC-02: each message is
   shown in red beneath its own field, without the "Warning:" prefix (e.g. "Review Text must
   be between 25 and 1000 characters!"). `TC-02`, `TC-07`, `TC-08`, `TC-12` and `TC-16` (split
   from `TC-12` on 2026-12-14) were updated.
   A missing rating now produces **no message at all** (PRAC-102), so `TC-03` and `TC-13`
   were left unchanged; once PRAC-102 is fixed, re-check the rating message's wording and
   placement, and whether the single-message precedence `TC-13` describes still applies now
   that each field shows its own error.
4. *(answered)* **The review range is 25 to 1000 characters inclusive**, exactly as AC-02
   states: 24 and 1001 are rejected, 25 and 1000 are accepted. The exact message is
   "Warning: Review Text must be between 25 and 1000 characters!".
   *Live store 2026-12-09 (noted 2026-12-14):* the 25-to-1000 range is unchanged (`TC-02`,
   `TC-05`, `TC-06`, `TC-07` passed in `TestRuns/PRAC-4/20261209-revised/`), but the message no
   longer has the "Warning:" prefix — it reads "Review Text must be between 25 and 1000
   characters!" beneath the "Your Review" field (see Open question 3).
5. *(answered)* **Reviews are held for approval and never appear immediately**, confirming the
   success text. After a successful submission the Reviews list still reads "There are no
   reviews for this product." and the count still reads "0 reviews". TC-04 asserts this
   instead of asserting the review is visible.
   *Live store 2026-12-09:* still held for approval; the empty list now reads "Be the first to
   write a review for this product." (`TC-04` updated), and the count still reads "0 reviews".
6. *(open — raised 2026-12-09)* **The "0" clear-rating control no longer exists.** The rating
   is now five plain radios, 1 to 5, with no "0" option, so `TC-09` cannot be performed as
   written. Leaving all five unselected is already `TC-03`; there is no other way to submit a
   zero rating from the page. The team should decide whether `TC-09` is retired or kept for a
   future clear-rating control. `TC-09` is left unchanged until then.
7. *(open — raised 2026-12-09)* **After a successful submission the "Your Name" field keeps
   its value.** Review text and rating are cleared, but the name stays (the page script only
   resets the text and the radios). No AC requires a reset, so this may be intended. `TC-11`
   still expects all three fields to be cleared and is left unchanged until the team decides.
   `TC-26` (added 2026-12-16) reads its HTML Name back from that field after submitting, so it
   relies on the field keeping its value and is pending this decision too.
8. *(open — raised 2026-12-16)* **Who may write a review?** The story says "a verified or
   returning customer", but the form is shown to anonymous visitors and accepts their reviews
   (see Defects to raise separately, item 2). Should anonymous visitors be blocked, should only
   signed-in customers be allowed, and does "verified" mean a customer who bought the product?
   `TC-20` covers a signed-in customer; no case asserts that an anonymous visitor is refused
   until this is decided.
9. *(open — raised 2026-12-16)* **The Name field is not in any AC.** The live store requires a
   Name of 3 to 25 characters ("Review Name must be between 3 and 25 characters!"), but no
   acceptance criterion mentions the field, that it is required, or its limits. Should the AC
   be extended to state the rule? `TC-08`, `TC-12`, `TC-16`, `TC-24` and `TC-25` test it as
   inferred behaviour meanwhile.
10. *(open — raised 2026-12-16)* **Does whitespace count toward the 25 characters?** `AC-02`
    counts characters but does not say whether leading/trailing or whitespace-only text counts.
    Should a review of 25 spaces be accepted or rejected with "Review Text must be between 25
    and 1000 characters!"? `TC-17` records what the store does until this is decided.
11. *(open — raised 2026-12-16)* **May one customer review the same product more than once?**
    No AC says. The form currently accepts repeated submissions (Defects to raise separately,
    item 2). No case was written for this until the team decides the expected behaviour.
12. *(open — raised 2026-12-16)* **Is keyboard-only use of the review form in scope?** The story
    and its ACs say nothing about keyboard access, and the rating radios are hidden
    (`display: none`) and painted by their labels, so they may not be reachable with Tab at all.
    Should a customer be able to pick a star rating with the keyboard alone, and with which keys
    (Tab, arrow keys, Space)? `TC-23` is kept as inferred and pending this decision.

## Notes from verifying these cases

- **Verification used the real endpoint, `index.php?route=product/product/write&product_id=89`.**
  Every invalid combination was probed, which writes nothing. One valid submission was made to
  confirm the exact success string; its text was obviously test-generated and inoffensive, and
  it is sitting unapproved like any other.
- **The rating controls are radio inputs `name="rating"` with values 5, 4, 3, 2, 1 and 0.** The
  element ids carry a page-builder entry number (`rating-5-216860`) that is not stable across
  products, so any automation must locate them by name and value, never by id.
  *Stale (noted 2026-12-14):* since 2026-12-09 the rating is five radios, 1 to 5, with no "0"
  value — see Open question 6.
- **The Name field is not validated in the browser at all** — no `maxlength`, no `required`.
  Every rule above is enforced only by the server, which means the messages can only be seen
  after a round trip, and the form cannot be pre-validated as the customer types.

## Notes from automating these cases

- **The product detail page was already modelled by `ProductOptionsPage` for PRAC-3**, so the
  review form was added to it rather than to a second product-detail page object. The
  scenarios also reuse PRAC-3's existing `user navigates to the "..." product page` step
  verbatim instead of adding a near-duplicate binding.
- **The star rating radios cannot be clicked.** The theme sets
  `.start-form-check > input { display: none }` and paints each star with the `<label>` that
  follows it, so `SelectStarRating` reads the input's id and clicks its label instead.
  "Leaving the rating unselected" likewise has to unset the inputs through the DOM, because a
  hidden control cannot be cleared by clicking.
- **The review list is in an inactive tab pane.** Selenium reads no text from a hidden
  element, so `GetReviewListText` opens the "Reviews" tab before reading — which is also what
  the tester in TC-04 does.
- **Every accepted scenario writes a real review to the shared store.** Of `TC-01` to `TC-16`
  (the cases written before 2026-12-16), eight submit successfully (`TC-01`, `TC-04`, `TC-05`,
  `TC-06`, `TC-10`, `TC-11`, `TC-14` and `TC-15`), so one run of them leaves eight reviews in the
  webmaster's moderation queue. That is the main reason the ratings are covered by three cases —
  `TC-10` (1 star), `TC-14` (3 stars) and `TC-15` (5 stars) — rather than all five. The cases
  added on 2026-12-16 are not automated yet; once they are, `TC-19` to `TC-22` and `TC-24` to
  `TC-26` (and `TC-17`, depending on Open question 10) each add one more review to the queue.
- **The scenarios have not been run.** `dotnet build` regenerates the Gherkin and compiles the
  bindings, but it cannot tell an unbound step from a bound one. Each of the 24 distinct step
  lines was checked against the binding set and resolves to exactly one definition; that is
  static proof the steps bind, not proof the assertions pass.

## Defects to raise separately

These were found while verifying the cases above. They are not test cases — they are product
problems the story's AC does not cover.

1. **A customer with several mistakes is told about only one, in the wrong order.** The server
   overwrites its own error variable — name, then text, then rating — and the page shows a
   single alert. A customer who leaves the name blank, types a two-word review and forgets the
   stars is told only "Please select a review rating!", fixes it, and is then told about the
   text, and only then about the name. Three round trips for one form. TC-13 pins the current
   behaviour; the fix is to return all failing fields at once.
2. **The review form accepts submissions from anyone, with no rate limit and no identity
   check.** The story says "verified or returning customer", but the form is shown to
   anonymous visitors and the endpoint accepts a bare POST with no session, no login and no
   CAPTCHA. Nothing stops the same review being posted repeatedly. Approval moderation is the
   only control, which makes the webmaster queue the rate limiter.

## Revision 2026-12-09

The store was re-themed (OpenCart 4 style) after these cases were written; the 2026-12-08
execution (`TestRuns/PRAC-4/20261208-174905/`) found the drift. Re-run:
`TestRuns/PRAC-4/20261209-revised/`.

Changed:

- `TC-01` — form opened from the "Reviews" tab, button "CONTINUE", success shown as a notification at the top right.
- `TC-02` — form/button as above; length error is now a field message beneath "Your Review" without "Warning:" (matches AC-02).
- `TC-04` — empty Reviews list text is now "Be the first to write a review for this product."; review count read beside the product rating.
- `TC-05` — form opened from the "Reviews" tab, button "CONTINUE".
- `TC-06` — form opened from the "Reviews" tab, button "CONTINUE".
- `TC-07` — form/button as above; length error is a field message beneath "Your Review".
- `TC-08` — form/button as above; name error is a field message beneath "Your Name".
- `TC-10` — form opened from the "Reviews" tab, button "CONTINUE".
- `TC-12` — form/button as above; name error is a field message beneath "Your Name".

Left unchanged:

- `TC-03` — blocked by PRAC-102 (no message when no rating is chosen); expectation kept.
- `TC-13` — blocked by PRAC-102; expectation kept (see Open question 3).
- `TC-09` — the "0" control was removed with no live equivalent; see Open question 6.
- `TC-11` — "Your Name" is not cleared after success; team decision pending, see Open question 7.

## Revision 2026-12-14

Review fixes; no new live run. Sources: `TestRuns/PRAC-4/20261209-revised/report.md` and
`plan.json`, `TestRuns/PRAC-4/20261208-174905/` re-runs, the Open questions' live notes.

Changed:

- Header note — the held-for-approval check is `TC-04`, not `TC-12`.
- Test data — added the exact 1001-character text (`TC-07`), `QA` (`TC-12`), `QA Bot Automated Name 26ch` (`TC-16`), `x` (`TC-13`) and `0 reviews` (`TC-04`).
- `TC-03` — precondition now opens the form from the "Reviews" tab and step 4 clicks "CONTINUE" (the "Write Review" button and inline form no longer exist, Open questions 1–2). Expectation kept — blocked by PRAC-102 / Open question 3.
- `TC-04` — step 1 ("Submit a valid review as in `TC-01`…") spelled out as steps 1–4; the success notification is expected result 1. Precondition adds the "0 reviews" count. Lists/count expectations unchanged.
- `TC-07` — step 2 states the exact 1001-character input; expected result 2 rewritten as observable ("the field still shows all 1001 characters"), replacing the internals (maximum length attribute, server rejection).
- `TC-09` — precondition and button as in `TC-03`. Expectation kept — the "0" control is still missing (Open question 6).
- `TC-10` — split: now the 1-star rating only; the 3-star and 5-star values moved to new `TC-14` and `TC-15`. Summary changed to "A 1-star rating is accepted".
- `TC-11` — precondition no longer refers to `TC-01`; the submission is spelled out as steps 1–4. Expectation kept (Open question 7).
- `TC-12` — split: now the 2-character name "QA" only; the 26-character name moved to new `TC-16`. Summary changed to "A 2-character Name is rejected with the name length warning".
- `TC-13` — precondition and button as in `TC-03`. Expectation kept — blocked by PRAC-102 / Open question 3.
- Open questions 1 and 2 — marked resolved (the live store matches AC-01 since 2026-12-09). Open question 4 — dated live note: no "Warning:" prefix any more.
- Notes from verifying — the "5…0" rating values marked stale (Open question 6).
- Index and Traceability — new ids added; P1 rows already come first.
- Notes from automating — the stale 4th bullet ("Six of the thirteen scenarios", "TC-10 covers 1, 3 and 5") rewritten for 16 cases: eight submit successfully (`TC-01`, `TC-04`, `TC-05`, `TC-06`, `TC-10`, `TC-11`, `TC-14`, `TC-15`); ratings are `TC-10` = 1 star, `TC-14` = 3, `TC-15` = 5.
- Open question 3 — live note now lists `TC-16` next to `TC-12` among the updated cases.
- `TC-15` — added a note that it duplicates `TC-01` (5 stars, same inputs) and may be dropped before publishing; case kept, id unchanged.

Added (not in Jira yet):

- `TC-14` — A 3-star rating is accepted (P2, `AC-01`).
- `TC-15` — A 5-star rating is accepted (P2, `AC-01`).
- `TC-16` — A 26-character Name is rejected with the name length warning (P3, inferred).

Needs a live check: none — every input and result above comes from the 2026-12-08 / 2026-12-09 runs.

## Revision 2026-12-16

Source: coverage audit (story-coverage-reviewer), 2026-12-16. No live run; no existing case was
renumbered or changed.

Added (not in Jira yet, not yet automated — no SpecFlow scenario exists for any of them):

- `TC-17` — Submit a review text of 25 spaces (P2, `AC-02`, edge; expected result pending Open question 10).
- `TC-18` — Reject an empty review text with the length warning (P2, `AC-02`, negative).
- `TC-19` — Correct a too-short review text and resubmit it successfully (P2, `AC-02`, state / usability).
- `TC-20` — Submit a review while signed in to a customer account (P2, `AC-01`, role).
- `TC-21` — Accept a 25-character review text containing a multibyte character (P2, `AC-02`, boundary).
- `TC-22` — Accept a 1000-character review text containing a multibyte character (P2, `AC-02`, boundary). The audit's multibyte item was split in two, one value per case.
- `TC-23` — Select a star rating using only the keyboard (P3, inferred, accessibility, manual-only).
- `TC-24` — Accept a 3-character Name (P3, inferred, boundary).
- `TC-25` — Accept a 25-character Name (P3, inferred, boundary). The audit's Name-boundary item was split in two, one value per case.
- `TC-26` — Show HTML markup in the Name and review text as plain text, not rendered (P3, inferred, security). (superseded by Review fixes below)

New open questions: 8 (who may review: "verified or returning customer" vs the anonymous form),
9 (Name field required and its 3-25 limit are in no AC), 10 (whether whitespace counts toward the
25 characters), 11 (whether one customer may review the same product more than once), 12 (whether
keyboard-only use of the review form is in scope).

Other changes:

- Test data — new values for `TC-17` to `TC-26`, all marked "needs a live check".
- Index, Traceability and header case count (16 → 26) updated.
- Traceability note — "No case here is manual-only" replaced: `TC-23` is manual-only.
- Review fixes (test-case-reviewer, 2026-12-16): header count restated as "26 (18 from AC, 8 inferred)"; `TC-20` step 1 split into "Clear" and "Enter" (now 5 steps); `TC-23` steps split into one action each with exact keys, and the case marked pending new Open question 12 (keyboard-only use is not in the story; still inferred); `TC-26` now reads back one place only, the "Your Name" field (summary narrowed to the Name, "no browser dialog" dropped, test-data row split); "Notes from automating" no longer says "Eight of the sixteen cases" and now counts the 2026-12-16 cases (including `TC-20`), which supersedes the "Not updated" note below. Re-review fixes (2026-12-16): `TC-26` marked pending Open question 7 (it reads the Name back from a field `TC-11` expects to be cleared) in its summary, expected result, Index and Traceability, and Open question 7 now names it; Traceability note now lists `TC-23` to `TC-26` among the cases with no AC; `TC-23` Index summary made identical to its case summary; `QA Bot` test-data row now names the cases that use it; "New open questions" now lists 8 to 12; the superseded "Not updated" note struck through.

Skipped: no case was written for Open question 11 (repeat reviews) or for refusing an anonymous
visitor (Open question 8), because the expected behaviour cannot be specified until the team
answers. No audit item duplicated an existing case.

~~Not updated: "Notes from automating" still describes the 16 automated-era cases; the new cases add
more accepted submissions (`TC-19` to `TC-22`, `TC-24` to `TC-26`, and `TC-17` depending on Open
question 10), each of which writes a review to the shared store's moderation queue.~~ (superseded
by Review fixes above: "Notes from automating" now counts these cases.)

Recommendation (no change made): `TC-15` (5 stars) has no SpecFlow scenario — the `TC-10` / `TC-14`
outline covers ratings 1 and 3 only — and duplicates `TC-01`. Retire `TC-15`, or add the `@TC-15`
tag to the scenario that covers 5 stars (`TC-01`'s), so the ids stay in sync.
