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
