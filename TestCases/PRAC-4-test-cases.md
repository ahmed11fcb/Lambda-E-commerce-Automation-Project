# PRAC-4 — Submit Product Review with Star Rating

| | |
|---|---|
| Story | [PRAC-4](https://your-domain.atlassian.net/browse/PRAC-4) — Submit Product Review with Star Rating |
| Status | To Do |
| Priority | Medium |
| Feature | Product Reviews |
| Epic | [PRAC-23](https://your-domain.atlassian.net/browse/PRAC-23) — Product Detail & Reviews |
| Application under test | https://ecommerce-playground.lambdatest.io/ |
| Cases | 16 (3 from AC, 10 added, 3 split on 2026-12-14 — `TC-14`, `TC-15`, `TC-16` not in Jira yet) |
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
| `QA Bot` | the Name value for every valid case (6 characters, inside the 3–25 rule) | verified |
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
| TC-12 | [PRAC-64](https://your-domain.atlassian.net/browse/PRAC-64) | A 2-character Name is rejected with the name length warning | P3 |
| TC-16 | not in Jira yet | A 26-character Name is rejected with the name length warning | P3 |
| TC-13 | [PRAC-65](https://your-domain.atlassian.net/browse/PRAC-65) | The missing-rating warning masks the review-text warning when both are invalid | P3 |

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
```

Every acceptance criterion is covered by at least one P1 case. TC-08, TC-12, TC-16 and TC-13 have no
AC behind them — the Name field's 3-to-25 character rule and the single-alert precedence are
real, verified behaviours the story never describes, so raise them with the team as gaps in
the acceptance criteria rather than assuming they are in scope.

No case here is manual-only. Reviewer moderation — an admin approving a pending review so it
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
- **Every accepted scenario writes a real review to the shared store.** Eight of the sixteen
  cases submit successfully (`TC-01`, `TC-04`, `TC-05`, `TC-06`, `TC-10`, `TC-11`, `TC-14` and
  `TC-15`), so one full run leaves eight reviews in the webmaster's moderation queue. That is
  the main reason the ratings are covered by three cases — `TC-10` (1 star), `TC-14` (3 stars)
  and `TC-15` (5 stars) — rather than all five.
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
