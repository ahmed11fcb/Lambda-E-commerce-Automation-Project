Feature: Checkout
  As a shopper,
  I want to move from my cart into the checkout flow,
  So that I can complete my purchase.

  @PRAC-27 @TC-01
  Scenario: Opening the checkout page directly with an empty cart shows the empty-cart state
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper navigates directly to the checkout page
    Then the checkout page shows "Your shopping cart is empty!"
    And no shipping, payment, or confirmation checkout steps are shown

  @PRAC-27 @TC-02
  Scenario: Clicking Checkout from the cart page with items in the cart opens the checkout flow
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper adds "iMac" to the cart from its product page
    And the shopper opens the cart page
    And the shopper clicks "Checkout"
    Then the URL contains "route=checkout/checkout" and the checkout form's First Name field is shown

  @PRAC-27 @TC-03
  Scenario: Clicking Continue Shopping from the cart page returns the shopper to the homepage
    Given user in any page of the website
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper clicks "Continue Shopping"
    Then the homepage loads

  @PRAC-27 @TC-04
  Scenario: Cart contents are preserved after clicking Continue Shopping from the cart page
    Given user in any page of the website
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper clicks "Continue Shopping" and then opens the cart again from the homepage
    Then the "iMac" line reads quantity "1"

  @PRAC-27 @TC-05
  Scenario: Accessing checkout directly after emptying a previously non-empty cart still shows the empty-cart state
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper adds "iMac" to the cart from its product page
    And the shopper opens the cart page
    And the shopper removes "iMac" from the cart
    And the shopper navigates directly to the checkout page
    Then the checkout page shows "Your shopping cart is empty!"
    And no checkout step is shown

  @PRAC-27 @TC-06
  Scenario: Checkout offers a guest option without forcing account registration or login
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper adds "iMac" to the cart from its product page
    And the shopper opens the cart page
    And the shopper clicks "Checkout"
    Then the checkout page offers a "Register Account" radio selected by default and a "Guest Checkout" radio without requiring login

  @PRAC-27 @TC-07
  Scenario: Clicking Checkout on the cart page while the cart is empty does not proceed to checkout steps
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper opens the cart page and clicks "Checkout"
    Then the shopper is not taken to any shipping, payment, or confirmation step
    And the cart page still shows "Your shopping cart is empty!"

  @PRAC-27 @TC-08
  Scenario: Keep a signed-in shopper signed in when clicking Checkout from the cart page
    Given user in any page of the website
    And the shopper is signed in to a newly registered checkout account
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper clicks "Checkout"
    Then the URL contains "route=checkout/checkout"
    And the account menu shows "Logout"
    And the checkout page shows neither a "Register Account" nor a "Guest Checkout" radio

  @PRAC-27 @TC-09
  Scenario: Carry the cart's line and totals into the checkout order summary
    Given user in any page of the website
    And the shopper has added "MacBook" to the cart and is on the cart page
    When the shopper clicks "Checkout"
    Then the checkout order summary lists "MacBook" at quantity "1"
    And the checkout order summary's Sub-Total reads "$500.00" and its Total reads "$602.00"

  @PRAC-27 @TC-10
  Scenario: Carry two cart lines with different quantities into the checkout order summary
    Given user in any page of the website
    And the cart lists "MacBook" at a quantity of "2" and "Sony VAIO" at a quantity of "1"
    When the shopper clicks "Checkout"
    Then the checkout order summary lists "MacBook" at quantity "2"
    And the checkout order summary lists "Sony VAIO" at quantity "1"

  @PRAC-27 @TC-11
  Scenario: Preserve two cart lines with different quantities after clicking Continue Shopping
    Given user in any page of the website
    And the cart lists "MacBook" at a quantity of "3" and "Sony VAIO" at a quantity of "1"
    When the shopper clicks "Continue Shopping" and then opens the cart again from the homepage
    Then the "MacBook" line reads quantity "3"
    And the "Sony VAIO" line reads quantity "1"

  @PRAC-27 @TC-12
  Scenario: Keep the cart contents after going back from checkout with the browser Back button
    Given user in any page of the website
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper clicks "Checkout" and then goes back with the browser Back button
    Then the "iMac" line reads quantity "1"

  @PRAC-27 @TC-13
  Scenario: Keep the checkout page and order summary after refreshing the checkout page
    Given user in any page of the website
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper clicks "Checkout" and then refreshes the checkout page
    Then the URL contains "route=checkout/checkout" and the checkout form's First Name field is shown
    And the checkout order summary lists "iMac"
    And the empty-cart message is not shown

  @PRAC-27 @TC-14
  Scenario: Return to the homepage when clicking Continue on the empty cart page
    Given user in any page of the website
    And the shopper's cart is empty
    When the shopper opens the cart page and clicks "Continue"
    Then the homepage loads

  @PRAC-27 @TC-15
  Scenario: Show the empty-cart state when Checkout is clicked after the cart was emptied in another tab
    Given user in any page of the website
    And the shopper has added "iMac" to the cart and is on the cart page
    When the shopper empties the cart in a second tab and then clicks "Checkout" in the first tab
    Then the checkout page shows "Your shopping cart is empty!"
    And no shipping, payment, or confirmation checkout steps are shown
