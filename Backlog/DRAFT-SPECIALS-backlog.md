# Draft backlog: Blog and Specials (explored 2026-12-18)

Site: https://ecommerce-playground.lambdatest.io/ — headed Chrome via TestCaseRunner, evidence in
`TestRuns/DRAFT-SPECIALS/20261218-verify/` and `TestRuns/NO-STORY/20261218-bug-repro/` (the first
exploration runs were not kept). Not yet in Jira (mcp-atlassian not connected).

## Epic: Specials & Promotions

Covers how the store advertises discounted products and promotions to shoppers: the Special Offers
page (header "Special" link and footer "Specials" link), the home page "Deals of the Day" section with
its countdown, sale badges and struck-through prices on product tiles, and the promotional coupon code
advertised in the site-wide banner. It matters because shoppers decide to buy on the advertised
saving, so the saving shown must be the saving charged.

### Story 1: Browse all special offers on one page

As a shopper, I want to see every product currently on special offer on one page, So that I can find discounted products without browsing every category.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|Products are on special offer (the home page shows sale-badged products)|The shopper clicks "Special" in the header or "Specials" in the footer|The "Special Offers" page opens and lists the products on special, each with its original price struck through and its special price. *(Needs verification: on 2026-12-18 the page listed no products while the home page showed 8 sale-badged products)*|
|`AC-02`|No product is on special offer|The shopper opens the Special Offers page|The page shows "There are no special offer products to list." and a "Continue" button.|
|`AC-03`|The Special Offers page lists several products|The shopper changes "Sort By" or "Show"|The list re-sorts or re-paginates the same way a category listing does. *(Needs verification: the controls are not shown while the list is empty)*|

### Story 2: Deals of the Day with a countdown

As a shopper, I want to see today's deals on the home page with a countdown, So that I know which discounts are available and how long they last.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The shopper is on the home page|The shopper scrolls to "Deals of the Day"|Four product tiles are shown, each with a discount badge, the original price struck through, the deal price and an "Add to Cart" button.|
|`AC-02`|The "Deals of the Day" section is visible|The shopper watches the countdown|The Days / Hrs / Min / Sec counter counts down once a second.|
|`AC-03`|A deal tile shows an original and a deal price|The shopper adds that product to the cart and opens the cart|The cart charges the deal price shown on the tile. *(Needs verification: on 2026-12-18 HTC Touch HD showed $150.00 → $120.00 on the tile, but the product page and the cart total charged $146.00; $120.00 is its price excluding tax)*|
|`AC-04`|The countdown reaches zero|The shopper reloads the home page|The deals end or are replaced by the next day's deals. *(Needs verification: not observed)*|

### Story 3: Sale badges show the real saving

As a shopper, I want sale badges and struck-through prices on product tiles to show the real discount, So that I can trust the savings the store advertises.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|A product tile in "Featured" or "Deals of the Day" has a sale badge|The shopper reads the tile|The badge percentage equals the difference between the struck-through price and the new price (for example −18% for $170.00 → $140.00).|
|`AC-02`|A product tile shows a struck-through price and a new price|The shopper opens that product|The product page shows the same new price as the tile. *(Needs verification: on 2026-12-18 the iMac tile showed $170.00 → $140.00, while the product page showed $170.00 with "Ex Tax: $140.00", so the "saving" may be the tax)*|

### Story 4: Apply a promotional coupon code in the cart

As a shopper, I want to apply a promotional coupon code in my cart, So that the advertised discount is taken off my order.

Acceptance Criteria

|**ID**|**Given**|**When**|**Then**|
|`AC-01`|The cart holds at least one product and the shopper has a valid coupon code|The shopper opens "Use Coupon Code", enters the code and clicks "Apply Coupon"|A success message appears and the totals show a coupon discount line that reduces the total. *(Needs verification: no valid code is known)*|
|`AC-02`|The site-wide banner reads "Upto 60% Off on Smartbuy Mobile Accessories, Small Appliances, Automotive Accessories & more" with the code "SAVE60"|The shopper applies "SAVE60" to a qualifying product|The advertised discount is applied. *(Needs verification: on 2026-12-18 "SAVE60" on an iMac gave "Warning: Coupon is either invalid, expired or reached its usage limit!"; which products qualify is not stated)*|
|`AC-03`|The cart holds at least one product|The shopper applies a code that does not exist|The warning "Coupon is either invalid, expired or reached its usage limit!" appears and the totals do not change.|
|`AC-04`|A coupon has been applied|The shopper clicks "Remove"|The coupon discount line disappears and the totals return to the undiscounted amounts. *(Needs verification: not observed, no valid code)*|

## Blog: no Epic proposed

- The header "Blog" link opens `information/information&information_id=4`, a page titled "About Us"
  with an empty body; the footer "About Us" link opens the same page.
- The theme's blog route (`extension/maza/blog/home`) returns "The page you requested cannot be found!".
- So the store has no blog to describe. Writing Blog stories would invent behaviour.
- Bug candidate: "Header: Blog link opens an empty About Us page".
- Related, outside the ask: About Us, Privacy Policy, Terms & Conditions and Delivery Information
  (information_id 3–6) all render with no content.
