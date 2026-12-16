# Bugs found while testing PRAC-28

Reproduced 2026-12-08 — evidence run: `TestRuns/PRAC-28/20261208-174905/` (bug repro in `repro/BUG-01/` and `repro/BUG-02/`, exploratory probe in `probe/P-01/`); re-confirmed in `TestRuns/PRAC-28/20261209-revised/`.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| [PRAC-108](https://your-domain.atlassian.net/browse/PRAC-108) | [Account registration: Register Account form has no Telephone field, so phone number and country-code validation are missing](BUG-01-register-form-missing-telephone-field.md) | High | P2 | To Do | PRAC-28 · `TC-03`, `TC-08` (no sub-tasks) · PRAC-109 |
| [PRAC-109](https://your-domain.atlassian.net/browse/PRAC-109) | [Account registration: Register Account form has no Password Confirm field, so a mistyped password is not caught](BUG-02-register-form-missing-password-confirm-field.md) | Medium | P2 | To Do | PRAC-28 · `TC-10`, `TC-11` (no sub-tasks) · PRAC-108 |

The team decided to keep Telephone and Password Confirm in the PRAC-28 cases, so every case that fills either field is expected to fail until these bugs are fixed.
