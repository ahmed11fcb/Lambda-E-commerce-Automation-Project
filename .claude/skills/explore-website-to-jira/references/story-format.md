# PRAC user-story format

Reverse-engineered from PRAC-1..4 as `mcp-atlassian` returns them (ADF → Markdown). Match it so new
Stories read like the old ones.

## Story shape

```
As a <role>, I want <capability>, So that <benefit>.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|<precondition / starting state>|<the action the user takes>|<the observable outcome>|
|`AC-02`|...|...|...|
```

- **One sentence, three comma-separated clauses**: capital A, capital S on "So", final period, no
  blank line inside.
- **Heading**: reuse one of the three existing styles — `Acceptance criteria : ` (PRAC-1),
  `#### Acceptance Criteria` (PRAC-2), plain `Acceptance Criteria` (PRAC-3/4). Don't invent a fourth.
- **No `|---|` divider row** in PRAC-1..4 — leave it out. API-created issues may come back with one
  inserted; that's fine, don't fight it.
- **Header cells bold** (`**ID**` etc.); Given/When/Then data cells plain.
- **ID cells: plain backticks only** — `` `AC-01` ``, never `**AC-01**` or `` **`AC-01`** ``. Verified on
  this instance: bare or bold `AC-01` is auto-linkified into a dead `/browse/AC-01` link (Jira's
  smart-link regex doesn't check existence). PRAC-1..4's bold IDs survived only due to how they
  were authored — backticks are the safe form for new ones.
- **3–4 AC rows** in existing stories (3–5 allowed): one happy path, then negative/empty/edge cases
  actually observed. Don't pad.
- **Uncertain behaviour flagged inline, italic, in parentheses, at the end of the Then cell** — as
  PRAC-3's AC-04: *"(Needs verification: Whether out-of-stock allows backorder or blocks cart
  addition completely)"*.
- **Re-read the first created Story** (`jira_get_issue`). If an ID became a link,
  `jira_update_issue` the description with that cell as bare `` `AC-NN` `` and nothing else.

## Epics

No PRAC Epic exists to copy — this is a decision: a 2–5 word feature-area name
(`Shopping Cart & Checkout`, not `Update cart quantity`) and one paragraph on what the area covers
and why it matters to a shopper. No AC table.

## Worked example (calibration only — don't reuse verbatim)

```
As a shopper, I want to update the quantity of an item already in my cart, So that I can
adjust my order without removing and re-adding the product.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The shopper has at least one item in the cart and is viewing the cart page|The shopper changes the quantity field for an item and clicks "Update"|The line total and cart total recalculate to reflect the new quantity.|
|`AC-02`|The shopper is viewing the cart page|The shopper sets an item's quantity to 0 and clicks "Update"|The item is removed from the cart and the cart total updates accordingly.|
|`AC-03`|The shopper enters a quantity greater than the product's available stock|The shopper clicks "Update"|The system caps the quantity at the available stock and shows a message explaining why. *(Needs verification: exact wording of the stock-limit message)*.|
```
