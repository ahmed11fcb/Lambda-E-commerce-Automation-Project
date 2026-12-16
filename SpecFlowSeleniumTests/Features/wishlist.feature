Feature: Wishlist
  As a shopper,
  I want to save products to a wishlist,
  So that I can find and buy them again later without re-searching.

  @PRAC-30 @TC-01 @TC-02
  Scenario Outline: Adding a product to the wishlist shows a confirmation
    Given user in any page of the website
    And user is logged in to the website
    When user adds "<product>" to the wishlist from the <page type>
    Then the product is added to the wishlist

    Examples:
      | product | page type            |
      | iMac    | product listing page |
      | MacBook | product detail page  |

  @PRAC-30 @TC-14 @TC-15
  Scenario Outline: Adding a product to the wishlist increases the header wishlist count by one
    Given user in any page of the website
    And user is logged in to the website
    When user adds "<product>" to the wishlist from the <page type>
    Then the header wishlist count increases by one

    Examples:
      | product | page type            |
      | iMac    | product listing page |
      | MacBook | product detail page  |

  @PRAC-30 @TC-03
  Scenario: Wishlist page lists the products the shopper has saved
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user opens the wishlist page
    Then the wishlist page should list "iMac"

  @PRAC-30 @TC-04
  Scenario: Wishlist page offers the option to add a saved product to the cart
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user adds "iMac" to the cart from the wishlist page
    Then "iMac" should be added to the cart

  @PRAC-30 @TC-05
  Scenario: Wishlist page offers the option to remove a saved product
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user removes "iMac" from the wishlist page
    Then "iMac" should no longer appear on the wishlist page

  @PRAC-30 @TC-06
  Scenario: Removing a product from the wishlist updates the header wishlist count
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user removes "iMac" from the wishlist page
    Then the header wishlist count should decrease by one

  @PRAC-30 @TC-07
  Scenario: Adding the same product to the wishlist twice does not create a duplicate entry
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user adds "iMac" to the wishlist again
    Then "iMac" should appear exactly once on the wishlist page

  @PRAC-30 @TC-16
  Scenario: Adding the same product to the wishlist twice keeps the header wishlist count unchanged
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user adds "iMac" to the wishlist again
    Then the header wishlist count should stay the same

  @PRAC-30 @TC-08
  Scenario: Wishlist page with no saved products shows an empty-state message
    Given user in any page of the website
    And user is logged in to the website
    When user opens the wishlist page
    Then the wishlist page should show the empty wishlist message

  @PRAC-30 @TC-09
  Scenario: Guest clicking "Add to Wish List" is told to log in and nothing is saved
    Given user in any page of the website
    When user who is not logged in adds a product to the wishlist
    Then the user should be prompted to log in with the message "You must login or create an account to save iMac to your wish list!" instead of the product being saved

  @PRAC-30 @TC-10
  Scenario: Guest opening the Wishlist page is sent to the login page
    Given user in any page of the website
    When user who is not logged in opens the wishlist page
    Then the user should be prompted to log in instead of seeing the wishlist

  @PRAC-30 @TC-11
  Scenario: Wishlist contents persist after logging out and back in
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user logs out and back in with the same account
    Then the wishlist page should list "iMac"

  @PRAC-30 @TC-12
  Scenario: Wishlist contents persist after refreshing the page
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user refreshes the wishlist page
    Then the wishlist page should list "iMac"

  @PRAC-30 @TC-13
  Scenario: Removing the last saved product returns the wishlist to the empty state
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user removes "iMac" from the wishlist page
    Then the wishlist page should show the empty wishlist message

  @PRAC-30 @TC-17
  Scenario: Removing one of several saved products keeps the others listed
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    And user has added "MacBook" to the wishlist
    When user removes "iMac" from the wishlist page
    Then the wishlist page should list "MacBook"

  @PRAC-30 @TC-18
  Scenario: Wishlist page lists every product the shopper has saved
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    And user has added "MacBook" to the wishlist
    And user is on the My Account page
    When user opens the wishlist page from the My Account page
    Then the wishlist page should list "iMac"
    And the wishlist page should list "MacBook"

  @PRAC-30 @TC-19
  Scenario: Adding a saved product to the cart from the wishlist puts it in the shopping cart
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user adds "iMac" to the cart from the wishlist page and opens the cart page
    Then the "iMac" line reads quantity "1"
    And "iMac" is the only line in the cart

  @PRAC-30 @TC-20
  Scenario: One account's saved products do not appear in another account's wishlist
    Given user in any page of the website
    And a customer account with an empty wishlist exists and is logged out
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user logs out, logs in to the account with the empty wishlist and opens its wishlist from the My Account page
    Then the wishlist page should show the empty wishlist message

  @PRAC-30 @TC-21
  Scenario: A guest's "Add to Wish List" click is recorded in the wishlist after logging in
    Given user in any page of the website
    And a customer account with an empty wishlist exists and is logged out
    When user who is not logged in adds "iMac" to the wishlist, then logs in to the account with the empty wishlist and opens its wishlist from the My Account page
    Then the wishlist page should show whether "iMac" saved as a guest was kept

  @PRAC-30 @TC-22
  Scenario: Clicking a product name in the wishlist opens that product's page
    Given user in any page of the website
    And user is logged in to the website
    And user has added "iMac" to the wishlist
    When user opens "iMac" from its row on the wishlist page
    Then the "iMac" product page should open
