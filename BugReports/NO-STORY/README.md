# Bugs not tied to a PRAC story yet

Found on 2026-12-18 while exploring the Blog and Specials areas, which no PRAC story covers yet. When
a story is created for them (the draft "Specials & Promotions" Epic owns BUG-02), link the bug to it
with "Relates". Evidence is in `TestRuns/NO-STORY/20261218-bug-repro/`:
- `report.md`, `plan.json`, and one folder per case;
- product-page captures for BUG-02 in `prices/` (`plan-prices.json`);
- decisive files copied as `BUG-NN-*`.

The run was headed Chrome 159, viewport 1536×770. Neither bug is in Jira yet: the Jira connector was
unavailable, so the duplicate search in Jira was not run. The check against `BugReports/` found no
duplicate.

| Bug ID | Title | Severity | Priority | Status | Related |
|---|---|---|---|---|---|
| Draft BUG-01 | [Header navigation: "Blog" link opens the "About Us" information page instead of a blog](BUG-01-header-blog-link-opens-empty-about-us.md) | Medium | P3 | Draft (not in Jira), `needs-product-decision` | No story · PRAC-1 `TC-06` uses the link (not affected) |
| Draft BUG-02 | [Home page deals: cart charges the regular price, not the sale price shown on "Deals of the Day" and "Featured" tiles](BUG-02-deal-prices-are-ex-tax-not-charged.md) | High | P2 | Draft (not in Jira) | No story (draft Specials & Promotions Epic) · related to PRAC-99 |

Not filed:
- **Banner coupon "SAVE60" rejected** ("Warning: Coupon is either invalid, expired or reached its
  usage limit!"). It was tried only on an iMac, and the banner limits the offer to "Smartbuy Mobile
  Accessories, Small Appliances, Automotive Accessories & more", so it may simply not qualify. Left as
  "Needs verification" in the draft coupon story.
- **Blank information pages** (About Us, Privacy Policy, Terms & Conditions, Delivery Information:
  `information_id` 3–6). Seen while exploring; not reproduced on their own yet, so not filed. A separate
  bug from BUG-01, which is only about where the "Blog" link points.
