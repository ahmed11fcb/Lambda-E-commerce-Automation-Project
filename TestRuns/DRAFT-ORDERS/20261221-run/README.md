# Run 2026-12-21: Orders & Returns test cases (TestCases/DRAFT-ORDERS-1..5)

Site https://ecommerce-playground.lambdatest.io/ · Chrome 159 headed, viewport 1536×770 · made-up
`qa.orders.<n>@example.com` accounts · 27 cash-on-delivery iMac orders placed on the demo store.
Plans were generated with `gen_orders_plans.py` (step text copied from the case files).

| File | Cases | Passed | Failed | Not run |
|---|---|---|---|---|
| [ORDERS-1](ORDERS-1/report.md) Order history | 10 | 8 | 1 | 1 |
| [ORDERS-2](ORDERS-2/report.md) Order details | 11 | 9 | 0 | 2 |
| [ORDERS-3](ORDERS-3/report.md) Return from an order | 13 | 9 | 0 | 4 |
| [ORDERS-4](ORDERS-4/report.md) Guest return | 17 | 10 | 2 | 5 |
| [ORDERS-5](ORDERS-5/report.md) Track returns | 7 | 1 | 2 | 4 |
| **Total** | **58** | **37** | **5** | **16** |

Failures:
- ORDERS-1 `TC-06`: header "My Orders" signs the customer out (same defect as PRAC-111).
- ORDERS-4 `TC-09`, `TC-10`: 2-character Product Name / Product Code accepted despite the "greater than 3" messages (new finding).
- ORDERS-5 `TC-01` (PRAC-111 comment draft) and `TC-02` (draft BUG-02): known.

Not run: 12 wait on open questions; 4 need a value the runner can't carry between pages (`customer_token`) or a page that can't be reached.
