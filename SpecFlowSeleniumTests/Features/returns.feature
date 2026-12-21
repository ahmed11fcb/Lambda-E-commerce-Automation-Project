# Product Returns: draft stories DRAFT-ORDERS-3, -4 and -5 (Backlog/DRAFT-ORDERS-backlog.md, Stories 3 to 5;
# TestCases/DRAFT-ORDERS-3/4/5-test-cases.md). Not in Jira yet: rename the @DRAFT-ORDERS-n tags to the Jira keys
# once the stories are created. The stories, verbatim:
#   DRAFT-ORDERS-3: As a registered customer, I want to start a return from the order I bought the product in,
#   So that I can send back a faulty or wrong item without retyping my order details.
#   DRAFT-ORDERS-4: As a guest who bought without an account, I want to fill in a return form with my order and
#   product details, So that I can return a product even though I have no account.
#   DRAFT-ORDERS-5: As a registered customer, I want to see the return requests I have made and their status,
#   So that I know whether a return was accepted without contacting the store.
# Each submitted return is a real return request on the demo store, made with made-up data. The guest form uses
# the "form-check details" (Order ID 999999999, qa.guest.return@example.com) and changes one field per scenario.
Feature: Product Returns
  As a customer, signed in or a guest,
  I want to request a return for a product I bought and follow my return requests,
  So that I can send back a faulty or wrong item and know whether the return was accepted without contacting the store.

  @DRAFT-ORDERS-3 @TC-01
  Scenario: A customer sends a complete return request from an order
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer submits the return form with reason "Dead On Arrival", "Product is opened" set to "No" and the details "QA test: made-up return request."
    Then the returns page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."
    And the returns page shows "You will be notified via e-mail as to the status of your request."

  @DRAFT-ORDERS-3 @TC-02
  Scenario: Return Item prefills the customer and order fields of the return form
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the noted order's details page
    When the customer clicks "Return Item" on the "iMac" line
    Then the return form is prefilled with the noted Order ID, today's order date, "Qa", "Orders" and the account's e-mail address

  @DRAFT-ORDERS-3 @TC-03
  Scenario: A return request without a reason is refused
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer submits the return form without choosing a reason
    Then the return form shows "You must select a return product reason!" under "Reason for Return"
    And the return form stays open without a thank-you message

  @DRAFT-ORDERS-3 @TC-04
  Scenario: Return Item prefills the product fields as agreed
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the noted order's details page
    When the customer clicks "Return Item" on the "iMac" line
    Then the return outcome should be recorded for "DRAFT-ORDERS-3" Open question "1"

  @DRAFT-ORDERS-3 @TC-05
  Scenario: A return request is refused after the prefilled first name is cleared
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer clears the first name and submits the return form with reason "Dead On Arrival"
    Then the return form shows "First Name must be between 1 and 32 characters!" under "First Name"
    And the return form stays open without a thank-you message

  @DRAFT-ORDERS-3 @TC-06
  Scenario: The return form opens with Yes selected for Product is opened
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer is on the noted order's details page
    When the customer clicks "Return Item" on the "iMac" line
    Then "Product is opened" shows "Yes" selected and "No" not selected

  @DRAFT-ORDERS-3 @TC-07 @TC-08 @TC-09 @TC-10
  Scenario Outline: A customer sends a return request with each other reason
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer submits the return form with reason "<reason>" and the details "QA test: made-up return request."
    Then the returns page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

    Examples:
      | reason                        |
      | Faulty, please supply details |
      | Order Error                   |
      | Other, please supply details  |
      | Received Wrong Item           |

  @DRAFT-ORDERS-3 @TC-11
  Scenario: A Faulty return request without details follows the agreed rule
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer submits the return form with reason "Faulty, please supply details" and no details
    Then the return outcome should be recorded for "DRAFT-ORDERS-3" Open question "3"

  @DRAFT-ORDERS-3 @TC-12 @TC-13
  Scenario Outline: A return of an unusual quantity follows the agreed rule
    Given user in any page of the website
    And the customer is signed in to a new account with one placed iMac order
    And the customer has opened the return form with "Return Item" from the noted order
    When the customer submits the return form with quantity "<quantity>" and reason "Dead On Arrival"
    Then the return outcome should be recorded for "DRAFT-ORDERS-3" Open question "4"

    Examples:
      | quantity |
      | 5        |
      | 0        |

  @DRAFT-ORDERS-4 @TC-01
  Scenario: A guest sends a complete return request for a real guest order
    Given user in any page of the website
    And a guest knows the Order ID of their order for one iMac
    When the visitor submits the return form with the valid guest return details
    Then the returns page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

  @DRAFT-ORDERS-4 @TC-02
  Scenario: A guest opens the empty return form
    Given user in any page of the website
    When the visitor opens the return form by its address
    Then the return form shows "Please complete the form below to request an RMA number." and all its fields
    And every text field of the return form is empty except Quantity "1"
    And "Product is opened" shows "Yes" selected and "No" not selected

  @DRAFT-ORDERS-4 @TC-03
  Scenario: An empty return form shows a message for every required field
    Given user in any page of the website
    When the visitor submits the empty return form
    Then the return form shows these messages
      | Field             | Message                                                            |
      | Order ID          | Order ID required!                                                 |
      | First Name        | First Name must be between 1 and 32 characters!                    |
      | Last Name         | Last Name must be between 1 and 32 characters!                     |
      | E-Mail            | E-Mail Address does not appear to be valid!                        |
      | Product Name      | Product Name must be greater than 3 and less than 255 characters!  |
      | Product Code      | Product Model must be greater than 3 and less than 64 characters!  |
      | Reason for Return | You must select a return product reason!                           |
    And the return form stays open without a thank-you message

  @DRAFT-ORDERS-4 @TC-04 @TC-08 @TC-09 @TC-10
  Scenario Outline: The guest return form refuses an invalid value
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and "<field>" set to "<value>"
    Then the return form shows "<message>" under "<field>"
    And the return form stays open without a thank-you message

    Examples:
      | field        | value                             | message                                                           |
      | E-Mail       | not-an-email                      | E-Mail Address does not appear to be valid!                       |
      | First Name   | QaFirstNameThirtyThreeCharsLongAb | First Name must be between 1 and 32 characters!                   |
      | Product Name | TV                                | Product Name must be greater than 3 and less than 255 characters! |
      | Product Code | P1                                | Product Model must be greater than 3 and less than 64 characters! |

  @DRAFT-ORDERS-4 @TC-05
  Scenario: The guest return form accepts an Order ID that no order has
    Given user in any page of the website
    When the visitor submits the return form with the form-check details
    Then the returns page shows "Thank you for submitting your return request. Your request has been sent to the relevant department for processing."

  @DRAFT-ORDERS-4 @TC-06
  Scenario: A guest reaches the return form from the footer Returns link as agreed
    Given user in any page of the website
    When user opens "Returns" from the footer
    Then the return outcome should be recorded for "DRAFT-ORDERS-4" Open question "2"

  @DRAFT-ORDERS-4 @TC-07
  Scenario: The guest return form accepts a 32-character first name
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and "First Name" set to "QaFirstNameThirtyTwoCharsLongAbc"
    Then the return form shows no message under "First Name"

  @DRAFT-ORDERS-4 @TC-13 @TC-15
  Scenario Outline: The guest return form accepts the longest product name and code
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and "<field>" set to "<start>" followed by <count> "x"
    Then the return form shows no message under "<field>"

    Examples:
      | field        | start      | count |
      | Product Name | iMac       | 250   |
      | Product Code | Product 14 | 53    |

  @DRAFT-ORDERS-4 @TC-14 @TC-16
  Scenario Outline: The guest return form refuses a product name or code that is too long
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and "<field>" set to "<start>" followed by <count> "x"
    Then the return form shows "<message>" under "<field>"
    And the return form stays open without a thank-you message

    Examples:
      | field        | start      | count | message                                                           |
      | Product Name | iMac       | 252   | Product Name must be greater than 3 and less than 255 characters! |
      | Product Code | Product 14 | 55    | Product Model must be greater than 3 and less than 64 characters! |

  @DRAFT-ORDERS-4 @TC-11 @TC-12
  Scenario Outline: The guest return form handles an unsettled value as agreed
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and "<field>" set to "<value>"
    Then the return outcome should be recorded for "DRAFT-ORDERS-4" Open question "<question>"

    Examples:
      | field      | value | question |
      | Quantity   |       | 4        |
      | Order ID   | ABC   | 1        |

  @DRAFT-ORDERS-4 @TC-17
  Scenario: A guest return request with a first name of only spaces follows the agreed rule
    Given user in any page of the website
    When the visitor submits the return form with the form-check details and three spaces in "First Name"
    Then the return outcome should be recorded for "DRAFT-ORDERS-4" Open question "6"

  @DRAFT-ORDERS-5 @TC-01
  Scenario: The footer Returns link keeps a signed-in customer signed in
    Given user in any page of the website
    And the customer is signed in to a new account with no orders
    When user opens "Returns" from the footer
    Then the returns list is shown and the customer is still signed in

  @DRAFT-ORDERS-5 @TC-02
  Scenario: My Account offers a link to the customer's returns list
    Given user in any page of the website
    And the customer is signed in to a new account with no orders
    When the customer looks through the My Account page for a link to their returns
    Then the My Account page offers a link to the customer's returns list that keeps the session

  @DRAFT-ORDERS-5 @TC-03
  Scenario: The returns list shows a submitted return with its ID, date and order ID
    Given user in any page of the website
    And the customer is signed in to a new account that has submitted one return for its iMac order
    When the customer opens the returns list by its address
    Then the returns list shows one return with a return ID, a status, today's date and the noted Order ID

  @DRAFT-ORDERS-5 @TC-04
  Scenario: The footer Returns link sends a signed-out visitor to the login page
    Given user in any page of the website
    When user opens "Returns" from the footer
    Then the account login page is shown with the returning customer form and no returns list

  @DRAFT-ORDERS-5 @TC-05
  Scenario: A signed-in customer cannot open another customer's return details
    Given user in any page of the website
    And another new account has submitted one return and a new account with no returns is signed in
    When the customer opens the other account's return details by its address
    Then none of the other account's return details are shown

  @DRAFT-ORDERS-5 @TC-06
  Scenario: A customer with no returns sees an empty returns list
    Given user in any page of the website
    And the customer is signed in to a new account with no orders
    When the customer opens the returns list by its address
    Then the returns list shows an empty message and no return rows

  @DRAFT-ORDERS-5 @TC-07
  Scenario: The view button on a return row opens that return's details
    Given user in any page of the website
    And the customer is signed in to a new account that has submitted one return for its iMac order
    And the customer is on the returns list
    When the customer opens the return from its view button
    Then the return details show the product "iMac", the reason "Dead On Arrival" and the noted Order ID
