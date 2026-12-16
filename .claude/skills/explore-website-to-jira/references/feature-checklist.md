# Storefront feature checklist

A prompt, not a form: visit areas that exist, skip those that don't, add ones this list misses
(subscriptions, configurator, seller panel). The goal is not to stop after the homepage.

| Feature area | What to try |
|---|---|
| Navigation & categories | Category menu, drill into a subcategory, breadcrumbs |
| Product search | Known term, empty term, no-match term, partial term; category-scoped search |
| Listing & sorting | Sort by price/name, grid/list view, page size, paginate |
| Faceted filtering | Price range, brand/attribute checkboxes, in-stock, two filters combined, clear filters |
| Product detail | Product with options (size/color/radio/text), one without, one out of stock |
| Product options & pricing | Option that changes price; skip a required option and add to cart |
| Product comparison | Add 2+ products, view the comparison table |
| Wishlist | Add/remove, view (guest vs logged-in) |
| Shopping cart | Add, change quantity, remove, coupon/voucher, shipping estimate |
| Checkout | Guest vs account, shipping method, payment method, confirmation |
| Customer accounts | Register, log in, invalid login, password reset, edit details, address book |
| Order history | Past orders, an order's detail/status |
| Product reviews & ratings | Submit review, star rating, form validation, view existing reviews |
| Newsletter / notifications | Newsletter subscribe, out-of-stock notification |
| Currency / language switch | Change it and confirm prices/labels update |
| Static pages | About, contact form, terms — out of scope unless the user asks |

Per in-scope capability, note before drafting:

1. **Role** — shopper, registered customer, returning customer; reuse PRAC's wording where it applies.
2. **Happy-path AC** — the one thing true when it works.
3. **1–3 more AC actually observed** — empty/zero state, validation error, boundary (stock limit,
   character count), state change (price update, total recalculation). Unobserved behaviour gets a
   *Needs verification* flag (as PRAC-3's AC-04), not an AC.
