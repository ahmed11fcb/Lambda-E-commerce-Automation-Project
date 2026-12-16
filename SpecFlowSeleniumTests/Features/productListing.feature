Feature: Product Listing
  As a browsing customer, I want to filter listed products by price range, availability, and category sub-types, and sort or paginate the results,
  So that I can narrow down large product catalogs to items matching my budget and requirements and browse them in the order and page size that suit me.

  @PRAC-2 @TC-01
  Scenario: Narrowing the price filter shows only products inside the selected range
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "500" to "1000"
    Then every product shown should be priced between "500" and "1000"

  @PRAC-2 @TC-02
  Scenario: Checking the in stock filter leaves no out of stock product in the listing
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "In stock" filter in the sidebar
    Then product listing should be filtered by "In stock"
    When user opens the product page of each product shown
    Then no product page should show "Availability: Out Of Stock"

  @PRAC-2 @TC-03
  Scenario: Clearing all active filters shows every product in the category again
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "500" to "1000"
    And user checks the "In stock" filter in the sidebar
    And user clears all active filters
    Then the listing summary should report a total of "75" products

  @PRAC-2 @TC-04
  Scenario: A filter combination that matches no product shows the no products message
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "Out Of Stock" filter in the sidebar
    And user checks the "Sony" filter in the sidebar
    Then product listing should show the no products to list message

  @PRAC-2 @TC-05
  Scenario: Combining a price range with an availability filter applies both filters
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "500" to "1000"
    And user checks the "In stock" filter in the sidebar
    Then every product shown should be priced between "500" and "1000"
    And the "In stock" filter should still be applied
    When user opens the product page of each product shown
    Then no product page should show "Availability: Out Of Stock"

  @PRAC-2 @TC-06
  Scenario: Unchecking every active filter shows every product in the category again
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "In stock" filter in the sidebar
    And user checks the "Apple" filter in the sidebar
    And user unchecks the "In stock" filter in the sidebar
    And user unchecks the "Apple" filter in the sidebar
    Then the listing summary should report a total of "75" products

  @PRAC-2 @TC-07
  Scenario: Widening the price filter to the catalogue bounds shows every product in the category
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "500" to "1000"
    And user sets the price filter from "98" to "2000"
    Then the listing summary should report a total of "75" products

  @PRAC-2 @TC-08 @TC-09
  Scenario Outline: Checking an availability or manufacturer filter lists only matching products
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "<filter>" filter in the sidebar
    Then product listing should be filtered by "<filter>"
    When user opens the product page of each product shown
    Then every product page should show "<productPageText>"

    Examples:
      | filter       | productPageText            |
      | Out Of Stock | Availability: Out Of Stock |
      | Apple        | Brand: Apple               |

  @PRAC-2 @TC-10
  Scenario: Applied filters remain in effect after refreshing the category page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "In stock" filter in the sidebar
    And user refreshes the category page
    Then the "In stock" filter should still be applied
    And the listing summary should report the same total as before the refresh

  @PRAC-2 @TC-11
  Scenario: Checking a second manufacturer broadens the listing to both manufacturers
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "Apple" filter in the sidebar
    And user checks the "Hewlett-Packard" filter in the sidebar
    Then the "Apple" filter should still be applied
    And the "Hewlett-Packard" filter should still be applied
    And product listing should show more products than the previous filter selection
    When user opens the product page of each product shown
    Then every product page should show "Brand: Apple" or "Brand: Hewlett-Packard", with at least one of each

  @PRAC-21 @TC-01 @TC-05 @TC-06
  Scenario Outline: Choosing a sort order reorders the product listing
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "<sortOption>" from the "Sort By" dropdown
    Then the "Sort By" dropdown should still show "<sortOption>"
    And product listing should be ordered by "<ordering>"

    Examples:
      | sortOption         | ordering         |
      | Price (Low > High) | price ascending  |
      | Price (High > Low) | price descending |
      | Name (A - Z)       | name ascending   |

  @PRAC-21 @TC-02
  Scenario: Raising the page size reloads the listing and rebuilds the pagination control
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    Then the "Show" dropdown should default to "15"
    And the pagination control should offer "5" pages
    When user selects "50" from the "Show" dropdown
    Then product listing should show "50" products on the page
    And the pagination control should offer "2" pages
    And the listing summary should read "Showing 1 to 50 of 75 (2 Pages)"

  @PRAC-21 @TC-03
  Scenario: Opening a later page loads that page and moves the current page indicator
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    Then the pagination control should offer "5" pages
    When user opens page "3" from the pagination control
    Then the pagination control should mark "3" as the current page
    And the listing summary should read "Showing 31 to 45 of 75 (5 Pages)"
    And product listing should show different products than the page before it

  @PRAC-21 @TC-04
  Scenario: A selected sort order is preserved when opening a later page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "Price (Low > High)" from the "Sort By" dropdown
    And user opens page "2" from the pagination control
    Then the "Sort By" dropdown should still show "Price (Low > High)"
    And product listing should continue the price ascending order from the page before it

  @PRAC-21 @TC-07
  Scenario: The last page of a listing shows only the remaining products
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "50" from the "Show" dropdown
    And user opens the last page from the pagination control
    Then product listing should show "25" products on the page
    And the listing summary should read "Showing 51 to 75 of 75 (2 Pages)"

  @PRAC-21 @TC-08
  Scenario: A page size that holds the whole listing removes the pagination links
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    Then the "Show" dropdown should default to "15"
    And the pagination control should offer "5" pages
    When user selects "100" from the "Show" dropdown
    Then product listing should show "75" products on the page
    And no pagination control should be shown
    And the listing summary should read "Showing 1 to 75 of 75 (1 Pages)"

  @PRAC-21 @TC-09
  Scenario: Refreshing the listing preserves the selected sort order and page size
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "Price (Low > High)" from the "Sort By" dropdown
    And user selects "50" from the "Show" dropdown
    And user refreshes the category page
    Then the "Sort By" dropdown should still show "Price (Low > High)"
    And the "Show" dropdown should still show "50"

  @PRAC-21 @TC-10
  Scenario: A selected page size is preserved when opening a later page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "50" from the "Show" dropdown
    And user opens page "2" from the pagination control
    Then the "Show" dropdown should still show "50"
    And the listing summary should read "Showing 51 to 75 of 75 (2 Pages)"
