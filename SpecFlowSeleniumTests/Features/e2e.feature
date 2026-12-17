# End-to-end shopper journeys (TestCases/E2E-test-cases.md). Not from Jira: no single story owns these
# journeys (E2E Open question 1), so the As a / I want / So that below was written for them, and each
# scenario carries every story key it crosses. The E2E-TC ids keep "TestCategory=TC-01" story filters clean.
#
# Shape: a journey is a chain, but CLAUDE.md allows one When per scenario. So the preparatory actions are
# Given/And steps that each assert their own checkpoint (search result opened, cart quantity applied,
# details saved, methods chosen), the single When is the action under test - placing the order - and the
# Then/And steps check the outcomes.
Feature: End-to-end shopper journeys
  As a shopper,
  I want to find products, put them in my cart and place an order, as a registered customer or as a guest,
  So that I can buy what I need from the store from start to finish.

  @E2E @E2E-TC-01 @PRAC-28 @PRAC-1 @PRAC-3 @PRAC-26 @PRAC-27 @PRAC-29
  Scenario: A newly registered shopper searches, adjusts the cart, places an order and finds it in the order history
    Given user in any page of the website
    And user is logged in to the website
    And the shopper has searched for "iMac" and opened it from the search results
    And the shopper has added the product to the cart and changed its quantity to "2" on the cart page
    And the shopper has gone from the cart page to checkout and saved a new shipping address
    And the shopper has chosen flat rate shipping and cash on delivery payment at checkout
    When the shopper confirms the order
    Then the checkout page shows "Your order has been placed!"
    And the shopper's order history lists one order with the checkout Total

  @E2E @E2E-TC-02 @PRAC-2 @PRAC-26 @PRAC-27
  Scenario: A guest browses a category, checks out as a guest and places an order
    Given user in any page of the website
    And the shopper has opened "iMac" from the "Laptops" category page
    And the shopper has added the product to the cart from its product page
    And the shopper has gone from the cart page to checkout as a guest and saved made-up guest details
    And the shopper has chosen flat rate shipping and cash on delivery payment at checkout
    When the shopper confirms the order
    Then the checkout page shows "Your order has been placed!"
    And the shopper's cart is empty after the order

  @E2E @E2E-TC-03 @PRAC-22 @PRAC-30 @PRAC-26 @PRAC-27
  Scenario: A registered shopper compares products, buys one from the wishlist and places an order
    Given user in any page of the website
    And user is logged in to the website
    And the shopper has added "iMac" and "MacBook" to compare from their product pages
    And the shopper has opened the comparison page and it compares "iMac" and "MacBook"
    And user has added "iMac" to the wishlist
    And the shopper has added "iMac" to the cart from the wishlist page
    And the shopper has gone from the cart page to checkout and saved a new shipping address
    And the shopper has chosen flat rate shipping and cash on delivery payment at checkout
    When the shopper confirms the order
    Then the checkout page shows "Your order has been placed!"
    And the shopper's cart is empty after the order
