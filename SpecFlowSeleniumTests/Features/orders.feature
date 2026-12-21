# Orders: draft stories DRAFT-ORDERS-1 and DRAFT-ORDERS-2 (Backlog/DRAFT-ORDERS-backlog.md, Stories 1 and 2;
# TestCases/DRAFT-ORDERS-1-test-cases.md and DRAFT-ORDERS-2-test-cases.md). Not in Jira yet: rename the
# @DRAFT-ORDERS-n tags to the Jira keys once the stories are created. The stories, verbatim:
#   DRAFT-ORDERS-1: As a registered customer, I want to see a list of the orders I have placed, So that I can
#   check what I bought, what it cost and where each order stands.
#   DRAFT-ORDERS-2: As a registered customer, I want to open one of my orders and see everything about it,
#   So that I can check the address, methods and charges, and quickly buy the same items again.
# Each "placed iMac order" is a real cash-on-delivery order on the demo store, made with a made-up account.
Feature: Orders
  As a registered customer,
  I want to see a list of the orders I have placed and open one of them to see everything about it,
  So that I can check what I bought, what it cost and where each order stands, and quickly buy the same items again.

  @DRAFT-ORDERS-1 @TC-01
  Scenario: The order history lists a placed order with its ID, product count, status and checkout total
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    When the customer opens the order history from the My Account page
    Then the order history lists the noted order with "1" product, status "Pending" and total "$178.00"

  @DRAFT-ORDERS-1 @TC-02
  Scenario: The view button on an order row opens that order's details
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details breadcrumb reads "Account / Orders / Order #" followed by the noted Order ID

  @DRAFT-ORDERS-1 @TC-03
  Scenario: A customer who has never ordered sees the empty order history message
    Given user in any page of the website
    And the customer is signed in to a new account with no orders
    When the customer opens the order history from the My Account page
    Then the order history shows "You have not made any previous orders!" with a "Continue" button and no order table

  @DRAFT-ORDERS-1 @TC-04
  Scenario: The footer Order History link sends a signed-out visitor to the login page
    Given user in any page of the website
    When user opens "Order History" from the footer
    Then the account login page is shown with the returning customer form and no order list

  @DRAFT-ORDERS-1 @TC-05
  Scenario: The header My Orders link sends a signed-out visitor to the login page
    Given user in any page of the website
    When user opens "My Orders" from the header account menu
    Then the account login page is shown with the returning customer form and no order list

  @DRAFT-ORDERS-1 @TC-06
  Scenario: The header My Orders link keeps a signed-in customer signed in
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    When user opens "My Orders" from the header account menu
    Then the order history lists the noted order and the customer is still signed in

  @DRAFT-ORDERS-1 @TC-07
  Scenario: The order history summarises a single order on one page
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    When the customer opens the order history from the My Account page
    Then the order history summary reads "Showing 1 to 1 of 1 (1 Pages)" and no page links are shown

  @DRAFT-ORDERS-1 @TC-08
  Scenario: The order history shows today's date for an order placed today
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    When the customer opens the order history from the My Account page
    Then the noted order's Date Added is today's date as DD/MM/YYYY

  @DRAFT-ORDERS-1 @TC-09
  Scenario: The order history lists both orders of a customer who has placed two
    Given user in any page of the website
    And the customer is signed in to a new account with two placed iMac orders
    When the customer opens the order history from the My Account page
    Then the order history lists both noted orders with status "Pending" and total "$178.00"
    And the order history summary reads "Showing 1 to 2 of 2 (1 Pages)" and no page links are shown

  @DRAFT-ORDERS-1 @TC-10
  Scenario: Logging in from the Order History redirect lands on the agreed page
    Given user in any page of the website
    And a customer account with one placed iMac order exists and is signed out
    When the customer opens "Order History" from the footer and logs in to that account
    Then the order outcome should be recorded for "DRAFT-ORDERS-1" Open question "1"

  @DRAFT-ORDERS-2 @TC-01
  Scenario: The order details show the ordered product line with its model, quantity, price and total
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details list "iMac" at quantity "1" with price "$170.00" and total "$170.00"
    And the order details line "iMac" shows "Model: Product 14"

  @DRAFT-ORDERS-2 @TC-02
  Scenario: The order details totals add up to the checkout Total
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details totals read
      | Label              | Amount  |
      | Sub-Total          | $140.00 |
      | Flat Shipping Rate | $5.00   |
      | Eco Tax (-2.00)    | $4.00   |
      | VAT (20%)          | $29.00  |
      | Total              | $178.00 |

  @DRAFT-ORDERS-2 @TC-03
  Scenario: Buy Again adds the ordered product to an empty cart
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the shopper's cart is empty
    And the customer is on the noted order's details page
    When the customer clicks "Buy Again" on the "iMac" line
    Then the order details page shows "Success: You have added iMac to your shopping cart!"
    And the cart page lists only "iMac" at quantity "1" with a Total of "$170.00"

  @DRAFT-ORDERS-2 @TC-04
  Scenario: The order details show the shipping address the order was sent to
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details "Shipping Address" box reads "Qa Orders / 1 Test Street / Bristol, Bristol BS1 1AA / United Kingdom"

  @DRAFT-ORDERS-2 @TC-05
  Scenario: The order details show the shipping and payment methods chosen at checkout
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details "Shipping Method" box reads "Flat Shipping Rate"
    And the order details "Payment Method" box reads "Cash On Delivery"

  @DRAFT-ORDERS-2 @TC-06
  Scenario: The order details show the new order's status history
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order status history has the columns "Date Added / Comment / Status" and one row dated today with an empty comment and status "Pending"

  @DRAFT-ORDERS-2 @TC-07
  Scenario: A signed-in customer cannot open another customer's order details
    Given user in any page of the website
    And another new account has placed one iMac order and a new account with no orders is signed in
    When the customer opens the other account's order details by its address
    Then none of the other account's order details are shown

  @DRAFT-ORDERS-2 @TC-08
  Scenario: Opening an order's details address while signed out shows the login page
    Given user in any page of the website
    And a customer account with one placed iMac order exists and is signed out
    When the visitor opens the noted order's details by its address
    Then the account login page is shown without the order's details

  @DRAFT-ORDERS-2 @TC-09
  Scenario: The order details show the Order ID and the TBC invoice number
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details "Invoice No." box reads "TBC"
    And the order details "Order ID" box shows the noted Order ID without "#"

  @DRAFT-ORDERS-2 @TC-10
  Scenario: Buy Again on a product already in the cart follows the agreed rule
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has added one "iMac" to the cart
    And the customer is on the noted order's details page
    When the customer clicks "Buy Again" on the "iMac" line
    Then the order outcome should be recorded for "DRAFT-ORDERS-2" Open question "2"

  @DRAFT-ORDERS-2 @TC-11
  Scenario: The order details show quantity 2 and its line total for an order of two iMacs
    Given user in any page of the website
    And the customer is signed in to a new account with one placed order for two iMacs
    And the customer is on the order history page
    When the customer opens the noted order from its view button
    Then the order details list "iMac" at quantity "2" with price "$170.00" and total "$340.00"
