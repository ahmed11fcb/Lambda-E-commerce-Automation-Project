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

  @PRAC-2 @TC-12
  Scenario: The in stock filter stays applied on the second page of the results
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "In stock" filter in the sidebar
    And user opens page "2" from the pagination control
    Then the "In stock" filter should still be applied
    And the listing summary should report the same total as before the page change

  @PRAC-2 @TC-13
  Scenario: Entering an inverted price range with the minimum above the maximum
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "1000" to "500"
    Then the listing outcome should be recorded for "PRAC-2" open question "7"

  @PRAC-2 @TC-14 @TC-15 @TC-16 @TC-17
  Scenario Outline: Entering an invalid minimum price keeps the category page usable
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter minimum to "<minimum>"
    Then the "Laptops" category page should still be shown with no server error text
    And the listing outcome should be recorded for "PRAC-2" open question "7"

    Examples:
      | case  | minimum |
      | TC-14 | abc     |
      | TC-15 | -50     |
      | TC-16 |         |
      | TC-17 | 500.5   |

  @PRAC-2 @TC-18 @TC-19 @TC-25
  Scenario Outline: Filtering on a price range at the edges of the MacBook prices
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "<minimum>" to "<maximum>"
    Then whether "MacBook" is listed should be recorded for "PRAC-2" open question "6"

    Examples:
      | case  | minimum | maximum |
      | TC-18 | 500     | 602     |
      | TC-19 | 501     | 601     |
      | TC-25 | 602     | 602     |

  @PRAC-2 @TC-20
  Scenario: Clearing all active filters resets every sidebar selection
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter from "500" to "1000"
    And user checks the "In stock" filter in the sidebar
    And user clears all active filters
    Then the "In stock" filter should no longer be applied
    And the price filter boxes should show "98" and "2000"

  @PRAC-2 @TC-21 @TC-22 @TC-23 @TC-24
  Scenario Outline: A price bound beyond the catalogue bounds still shows every product
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user sets the price filter <bound> to "<price>"
    Then the listing summary should report a total of "75" products

    Examples:
      | case  | bound   | price |
      | TC-21 | minimum | 97    |
      | TC-22 | minimum | 0     |
      | TC-23 | maximum | 2001  |
      | TC-24 | maximum | 99999 |

  @PRAC-2 @TC-26
  Scenario: Clearing all filters recovers from a filter combination that matches no product
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "Out Of Stock" filter in the sidebar
    And user checks the "Sony" filter in the sidebar
    And user clears all active filters
    Then product listing should not show the no products to list message
    And the listing summary should report a total of "75" products

  @PRAC-2 @TC-27
  Scenario: Pressing the browser Back button after adding a second filter
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "Apple" filter in the sidebar
    And user checks the "In stock" filter in the sidebar
    And user presses the browser Back button on the category page
    Then the listing outcome should be recorded for "PRAC-2" open question "9"

  @PRAC-2 @TC-28
  Scenario: Checking both availability options
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user checks the "In stock" filter in the sidebar
    And user checks the "Out Of Stock" filter in the sidebar
    Then the listing outcome should be recorded for "PRAC-2" open question "8"

  @PRAC-2 @TC-29
  Scenario: A script payload in the price filter URL parameter is not run
    Given user in any page of the website
    When user opens the "Laptops" category page with the URL parameters "mz_fp=<script>alert(1)</script>"
    Then no JavaScript alert should have opened on the category page
    And the price filter boxes should not contain "<script>"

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

  @PRAC-21 @TC-11 @TC-12
  Scenario Outline: Changing a listing dropdown while on a later page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user opens page "<page>" from the pagination control
    And user selects "<option>" from the "<dropdown>" dropdown
    Then the listing outcome should be recorded for "PRAC-21" open question "5"

    Examples:
      | case  | page | dropdown | option             |
      | TC-11 | 3    | Show     | 50                 |
      | TC-12 | 2    | Sort By  | Price (High > Low) |

  @PRAC-21 @TC-13 @TC-14 @TC-15 @TC-16 @TC-17 @TC-18 @TC-19
  Scenario Outline: Opening the listing with an out-of-range page number or an invalid page size
    Given user in any page of the website
    When user opens the "Laptops" category page with the URL parameters "<parameters>"
    Then the listing outcome should be recorded for "PRAC-21" open question "<question>"

    Examples:
      | case  | parameters   | question |
      | TC-13 | page=99      | 6        |
      | TC-14 | page=0       | 6        |
      | TC-15 | page=-1      | 6        |
      | TC-16 | limit=0      | 7        |
      | TC-17 | limit=-5     | 7        |
      | TC-18 | limit=abc    | 7        |
      | TC-19 | limit=100000 | 7        |

  @PRAC-21 @TC-20
  Scenario: SQL-like text in the sort and order URL parameters does not break the listing
    Given user in any page of the website
    When user opens the "Laptops" category page with the URL parameters "sort=p.price;DROP&order=xyz"
    Then the "Laptops" category page should still be shown with no server error text
    And product listing should show at least one product
    And the category page should not show any of the texts "SQL, syntax, DROP"
    And the sort order fallback should be recorded for "PRAC-21" open question "8"

  @PRAC-21 @TC-21
  Scenario: Script text in the sort URL parameter is not run
    Given user in any page of the website
    When user opens the "Laptops" category page with the URL parameters "sort=<script>alert(1)</script>"
    Then no JavaScript alert should have opened on the category page
    And the "Laptops" category page should still be shown with no server error text
    And product listing should show at least one product
    And the sort order fallback should be recorded for "PRAC-21" open question "8"

  @PRAC-21 @TC-22
  Scenario: The next-page link opens the following page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user opens the ">" link from the pagination control
    Then the pagination control should mark "2" as the current page
    And the listing summary should read "Showing 16 to 30 of 75 (5 Pages)"

  @PRAC-21 @TC-23
  Scenario: The previous-page link goes back one page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user opens page "3" from the pagination control
    And user opens the "<" link from the pagination control
    Then the pagination control should mark "2" as the current page
    And the listing summary should read "Showing 16 to 30 of 75 (5 Pages)"

  @PRAC-21 @TC-24
  Scenario: The last-page link jumps to the last page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user opens the ">|" link from the pagination control
    Then the pagination control should mark "5" as the current page
    And the listing summary should read "Showing 61 to 75 of 75 (5 Pages)"

  @PRAC-21 @TC-25
  Scenario: The first-page link jumps back to the first page
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user opens page "3" from the pagination control
    And user opens the "|<" link from the pagination control
    Then the pagination control should mark "1" as the current page
    And the listing summary should read "Showing 1 to 15 of 75 (5 Pages)"

  @PRAC-21 @TC-26
  Scenario: A page size equal to the listing size removes the pagination links
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "75" from the "Show" dropdown
    Then product listing should show "75" products on the page
    And no pagination control should be shown
    And the listing summary should read "Showing 1 to 75 of 75 (1 Pages)"

  @PRAC-21 @TC-28
  Scenario: Going back after sorting shows the unsorted grid and the matching dropdown
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "Name (A - Z)" from the "Sort By" dropdown
    And user presses the browser Back button on the category page
    Then the first "5" product names should be the same as before the last dropdown selection
    And the "Sort By" dropdown should still show "Default"
