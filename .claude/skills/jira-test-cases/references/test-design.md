# Deriving test cases from a user story

Every AC gets at least one case — the floor, not the ceiling; most defects live in what the AC
didn't say. Map Given → Preconditions (if it assumes nothing, name the start page), When → Steps,
Then → Expected Result (what the user can see, not internal state).

## Checklist — add a case only where the story makes it possible

(A search-box story needs no permissions test; a checkout story might.)

**Negative / error** — required input empty; input matching nothing; invalid format (letters in a
quantity, malformed email); action in the wrong state (checkout with empty cart).

**Boundary** — min/max length; zero, one, max quantity; just inside/outside each stated limit;
pagination: first page, last page, exactly one page.

**Data variation** — one case per value (collapse into a `Scenario Outline` only later, at
automation): categories, currencies, product types, roles; case sensitivity, leading/trailing
whitespace; special and non-ASCII characters.

**State and persistence** — survives a refresh? navigating away and back? same on a second run?

**Cross-cutting, only when the story calls for it** — browsers (`testingEnv.json` switches
Chrome/Firefox), responsive/mobile, keyboard-only, screen-reader labels.

## Prioritise

- **P1** — core happy path, and any criterion whose failure blocks the user.
- **P2** — common negative paths, main data variations.
- **P3** — edge cases, cosmetic checks, rare combinations.

Order P1 first. Priority goes in the index and Traceability list, not a block field. Say which
cases are manual-only and why (real payment card, admin console) — legitimate, not a gap.

## Case quality

- **One thing per case** — a case checking header *and* count *and* URL is useless when it fails.
- **No UI mechanics** — `Enter "Dell" in the search box`, not `Click the element with id search-btn`.
- **Exact values** — `"Dell"`, `"No products were found that matched your criteria."`; never "a valid keyword".
- **Independent** — own preconditions; never depends on another case running first.
- **Deterministic** — no dependence on today's date, stock that may run out, or data another case created.
- **Consistent wording** for the same action across cases — readable, and lets automation reuse
  bindings instead of inventing near-duplicates.
