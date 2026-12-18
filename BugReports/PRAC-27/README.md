# Bugs found while testing PRAC-27

Found on 2026-12-17 by reproducing the PRAC-27 `TC-08` result and the E2E journeys' open questions (`TestCases/E2E-test-cases.md` Open questions 3 and 4). Evidence is in `TestRuns/PRAC-27/20261217-bug-repro/`:
- `report.md`, `plan.json`, and one folder per case;
- second pass in `rerun/`;
- decisive files copied as `BUG-NN-*`.

The run was headed Chrome 159, viewport 1536×770. Neither bug is in Jira yet: the Jira connector was unavailable, so the duplicate search in Jira was not run. The check against `BugReports/` found no duplicate.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| Draft BUG-01 | [Header: "My account" menu has no Logout for a signed-in shopper (shows Login / Register)](BUG-01-header-account-menu-shows-login-when-signed-in.md) | Medium | P2 | Draft (not in Jira) | PRAC-27 · `TC-08` (no sub-task) · related to PRAC-111 |
| Draft BUG-02 | [Checkout: MacBook cannot be ordered, Payment Method shows "No Payment options are available. Please contact us for assistance!"](BUG-02-macbook-checkout-no-payment-method.md) | High | P2 | Draft (not in Jira), `needs-product-decision` | PRAC-27 · `E2E-TC-01`, `E2E-TC-02` (E2E Open question 3) |

Not filed:
- **Shipping $8.00 in the chooser but $5.00 in the order summary** (E2E Open question 4). Reproduced, but the figures agree with each other once tax is counted, so it is not a defect. Guest, United Kingdom address, "Flat Shipping Rate - $8.00", "Cash On Delivery":

  | Order-summary row | iMac × 1 (`BUG-C1/`) | iMac × 2 (`rerun/BUG-C2/`) |
  |---|---|---|
  | line | 1 iMac $170.00 | 2 iMac $338.00 (PRAC-106, not refiled) |
  | Sub-Total: | $140.00 | $280.00 |
  | Flat Shipping Rate: | $5.00 | $5.00 |
  | Eco Tax (-2.00): | $4.00 | $6.00 |
  | VAT (20%): | $29.00 | $57.00 |
  | Total: | $178.00 | $348.00 |

  How the rows fit together:
  - The summary lists shipping before tax, $5.00. Shipping carries the same taxes as the products: Eco Tax $2.00 and VAT $1.00.
  - Eco Tax = $2.00 per item + $2.00 on shipping. VAT = 20% of the Sub-Total + $1.00 on shipping.
  - So the shipping price with tax is $5.00 + $2.00 + $1.00 = $8.00, the price the chooser shows.
  - Total = Sub-Total + shipping + Eco Tax + VAT ($280 + $5 + $6 + $57 = $348), which is the iMac price with tax ($170 × 2) plus $8.00.
  - Whether the method label should show the price with tax while the summary shows it before tax is a display choice for the team. It is left on E2E Open question 4 as unverified, not filed.
- **Test problems, not product bugs.**
  - First-pass `BUG-C2` errored: the shipping dialog's "Continue" was clicked before the dialog had loaded. In `rerun/` it passed with waits.
  - First-pass `BUG-A2` opened `route=account/login` directly, without a `customer_token`, which ends the session (PRAC-111 behaviour). `rerun/BUG-A3` checks the sign-in state through a token link instead.
