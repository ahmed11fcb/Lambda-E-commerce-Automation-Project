Feature: Search
  As a shopper,
  I want to search for products using keywords and refine my search by category,
  So that I can quickly find specific items available in the store without browsing through manual catalog lists.

  @PRAC-1 @TC-02
  Scenario: Search for product with selecting specific category
    Given user in any page of the website
    When user need to search for any product with specific category
    Then search results should contains results matches the search

  @PRAC-1 @TC-01
  Scenario: Search for product without selecting a category
    Given user in any page of the website
    When user need to search for any product without selecting category
    Then search results should contains results matches the search

  @PRAC-1 @TC-03
  Scenario: Search with a keyword that matches no products shows the empty results message
    Given user in any page of the website
    When user need to search for a keyword with no matching products
    Then search results should show the no products found message

  @PRAC-1 @TC-04
  Scenario: Submitting an empty search prompts the user to enter search criteria
    Given user in any page of the website
    When user need to search with an empty search term
    Then search results page should prompt the user to enter search criteria

  @PRAC-1 @TC-05
  Scenario: Empty results page offers the option to search in subcategories
    Given user in any page of the website
    When user need to search for a keyword with no matching products
    Then search results should show the no products found message
    And search results should offer the option to search in subcategories
    When user checks the search in subcategories checkbox
    Then the search in subcategories checkbox should be checked

  @PRAC-1 @TC-06
  Scenario: Search works from a store page other than the home page
    Given user in any page of the website
    When user navigates to the blog page
    And user need to search for any product without selecting category
    Then search results heading should read "Search - iMac"
    And search results should contains results matches "iMac"

  @PRAC-1 @TC-07
  Scenario: Keyword filtered by a category it does not belong to returns no results
    Given user in any page of the website
    When user need to search for a keyword that is not in the selected category
    Then search results should show the no products found message

  @PRAC-1 @TC-08 @TC-09
  Scenario Outline: Search matches products regardless of keyword casing or partial input
    Given user in any page of the website
    When user need to search for "<keyword>"
    Then search results should contains results matches "<expected>"

    Examples:
      | keyword | expected |
      | imac    | iMac     |
      | Mac     | Mac      |

  @PRAC-1 @TC-10
  Scenario: Search term is retained in the search box on the results page
    Given user in any page of the website
    When user need to search for any product without selecting category
    Then search box should still contain the searched keyword

  @PRAC-1 @TC-11
  Scenario: Selecting all categories searches across every category
    Given user in any page of the website
    When user need to search for any product with all categories selected
    Then search results should contains results matches "iMac"

  @PRAC-1 @TC-12
  Scenario: Leading and trailing spaces in the keyword are ignored
    Given user in any page of the website
    When user need to search for "  iMac  "
    Then search results should contains results matches "iMac"

  @PRAC-1 @TC-13
  Scenario: Search with only special characters shows the empty state without an error
    Given user in any page of the website
    When user need to search for "@#$%&"
    Then search results should show the no products found message
    And search results heading should read "Search - @#$%&"
    And no dialog or pop-up should appear

  @PRAC-1 @TC-14
  Scenario: Refreshing the results page keeps the same results
    Given user in any page of the website
    When user need to search for any product without selecting category
    And user refreshes the search results page
    Then search results should remain the same after the refresh

  @PRAC-1 @TC-15
  Scenario: Pressing enter in the search box submits the search
    Given user in any page of the website
    When user need to search for any product by pressing enter
    Then search results heading should read "Search - iMac"
    And search results should contains results matches "iMac"

  @PRAC-1 @TC-16
  Scenario: Search with a script-tag keyword shows it as text without running it
    Given user in any page of the website
    When user need to search for "<script>alert('qa')</script>"
    Then no dialog or pop-up should appear
    And search results heading should read "Search - <script>alert('qa')</script>"
    And search results should show the no products found message

  @PRAC-1 @TC-17
  Scenario: Search with an image-onerror keyword shows it as text without running it
    Given user in any page of the website
    When user need to search for ""><img src=x onerror=alert('qa')>"
    Then no dialog or pop-up should appear
    And search results heading should read "Search - "><img src=x onerror=alert('qa')>"
    And search results should show the no products found message

  @PRAC-1 @TC-18
  Scenario: Searching again with search in subcategories ticked for a keyword in a parent category
    Given user in any page of the website
    When user need to search for any product with specific category
    And user checks the search in subcategories checkbox
    And user searches again from the search criteria panel
    Then search results should follow the agreed rule for subcategories of the chosen category

  @PRAC-1 @TC-19
  Scenario: Searching with a keyword of only spaces prompts the user to enter search criteria
    Given user in any page of the website
    When user need to search for "   "
    Then search results page should prompt the user to enter search criteria

  @PRAC-1 @TC-20
  Scenario: Search by a full product name returns only that product
    Given user in any page of the website
    When user need to search for "Sony VAIO"
    Then search results heading should read "Search - Sony VAIO"
    And search results should show exactly one product named "Sony VAIO"

  @PRAC-1 @TC-21
  Scenario: Search with a multi-word keyword follows the agreed matching rule
    Given user in any page of the website
    When user need to search for "MacBook Pro"
    Then search results should follow the agreed matching rule for a multi-word keyword

  @PRAC-1 @TC-22
  Scenario: The second page of search results keeps the search term
    Given user in any page of the website
    When user need to search for "a"
    And user opens page "2" of the search results
    Then search results heading should read "Search - a"
    And every search result on the page should have "a" in its name

  @PRAC-1 @TC-23
  Scenario: Search with a very long keyword shows the empty state without an error
    Given user in any page of the website
    When user need to search for a 304-character keyword
    Then search results should show the no products found message
    And search results page should show no server error

  @PRAC-1 @TC-24
  Scenario: Search works from a product page
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user need to search for "iMac"
    Then search results heading should read "Search - iMac"
    And search results should contains results matches "iMac"

  @PRAC-1 @TC-25
  Scenario: Search works from the cart page
    Given user in any page of the website
    And the cart is empty
    When the shopper opens the cart page
    And user need to search for "iMac"
    Then search results heading should read "Search - iMac"
    And search results should contains results matches "iMac"
