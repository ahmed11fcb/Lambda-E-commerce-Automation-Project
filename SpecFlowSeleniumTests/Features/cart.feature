Feature: Shopping Cart
  As a shopper,
  I want to change an item's quantity or remove it from my cart,
  So that my order reflects exactly what I intend to buy before checkout.

  @PRAC-26 @TC-01
  Scenario: Updating an item's quantity recalculates its line total and the cart totals
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper changes an item's quantity to "2" and applies the update
    Then the "MacBook" line reads quantity "2" with a Total of "$1,204.00"
    And the "MacBook" line shows a Unit Price of "$602.00"
    And the cart's Sub-Total reads "$1,000.00" and its Total reads "$1,204.00"
    And "MacBook" is the only line in the cart

  @PRAC-26 @TC-02
  Scenario: Removing one of two items deletes it and updates the totals
    Given user in any page of the website
    And the cart contains more than one item
    When the shopper removes an item from the cart
    Then "Sony VAIO" is the only line in the cart
    And the cart's Sub-Total reads "$1,000.00" and its Total reads "$1,202.00"
    And the empty-cart message is not shown

  @PRAC-26 @TC-03
  Scenario: Removing the only item in the cart empties it
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper removes an item from the cart
    Then the cart shows "Your shopping cart is empty!"
    And no cart line table is shown
    And the header cart summary reads "0 item(s) - $0.00"

  @PRAC-26 @TC-04
  Scenario: Opening an empty cart shows the empty-cart state
    Given user in any page of the website
    And the cart is empty
    When the shopper opens the cart page
    Then the cart shows "Your shopping cart is empty!"
    And a "Continue" button back to the homepage is displayed
    And no coupon or shipping-estimate controls are shown

  @PRAC-26 @TC-05
  Scenario: Updating the quantities of two different items recalculates both lines and the cart totals
    Given user in any page of the website
    And the cart contains at least two different items
    When the shopper changes the first item's quantity to "2" and applies the update
    And the shopper changes the second item's quantity to "3" and applies the update
    Then the "MacBook" line reads quantity "2" with a Total of "$1,204.00"
    And the "Sony VAIO" line reads quantity "3" with a Total of "$3,606.00"
    And the cart's Sub-Total reads "$4,000.00" and its Total reads "$4,810.00"

  @PRAC-26 @TC-06
  Scenario: An updated quantity is kept after a refresh of the cart page
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper changes an item's quantity to "2" and applies the update
    And the shopper refreshes the cart page
    Then the "MacBook" line reads quantity "2" with a Total of "$1,204.00"
    And the cart's Sub-Total reads "$1,000.00" and its Total reads "$1,204.00"

  @PRAC-26 @TC-07
  Scenario: Setting an item's quantity to "0" removes it from the cart
    Given user in any page of the website
    And the cart contains more than one item
    When the shopper changes an item's quantity to "0" and applies the update
    Then "MacBook" is no longer in the cart
    And no validation message is shown
    And "Sony VAIO" is the only line in the cart
    And the cart's Sub-Total reads "$1,000.00" and its Total reads "$1,202.00"

  @PRAC-26 @TC-08
  Scenario: Setting an item's quantity to a non-numeric value removes it from the cart
    Given user in any page of the website
    And the cart contains more than one item
    When the shopper changes an item's quantity to a non-numeric value and applies the update
    Then the quantity field accepted the letters as plain text
    And "MacBook" is no longer in the cart
    And no validation message is shown

  @PRAC-26 @TC-09
  Scenario: Lowering a quantity back to "1" restores the original totals
    Given user in any page of the website
    And the cart contains exactly one item at a quantity of "2"
    When the shopper changes an item's quantity to "1" and applies the update
    Then the "MacBook" line reads quantity "1" with a Total of "$602.00"
    And the cart's Sub-Total reads "$500.00" and its Total reads "$602.00"
    And the item remains in the cart

  @PRAC-26 @TC-10
  Scenario: A large in-stock quantity is accepted and scales the totals
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper changes an item's quantity to "100" and applies the update
    Then the "MacBook" line reads quantity "100" with a Total of "$60,200.00"
    And the cart's Sub-Total reads "$50,000.00" and its Total reads "$60,200.00"
    And no stock warning is shown and the item is not marked with "***"

  @PRAC-26 @TC-11
  Scenario: A quantity beyond available stock is accepted but flagged
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper changes an item's quantity to "9999" and applies the update
    Then the cart warns "Products marked with *** are not available in the desired quantity or not in stock!"
    And the item is marked with "***" and still holds a quantity of "9999"
    And the "MacBook" line reads quantity "9999" with a Total of "$6,019,398.00"
    And the cart's Sub-Total reads "$4,999,500.00" and its Total reads "$6,019,398.00"

  @PRAC-26 @TC-12
  Scenario: The header cart summary reflects a quantity update and a removal
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper changes an item's quantity to "2" and applies the update
    And the shopper removes an item from the cart
    Then the header cart summary showed "2 item(s) - $1,204.00" after the quantity update
    And the header cart summary reads "0 item(s) - $0.00"

  @PRAC-26 @TC-13
  Scenario: Submit a negative quantity "-1" for an item and record how the cart treats it
    Given user in any page of the website
    And the cart contains more than one item
    When the shopper submits the quantity "-1" for an item
    Then the cart's handling of the quantity is recorded, pending Open question 6

  @PRAC-26 @TC-14
  Scenario: Keep a removed item out of a signed-in shopper's cart after logging out and back in
    Given user in any page of the website
    And the shopper is signed in to a newly registered cart account
    And the cart contains more than one item
    When the shopper removes "MacBook" from the cart, logs out, logs back in and opens the cart page
    Then "MacBook" is no longer in the cart

  @PRAC-26 @TC-15
  Scenario: Keep a removed item out of the cart after navigating away and back
    Given user in any page of the website
    And the cart contains more than one item
    When the shopper removes "MacBook" from the cart and returns to the cart page from the home page
    Then "Sony VAIO" is the only line in the cart
    And the cart's Sub-Total reads "$1,000.00" and its Total reads "$1,202.00"

  @PRAC-26 @TC-16
  Scenario: Carry an updated quantity into the checkout order summary
    Given user in any page of the website
    And the cart contains exactly one item at a quantity of "2"
    When the shopper navigates directly to the checkout page
    Then the checkout order summary lists "MacBook" at quantity "2"
    And the checkout order summary's Total reads "$1,204.00"

  @PRAC-26 @TC-17
  Scenario: Submit a decimal quantity "1.5" for an item and record how the cart treats it
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper submits the quantity "1.5" for an item
    Then the cart's handling of the quantity is recorded, pending Open question 6

  @PRAC-26 @TC-18
  Scenario: Submit a quantity with surrounding spaces " 2 " and record how the cart treats it
    Given user in any page of the website
    And the cart contains exactly one item
    When the shopper submits the quantity " 2 " for an item
    Then the cart's handling of the quantity is recorded, pending Open question 6
