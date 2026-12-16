# Bugs found while testing PRAC-3

Reproduced 2026-12-08 — evidence run: `TestRuns/PRAC-3/20261208-174905/bug-repro/` (report.md, one folder per bug `BUG-01` … `BUG-05` with screenshots, video, console/network logs; supporting runs in `supplemental/` and `supplemental-rerun/`; renamed Jira copies in `jira-attachments/`). Chrome 158 headless, viewport 1348x748 — headed reproduction still to do.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-98](https://your-domain.atlassian.net/browse/PRAC-98) | [Product options: main product price does not change when a Size option with a surcharge or reduction is selected](BUG-01-price-not-updated-on-option-change.md) | Medium | P2 | To Do | PRAC-3 · `TC-03` PRAC-44 · `TC-07` PRAC-48 · `TC-08` PRAC-49 · `TC-09` PRAC-50 · PRAC-99 |
| [PRAC-99](https://your-domain.atlassian.net/browse/PRAC-99) | [Product options: Size option labels show surcharges $2.00 higher than the amount charged in the cart](BUG-02-option-label-surcharge-mismatch.md) | High | P2 | To Do | PRAC-3 · `TC-03` PRAC-44 · `TC-07` PRAC-48 · `TC-08` PRAC-49 · `TC-10` PRAC-51 · PRAC-98 |
| Draft BUG-03 | [Shopping cart: line Total is $2.00 less than quantity × unit price for a product with a selected option](BUG-03-cart-line-total-wrong.md) | Medium | P3 | Duplicate of PRAC-106, not filed | PRAC-3 · `TC-10` PRAC-51 · PRAC-106 (PRAC-26) |
| [PRAC-100](https://your-domain.atlassian.net/browse/PRAC-100) | [Product page: out-of-stock product shows no out-of-stock badge and its Add to Cart button is neither disabled nor flagged](BUG-04-out-of-stock-no-badge-add-to-cart-enabled.md) | Medium | P3 | To Do | PRAC-3 · `TC-04` PRAC-45 · `TC-05` PRAC-46 · `TC-12`, `TC-13` (not in Jira yet) · Open question 4 |
| [PRAC-101](https://your-domain.atlassian.net/browse/PRAC-101) | [Product page: quantity field accepts non-numeric text such as "abc"](BUG-05-quantity-accepts-letters.md) | Low | P4 | To Do | PRAC-3 · `TC-11` PRAC-52 |

Not filed (recorded under "Defects to raise separately" in `TestCases/PRAC-3-test-cases.md`):
- `Apple Cinema 30"` product_id=42 has an empty required "Size" dropdown and can never be bought.
- Quantity is not validated on the server (0, -1, "abc" accepted on add); PRAC-101 covers only the browser-side field.
