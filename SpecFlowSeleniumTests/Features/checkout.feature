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
